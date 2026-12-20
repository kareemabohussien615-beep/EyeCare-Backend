# دليل الربط مع الـ API (موبايل وفرونت)

## 1. شغّل الباك إند

محتاج **.NET 10 SDK** و **SQL Server Express**. من فولدر المشروع:

```powershell
powershell -ExecutionPolicy Bypass -File scripts\run-demo.ps1
```

الأمر ده بيعمل الداتابيز بالداتا التجريبية ويشغّل السيرفر. صفحة تجربة الـ API:
`http://localhost:5214/scalar/v1`

لو التطبيق على **جهاز تاني** (موبايل حقيقي أو لاب زميلك) على نفس الواي فاي، زوّد `-ShareOnWifi`،
والسكريبت هيطبعلك العنوان.

## 2. العنوان الأساسي (Base URL)

| بتشغّل من فين | العنوان |
|---|---|
| موقع على نفس الجهاز | `http://localhost:5214` |
| Android Emulator | `http://10.0.2.2:5214` |
| iOS Simulator على نفس الجهاز | `http://localhost:5214` |
| موبايل حقيقي أو جهاز تاني | `http://<IP اللي السكريبت طبعه>:5214` |

- **أندرويد:** العنوان `http` مش `https`، فلازم وقت التطوير `android:usesCleartextTraffic="true"` في `AndroidManifest.xml`.
- **الموقع (CORS):** المسموح دلوقتي `http://localhost:3000` بس. لو شغال على بورت تاني (زي 5173)، ضيفه في `Cors:AllowedOrigins` في `appsettings.json`. الموبايل مش محتاج ده.

## 3. شكل الرد ثابت في كل الـ API

```json
{ "success": true, "message": "Success", "code": null, "data": { }, "errors": null, "traceId": "..." }
```

- شوف `success` الأول، والبيانات في `data`.
- لو فيه غلط، اعتمد على `code` في الكود، مش على `message`.
- لو `code` هو `VALIDATION_ERROR`، هتلاقي في `errors` كل حقل غلط ورسالته.

| HTTP | `code` | معناه |
|---|---|---|
| 400 | `VALIDATION_ERROR` | بيانات ناقصة أو غلط |
| 401 | `INVALID_CREDENTIALS` | الإيميل أو الباسورد غلط |
| 401 | `UNAUTHORIZED` | مفيش توكن، أو التوكن خلص |
| 403 | `EMAIL_NOT_VERIFIED` | لازم يأكد الإيميل الأول |
| 403 | `ACCOUNT_DISABLED` | الحساب موقوف، أو صيدلي مستني موافقة الأدمن |
| 403 | `FORBIDDEN` | الدور ده مش مسموحله (مثلًا دكتور بيحاول يحجز) |
| 404 | `NOT_FOUND` | مش موجود، أو مش بتاعك |
| 409 | `SLOT_ALREADY_BOOKED` | حد حجز الميعاد قبلك. هات المواعيد الفاضية من الأول |
| 429 | `TOO_MANY_REQUESTS` | الدخول مسموح 5 مرات في الدقيقة |

## 4. الـ API الموجود دلوقتي

| الطلب | توكن؟ | بيعمل إيه |
|---|---|---|
| `POST /api/v1/auth/register/patient` | لا | تسجيل مريض |
| `POST /api/v1/auth/register/doctor` | لا | تسجيل دكتور |
| `POST /api/v1/auth/register/pharmacist` | لا | تسجيل صيدلي |
| `POST /api/v1/auth/verify-email` | لا | تأكيد الإيميل |
| `POST /api/v1/auth/resend-verification` | لا | إعادة إرسال التأكيد |
| `POST /api/v1/auth/login` | لا | دخول |
| `POST /api/v1/auth/refresh` | لا | توكن جديد |
| `POST /api/v1/auth/logout` | أيوه | خروج |
| `GET /api/v1/auth/me` | أيوه | بيانات المستخدم |
| `GET /api/v1/specializations` | لا | التخصصات |
| `GET /api/v1/doctors` | لا | بحث: `name`, `city`, `specializationId`, `page`, `pageSize` (لحد 50) |
| `GET /api/v1/doctors/{id}` | لا | دكتور واحد |
| `GET /api/v1/doctors/{id}/slots` | لا | مواعيد الدكتور الفاضية: `from`, `to` (لو مفيش، الـ 30 يوم الجايين) |
| `POST /api/v1/appointments` | مريض | حجز: `slotId`, `type`, `notes` |
| `GET /api/v1/appointments` | مريض أو دكتور | حجوزاتي: `status`, `from`, `to`, `page`, `pageSize` |
| `GET /api/v1/appointments/{id}` | مريض أو دكتور | حجز واحد |
| `POST /api/v1/appointments/{id}/cancel` | مريض أو دكتور | إلغاء، والميعاد يرجع فاضي |
| `PUT /api/v1/appointments/{id}/status` | دكتور | بعد الكشف: `Completed` أو `NoShow` |
| `GET /api/v1/doctors/me/slots` | دكتور | جدولي، المحجوز والفاضي |
| `POST /api/v1/doctors/me/slots` | دكتور | إضافة مواعيد: `date`, `startTime`, `endTime`, `slotMinutes` |
| `DELETE /api/v1/doctors/me/slots/{slotId}` | دكتور | مسح ميعاد عمره ما اتحجز |

شكل كل طلب بالتفصيل في صفحة Scalar وفي ملف `EyeCare.Api.http`.
الصور والـ AI والروشتات والصيدليات **لسه ما اتعملوش**.

### خطوات الحجز في التطبيق

1. هات المواعيد: `GET /api/v1/doctors/1/slots`
2. المريض يختار ميعاد، ابعت: `POST /api/v1/appointments` بـ `{ "slotId": 11, "type": "InPerson", "notes": "اختياري" }`
3. لو رجع `SLOT_ALREADY_BOOKED`، قول للمستخدم إن الميعاد اتحجز وهات القايمة من جديد.

- `type` واحد من: `InPerson`، `Video`، `FollowUp`.
- `status` واحد من: `Scheduled`، `Completed`، `Cancelled`، `NoShow`.
- التاريخ شكله `2026-12-30` والوقت `17:30:00`، **بتوقيت مصر**. اعرضهم زي ما هما من غير تحويل.
- أكواد تانية ممكن ترجع: `SLOT_IN_PAST`، `PATIENT_TIME_CONFLICT`، `APPOINTMENT_IN_PAST`، `APPOINTMENT_NOT_STARTED`، `APPOINTMENT_NOT_SCHEDULED`، `SLOTS_OVERLAP`، `SLOT_IN_USE`، `DOCTOR_NOT_VERIFIED`.
- وقت التطوير السيرفر بيضيف مواعيد جديدة لوحده لو مفيش مواعيد جاية، فالقايمة مش هتبقى فاضية.

### حسابات جاهزة للتجربة

الباسورد للكل: `Password@123` (للتطوير بس)

| الدور | الإيميل |
|---|---|
| مريض | `omar.khaled@eyecare.test` |
| دكتور | `ahmed.ali@eyecare.test` |
| صيدلي | `pharmacist@eyecare.test` |
| أدمن | `admin@eyecare.test` |

**حساب جديد؟** الإيميل مش بيتبعت بجد لسه. رابط التأكيد بيظهر في شاشة السيرفر.
خد اللي بعد `token=` وابعته: `POST /api/v1/auth/verify-email` بـ `{ "token": "..." }`.

## 5. التوكن بيشتغل إزاي

1. `login` بيرجّع `accessToken` (صالح 15 دقيقة) و `refreshToken` (صالح 7 أيام).
2. ابعت مع أي طلب محتاج توكن: `Authorization: Bearer <accessToken>`.
3. لو جالك 401 عشان التوكن خلص، ابعت `refresh` بـ `{ "refreshToken": "..." }`، **واحفظ التوكنين الجداد مكان القدام**.
4. الـ `refreshToken` بيتستخدم **مرة واحدة**. لو استخدمت القديم تاني، المستخدم هيخرج من كل الأجهزة.
   فلو كذا طلب رجعوا 401 مع بعض، اعمل `refresh` واحد بس والباقي يستناه.
5. على الموبايل خزّن التوكن في `flutter_secure_storage`، مش `SharedPreferences`.

## 6. مثال فرونت (JavaScript)

```js
const BASE = "http://localhost:5214/api/v1";

async function api(path, { token, ...options } = {}) {
  const res = await fetch(BASE + path, {
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
    },
  });
  const body = await res.json();
  if (!body.success) throw body; // body.code و body.errors
  return body.data;
}

const session = await api("/auth/login", {
  method: "POST",
  body: JSON.stringify({ email: "omar.khaled@eyecare.test", password: "Password@123" }),
});
const me = await api("/auth/me", { token: session.accessToken });
const doctors = await api("/doctors?city=Cairo&page=1&pageSize=10"); // doctors.items
const slots = await api(`/doctors/${doctors.items[0].doctorId}/slots`);
const booking = await api("/appointments", {
  method: "POST",
  token: session.accessToken,
  body: JSON.stringify({ slotId: slots[0].slotId, type: "InPerson" }),
});
```

## 7. مثال موبايل (Flutter، باكدج `http`)

```dart
import 'dart:convert';
import 'package:http/http.dart' as http;

const base = 'http://10.0.2.2:5214/api/v1'; // Android Emulator

Future<dynamic> api(String method, String path, {Object? body, String? token}) async {
  final req = http.Request(method, Uri.parse('$base$path'));
  req.headers['Content-Type'] = 'application/json';
  if (token != null) req.headers['Authorization'] = 'Bearer $token';
  if (body != null) req.body = jsonEncode(body);

  final res = await http.Response.fromStream(await req.send());
  final json = jsonDecode(utf8.decode(res.bodyBytes));
  if (json['success'] != true) throw Exception(json['code']);
  return json['data'];
}

Future<void> demo() async {
  final session = await api('POST', '/auth/login',
      body: {'email': 'omar.khaled@eyecare.test', 'password': 'Password@123'});
  final me = await api('GET', '/auth/me', token: session['accessToken']);
  final doctors = await api('GET', '/doctors?city=Cairo'); // doctors['items']
}
```

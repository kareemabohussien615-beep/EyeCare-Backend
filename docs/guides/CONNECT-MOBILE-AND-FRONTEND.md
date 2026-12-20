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
| 403 | `DOCTOR_NOT_VERIFIED` | دكتور لسه الأدمن ما وافقش عليه. اعرضله "حسابك تحت المراجعة"، وجرب `refresh` عشان لو اتوافق عليه |
| 403 | `FORBIDDEN` | الدور ده مش مسموحله (مثلًا دكتور بيحاول يحجز) |
| 404 | `NOT_FOUND` | مش موجود، أو مش بتاعك |
| 409 | `SLOT_ALREADY_BOOKED` | حد حجز الميعاد قبلك. هات المواعيد الفاضية من الأول |
| 429 | `TOO_MANY_REQUESTS` | الدخول وطلبات "نسيت الباسورد" مسموح 5 مرات في الدقيقة |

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
| `POST /api/v1/auth/forgot-password` | لا | نسيت الباسورد: `email`. الرد واحد سواء الإيميل موجود أو لأ |
| `POST /api/v1/auth/reset-password` | لا | باسورد جديد: `token` (من لينك الإيميل)، `newPassword` |
| `POST /api/v1/auth/change-password` | أيوه | تغيير الباسورد: `currentPassword`, `newPassword` |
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

**أي رابط مش مكتوب جنبه "لا" محتاج توكن**، وإلا يرجع 401.

### قرارات الأدمن

كلها تبدأ بـ `/api/v1/admin`، وكل واحدة محتاجة صلاحيتها عند الأدمن، وإلا يرجع 403.

| الطلب | الصلاحية | بيعمل إيه |
|---|---|---|
| `GET /doctors/{doctorId}` | `canManageDoctors` | بيانات الدكتور كاملة للمراجعة |
| `PATCH /doctors/{doctorId}/verification` | `canManageDoctors` | موافقة أو رفض: `status`, `reason`. الدكتور بيجيله إشعار |
| `PATCH /users/{userId}/status` | `canManageUsers` | تشغيل أو إيقاف حساب: `isActive`. وبيها الصيدلي الجديد بيتوافق عليه |
| `PATCH /pharmacies/{pharmacyId}/verification` | `canManagePharmacies` | موافقة أو رفض صيدلية: `status` |

`status` واحد من: `Verified`، `Rejected`، `Pending`.

**رحلة الدكتور الجديد:** يسجل، ويأكد الإيميل، ويدخل. لحد ما الأدمن يوافق، أي رابط خاص بالدكتور بيرجّع `DOCTOR_NOT_VERIFIED`،
بس يقدر يفتح `/auth/me` و `/notifications` ويغيّر الباسورد. بعد الموافقة لازم التطبيق يعمل `refresh` (أو دخول جديد) عشان يفتح.

**بعد تغيير الباسورد أو إيقاف الحساب** كل الأجهزة بتخرج: الـ `refreshToken` القديم بيقف على طول، والـ `accessToken` بيخلص خلال 15 دقيقة.

**لينك "نسيت الباسورد"** بيفتح صفحة الموقع `/reset-password?token=...`، وصالح 30 دقيقة ومرة واحدة. الإيميل مش بيتبعت بجد لسه، واللينك بيظهر في شاشة السيرفر.

### الكويريز: كل شاشة تطلب إيه؟

كل اللي تحت `GET`، وبيرجّع الداتا بس. رقم الكويري هو رقمها في `docs/database/01-read-queries.sql`.

**الدكتور والأدمن** (الأدمن بيشوف كل المرضى، والدكتور بيشوف مرضاه بس)

| الرابط | بيجيب إيه | الكويري |
|---|---|---|
| `/api/v1/reports/patients-by-disease?disease=Cataract` | **الناس اللي عندهم مرض معين** | 5.5 و 5.9 |
| `/api/v1/reports/diseases` | كل الأمراض بالعربي والإنجليزي وعدد المرضى | 5.3 و 5.6 |

فلاتر الأولى (كلها اختيارية): `confirmedOnly=true` (الدكتور أكد)، `gender=Male|Female`، `minAge`، `maxAge`، `withoutAppointment=true` (مالهمش حجز جاي)، `page`، `pageSize`.
هات أسماء الأمراض من `/reports/diseases`، واعرض `diseaseAr` للمستخدم، وابعت `disease` في الطلب.

**المريض** (بيشوف بياناته هو بس)

| الرابط | بيجيب إيه | الكويري |
|---|---|---|
| `/api/v1/patients/me/results` | صوري ونتيجة الـ AI ورأي الدكتور | 5.1 و 11.1 |
| `/api/v1/patients/me/symptom-checks` | فحوصات الأعراض | 4.1 |
| `/api/v1/patients/me/prescriptions` | روشتاتي بالأدوية | 7.1 |
| `/api/v1/patients/me/prescriptions/{id}/pharmacies` | أدوية الروشتة موجودة فين وبكام | 7.2 |
| `/api/v1/patients/me/orders` | طلباتي: `status` | 9.1 |
| `/api/v1/appointments` | حجوزاتي | 3.3 |

**الدكتور**

| الرابط | بيجيب إيه | الكويري |
|---|---|---|
| `/api/v1/doctors/me/cases?status=Pending` | الحالات اللي مستنية رأيي | 6.1 و 6.2 و 6.4 |
| `/api/v1/doctors/me/prescriptions` | الروشتات اللي كتبتها | 7.1 |
| `/api/v1/doctors/me/slots` و `/api/v1/appointments` | جدولي وحجوزاتي | 3.4 |

**الصيدلية**

| الرابط | مين؟ | بيجيب إيه | الكويري |
|---|---|---|---|
| `/api/v1/pharmacies` | أي حد | الصيدليات: `name`, `location`, `delivery` | 8.1 |
| `/api/v1/medicines` | أي حد | الأدوية وأقل سعر: `name`, `requiresPrescription` | 8.4 و 8.6 |
| `/api/v1/medicines/{id}/pharmacies` | أي حد | مقارنة السعر، الأرخص الأول | 8.2 |
| `/api/v1/pharmacies/me/orders` | صيدلي | طلبات صيدليتي: `status` | 9.1 و 9.2 |
| `/api/v1/pharmacies/me/stock?maxQuantity=20` | صيدلي | الأدوية اللي قربت تخلص | 8.3 |

**الأدمن** (كلها تبدأ بـ `/api/v1/admin`)

| الرابط | بيجيب إيه | الكويري |
|---|---|---|
| `/stats` | عدد المرضى والدكاترة حسب حالة الموافقة | 1.2 و 2.4 |
| `/dashboard` | أرقام الصفحة الأولى | 1.2 و 3.5 و 11.3 |
| `/statistics` | أرقام الرسومات: الأعراض، الأمراض بالعمر والنوع، دقة الـ AI، ساعات الحجز، المبيعات بالشهر... | 1.8 و 2.5 و 3.8 و 4.3 و 5.7 و 5.10 و 6.5 و 7.3 و 9.5 و 9.6 |
| `/patients` | ملخص كل مريض: `search` | 11.2 |
| `/doctor-ranking` | الدكاترة حسب الحجوزات | 3.9 و 11.4 |
| `/specialization-stats` | الدكاترة ومتوسط السعر في كل تخصص | 2.3 |
| `/pharmacy-sales` و `/top-medicines` | المبيعات والأدوية الأكتر مبيعًا | 9.3 و 9.4 |
| `/unreviewed-results?uncertainOnly=true` | نتايج محدش راجعها | 5.2 و 6.3 |
| `/users` | المستخدمين: `role`, `isActive`, `isEmailVerified`, `search` | 1.1 و 1.4 |
| `/doctors` | المستنيين موافقة: `status`, `search` | 2.4 |
| `/pharmacies` | المستنيين موافقة: `status` | 8.8 |
| `/activity-logs` | سجل النشاط: `userId`, `from`, `to` | 10.3 |

آخر 4 صفوف محتاجين صلاحية معينة عند الأدمن، وإلا يرجع 403. `admin01@eyecare.test` معاه كل الصلاحيات.

**أي مستخدم داخل:** `/api/v1/notifications?unreadOnly=true` (10.1) و `/api/v1/notifications/unread-count` (10.2).

باقي الكويريز في ملف الـ SQL للعرض في SSMS، ومالهاش رابط في الـ API. بعضها مقصود للأمان، زي التوكنات والباسورد.

**لسه ما اتعملش:** إضافة وتعديل الروشتات والطلبات والمخزون، ورفع الصور، وتشغيل الـ AI، وتعديل بيانات البروفايل.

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

وكمان 20 حساب لكل دور: `patient01` لحد `patient20`، و `doctor01`، و `pharmacist01`، و `admin01` `@eyecare.test`.
الداتا دي وهمية وبتنزل لوحدها أول ما السيرفر يشتغل. `patient19` و `patient20` والصيادلة من 17 لـ 20 مش بيدخلوا، عشان تجربوا الرفض.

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

// شاشة الأدمن: الناس اللي عندهم مياه بيضاء
const admin = await api("/auth/login", {
  method: "POST",
  body: JSON.stringify({ email: "admin01@eyecare.test", password: "Password@123" }),
});
const cataract = await api("/reports/patients-by-disease?disease=Cataract", { token: admin.accessToken });
cataract.items.forEach((p) => console.log(p.fullName, p.age, p.reviewStatus)); // cataract.totalCount = العدد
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
  final results = await api('GET', '/patients/me/results', token: session['accessToken']); // results['items']
}
```

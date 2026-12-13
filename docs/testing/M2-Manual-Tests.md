# M2 - Cross-Cutting Setup: Manual Test Report

All values below were observed during the test run on this branch. Nothing is
simulated or copied from another environment.

## Test setup

- Branch: `feature/M2-cross-cutting-setup` (based on `develop`, commit `bc9b426`).
- Target framework: `net10.0`.
- Environment: `Development`.
- Host: `http://localhost:5214`, started with `dotnet run --launch-profile http`.
- Packages added for M2:
  - `FluentValidation` 12.2.0
  - `FluentValidation.DependencyInjectionExtensions` 12.2.0
  - `Scalar.AspNetCore` 3.5.0
- Temporary test files (deleted after these tests, followed by a clean rebuild):
  - `Controllers/M2TestController.cs`
  - `Validators/M2TestRequestValidator.cs`

The temporary controller exposed:

| Method | Route | Purpose |
| --- | --- | --- |
| `POST` | `/api/v1/m2-test/validation` | DTO validation via `ValidationFilter` |
| `GET` | `/api/v1/m2-test/rate` | Endpoint with `[EnableRateLimiting("auth")]` |
| `GET` | `/api/v1/m2-test/json` | JSON shape check |
| `GET` | `/api/v1/m2-test/email` | `IEmailSender` DI check |

## Case 1 - FluentValidation returns the unified 400 envelope

**Request**

```
POST /api/v1/m2-test/validation
Content-Type: application/json

{ "name": "", "age": 10 }
```

**Observed status:** `400 Bad Request`

**Observed body**

```json
{
  "success": false,
  "message": "Validation failed",
  "code": "VALIDATION_ERROR",
  "data": null,
  "errors": [
    { "field": "name", "message": "Name is required." },
    { "field": "age", "message": "Age must be at least 18." }
  ],
  "traceId": "00-ee01b489f1467524c6ad3cec65c5982d-53f386293249fcef-00"
}
```

**Valid request**

```
POST /api/v1/m2-test/validation
Content-Type: application/json

{ "name": "Ali", "age": 30 }
```

Observed `200 OK`:

```json
{
  "success": true,
  "message": "Success",
  "code": null,
  "data": { "name": "Ali", "age": 30 },
  "errors": null,
  "traceId": "00-94907c36c793982701524151a8ab5f4c-b45d069d190ec8ca-00"
}
```

**Wrong JSON type (M1 model-binding path still works)**

```
POST /api/v1/m2-test/validation
Content-Type: application/json

{ "name": "Ali", "age": "not-a-number" }
```

Observed `400 Bad Request`, handled by `InvalidModelStateResponseFactory` (not the filter):

```json
{
  "success": false,
  "message": "Validation failed",
  "code": "VALIDATION_ERROR",
  "data": null,
  "errors": [
    {
      "field": "age",
      "message": "The JSON value could not be converted to System.Int32. Path: $.age | LineNumber: 0 | BytePositionInLine: 34."
    }
  ],
  "traceId": "00-338798a8228673e7dcce2d9eea4ee692-2d289d98510b4c90-00"
}
```

**Result:** PASS. FluentValidation errors use camelCase field names and the same envelope as M1.

## Case 2 - JSON options (camelCase, string enums, explicit nulls)

**Request**

```
GET /api/v1/m2-test/json
```

**Observed status:** `200 OK`

**Observed body**

```json
{
  "success": true,
  "message": "Success",
  "code": null,
  "data": {
    "name": "sample",
    "status": "Active",
    "note": null
  },
  "errors": null,
  "traceId": "00-4f7acc3a7e72295826f44072af64fa94-6f8d246a498d2d1e-00"
}
```

- Properties are camelCase.
- The enum was serialized as the string `"Active"`, not a number.
- `note` is present with a `null` value; it is not omitted.
- `code: null` on success confirms nulls are written.

The same configuration is applied to MVC (`JsonOptions`) and to
`HttpResponse.WriteAsJsonAsync` (`ConfigureHttpJsonOptions`), which is why the
M1 error responses and MVC success responses have the same shape.

**Result:** PASS.

## Case 3 - "auth" rate-limit policy

Requests were sent sequentially to `GET /api/v1/m2-test/rate`:

```
request 1 -> 200
request 2 -> 200
request 3 -> 200
request 4 -> 200
request 5 -> 200
request 6 -> 429
request 7 -> 429
```

**Observed 429 response**

```
HTTP/1.1 429 Too Many Requests
Content-Type: application/json; charset=utf-8
```

```json
{
  "success": false,
  "message": "Too many requests. Please try again later.",
  "code": "TOO_MANY_REQUESTS",
  "data": null,
  "errors": null,
  "traceId": "00-e6423142cd639d0716d8d960ddc180c4-282ffb3955266bdb-00"
}
```

The 429 body comes from the existing M1 `UseStatusCodePages` writer; no second
429 response writer was added. The policy is a fixed window of 5 requests per
minute per client IP, with no queue.

**Result:** PASS.

## Case 4 - Options binding and startup validation

`appsettings.json` contains:

```json
"EmailSettings": {
  "Host": "smtp.example.com",
  "Port": 587,
  "Sender": "no-reply@eyecare.local"
},
"AppSettings": {
  "FrontendUrl": "http://localhost:3000"
},
"Cors": {
  "AllowedOrigins": [ "http://localhost:3000" ]
}
```

`EmailSettings` and `AppSettings` are registered with
`Bind(...) + ValidateDataAnnotations() + ValidateOnStart()`. The application
started normally with these values, so binding and startup validation passed.

**Limitation:** a deliberately invalid configuration was not injected, because
that would require a separate run with modified settings. The successful startup
is the observed evidence for this case.

**Result:** PASS for configured values and startup validation.

## Case 5 - IEmailSender and LoggingEmailSender

**Request**

```
GET /api/v1/m2-test/email
```

**Observed status:** `200 OK`

```json
{
  "success": true,
  "message": "Success",
  "code": null,
  "data": "email-logged",
  "errors": null,
  "traceId": "00-212046edb5e94c9a645ce27e27108f99-23bd1f310be612d9-00"
}
```

**Observed log line**

```
Email (logging sender) to patient@example.com with subject M2 test. Body: Hello from LoggingEmailSender.
```

`IEmailSender` resolved from DI and `LoggingEmailSender` handled the call without
any SMTP connection.

**Result:** PASS.

## Case 6 - Request logging middleware

Observed log lines (excerpt):

```
HTTP GET /health responded 200 in 39.5 ms (traceId: 00-5a5f252fdc7c6f18daa7da0727153b9d-077075ff5e2b063b-00)
HTTP POST /api/v1/m2-test/validation responded 400 in 57.8 ms (traceId: 00-ee01b489f1467524c6ad3cec65c5982d-53f386293249fcef-00)
HTTP GET /api/v1/m2-test/rate responded 429 in 6.2 ms (traceId: 00-8e9e7624e76b7eaefc5e51700f5d3cda-099d4266d5eefee7-00)
HTTP GET /scalar/ responded 200 in 285.9 ms (traceId: 00-8be1df7c4b3bd408008d8dd5e4194cc3-73e845d7dfc1a569-00)
```

Each line contains method, path, final status, duration and trace id.

**Query-string privacy check**

```
GET /api/v1/m2-test/json?token=super-secret-value
```

Observed request log:

```
HTTP GET /api/v1/m2-test/json responded 200 in 37.9 ms (traceId: 00-2a75a8bfc4a915c5e59cfdfa2d6f8bca-f91b09e64765e6ba-00)
```

Searching the log for `super-secret-value` returned no match. Bodies, headers and
query strings are not logged.

**Result:** PASS.

## Case 7 - OpenAPI Bearer scheme and Scalar UI

**OpenAPI document**

```
GET /openapi/v1.json
```

Observed `200 OK` with:

```json
{
  "Bearer": {
    "type": "http",
    "description": "Paste a JWT access token. It is sent as: Authorization: Bearer {token}",
    "scheme": "bearer",
    "bearerFormat": "JWT"
  }
}
```

Global security requirement:

```json
{
  "Bearer": []
}
```

**Scalar UI**

```
GET /scalar/
```

Observed `200 OK`, `Content-Type: text/html`, and the returned page contained
`Scalar`. The UI reads the OpenAPI document above, which declares the Bearer
scheme, so the authentication input is available in the UI.

**Limitation:** no authenticated request was executed from the UI because no
JWT-protected endpoint exists yet (that belongs to K1). The scheme and UI are
present and wired to the document.

**Result:** PASS for the OpenAPI scheme and served docs UI.

## Case 8 - CORS policy "Frontend"

**Allowed origin preflight**

```
OPTIONS /api/v1/m2-test/json
Origin: http://localhost:3000
Access-Control-Request-Method: GET
```

Observed:

```
status = 204
Access-Control-Allow-Origin = http://localhost:3000
Access-Control-Allow-Methods = GET
Access-Control-Allow-Headers =
```

**Disallowed origin preflight**

```
Origin: http://evil.example
```

Observed `204` with no `Access-Control-Allow-Origin` header.

The origin list comes from `Cors:AllowedOrigins` in `appsettings.json`.

**Result:** PASS.

## Case 9 - Anonymous health endpoint

**Request**

```
GET /health
```

**Observed status:** `200 OK`

**Observed body:** `Healthy`

The endpoint is mapped with `.AllowAnonymous()`. It returned the standard health
check payload, as decided for M2.

**Result:** PASS.

## Final verification

After deleting the temporary controller and validator:

```
dotnet build
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

## Known limitations / notes

- Rate limiting partitions by `HttpContext.Connection.RemoteIpAddress`. Behind a
  reverse proxy, forwarded headers must be configured for correct per-client
  limits.
- `LoggingEmailSender` is the default `IEmailSender` implementation for now; no
  SMTP client or credentials were added.
- `/health` uses the standard ASP.NET Core response instead of the `ApiResponse`
  envelope, as agreed.
- Scalar and `/openapi/v1.json` are mapped in Development only.
- The Bearer requirement is global in the OpenAPI document. Anonymous endpoints
  such as `/health` will still show the lock icon in the docs UI even though they
  do not require a token.
- No JWT validation implementation, authorization policies, or protected
  endpoints were added; those belong to K1/A1.

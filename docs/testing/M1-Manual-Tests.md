# M1 Manual Test Report

**Task:** M1 - Response Models, Exceptions and Global Error Handler

**Date:** 2026-12-13

**Branch:** `feature/M1-global-error-handling`

**Environment:** Windows, .NET SDK 10.0.404, ASP.NET Core `net10.0`, environment `Development`, host `http://localhost:5214` (`dotnet run --launch-profile http`)

**Test type:** Manual verification using real HTTP requests against a running instance. No automated test project was added in M1.

## Scope

The four M1 acceptance cases required by the task document:

1. A test endpoint throwing `NotFoundException` returns 404 in the correct shape.
2. A test endpoint throwing an unexpected `Exception` returns 500 without leaking internal details.
3. An unknown route returns 404 in the unified contract shape.
4. Malformed JSON returns 400 with code `VALIDATION_ERROR`.

All four cases passed.

## Test setup

A temporary controller `Controllers/M1TestController.cs` was added for testing only, with route `api/v1/m1-test` and these actions:

- `GET /api/v1/m1-test/success` - returns `ApiResponse<object>.Ok(...)`
- `GET /api/v1/m1-test/not-found` - throws `NotFoundException("Test resource was not found.")`
- `GET /api/v1/m1-test/unexpected` - throws `InvalidOperationException("Sensitive internal details that must not leak.")`
- `POST /api/v1/m1-test/validation` - binds `TestRequest(string Email, int Age)`

The temporary controller was deleted after testing. The unknown-route case was re-verified after that deletion, and after `WeatherForecast` was removed.

## Summary of results

- Case 1: PASS
- Case 2: PASS
- Case 3: PASS
- Case 4: PASS

## Case 1 - NotFoundException returns 404

**Request**

```
GET /api/v1/m1-test/not-found
Accept: application/json
```

**Observed status:** `404 Not Found`

**Observed content type:** `application/json; charset=utf-8`

**Observed body**

```json
{
  "success": false,
  "message": "Test resource was not found.",
  "code": "NOT_FOUND",
  "data": null,
  "errors": null,
  "traceId": "00-375342e68f72f746b86d4953ac9c6d3b-e87889fe41d61c7b-00"
}
```

**Result:** PASS. The status code and error code came from `AppException`, `data` is `null`, `errors` is `null`, and `traceId` is present.

## Case 2 - Unexpected Exception returns 500 without leaking details

**Request**

```
GET /api/v1/m1-test/unexpected
Accept: application/json
```

**Observed status:** `500 Internal Server Error`

**Observed content type:** `application/json; charset=utf-8`

**Observed body**

```json
{
  "success": false,
  "message": "An unexpected error occurred. Please try again later.",
  "code": "INTERNAL_ERROR",
  "data": null,
  "errors": null,
  "traceId": "00-7514030665e1ef47837a6bfdd1da4169-0f7ecf24d203eb1b-00"
}
```

The response contains only the generic message. The internally thrown text (`Sensitive internal details that must not leak`) and the stack trace are not present in the body.

**Observed server log** (same request, trace id matches the response)

```
fail: EyeCare.Api.Middleware.GlobalExceptionHandler[0]
      Unhandled exception. TraceId: 00-7514030665e1ef47837a6bfdd1da4169-0f7ecf24d203eb1b-00
      System.InvalidOperationException: Sensitive internal details that must not leak.
         at EyeCare.Api.Controllers.M1TestController.ThrowUnexpected() in C:\Users\dell\Downloads\EyeCare-Backend\Controllers\M1TestController.cs:line 22
         at lambda_method5(Closure, Object, Object[])
         at Microsoft.AspNetCore.Mvc.Infrastructure.ActionMethodExecutor.SyncActionResultExecutor.Execute(ActionContext actionContext, IActionResultTypeMapper mapper, ObjectMethodExecutor executor, Object controller, Object[] arguments)
         ...
```

**Result:** PASS. The full exception and stack trace are logged with the trace id, while the HTTP response stays generic.

## Case 3 - Unknown route returns 404 in the contract shape

**Request** (run after the temporary endpoints were removed)

```
GET /api/v1/does-not-exist
Accept: application/json
```

**Observed status:** `404 Not Found`

**Observed content type:** `application/json; charset=utf-8`

**Observed body**

```json
{
  "success": false,
  "message": "The requested resource was not found.",
  "code": "NOT_FOUND",
  "data": null,
  "errors": null,
  "traceId": "00-a0a960a631fe6ff16eb408def9dc7323-f5088a0015b9ac89-00"
}
```

**Result:** PASS. The empty-body 404 produced by routing is rewritten by `UseStatusCodePages` into the unified envelope.

## Case 4 - Malformed JSON returns 400 VALIDATION_ERROR

**Request**

```
POST /api/v1/m1-test/validation
Content-Type: application/json

{ "email": "a@b.com", "age":
```

**Observed status:** `400 Bad Request`

**Observed content type:** `application/json; charset=utf-8`

**Observed body**

```json
{
  "success": false,
  "message": "Validation failed",
  "code": "VALIDATION_ERROR",
  "data": null,
  "errors": [
    {
      "field": "age",
      "message": "Expected depth to be zero at the end of the JSON payload. There is an open JSON object or array that should be closed. Path: $.age | LineNumber: 0 | BytePositionInLine: 29."
    }
  ],
  "traceId": "00-9d0e8203df309097db3108db29cd3b93-80decc582d44d2e7-00"
}
```

**Result:** PASS. The JSON deserialization failure is returned by `InvalidModelStateResponseFactory` as `400` / `VALIDATION_ERROR` with a typed `errors` list.

## Additional observed checks

These were also executed during the same manual run and are recorded here because they were observed. They are not part of the four required acceptance cases.

- Valid body `{ "email": "a@b.com", "age": 30 }` -> `200 OK`

  ```json
  {
    "success": true,
    "message": "Request successful",
    "code": null,
    "data": { "message": "pong" },
    "errors": null,
    "traceId": "00-67107e4900bdd8cdb575a9a185d4578f-b5b6bda7ef9323b8-00"
  }
  ```

- Wrong JSON type (`"age": "not-a-number"`) -> `400 Bad Request`

  ```json
  {
    "success": false,
    "message": "Validation failed",
    "code": "VALIDATION_ERROR",
    "data": null,
    "errors": [
      {
        "field": "age",
        "message": "The JSON value could not be converted to EyeCare.Api.Controllers.TestRequest. Path: $.age | LineNumber: 0 | BytePositionInLine: 43."
      }
    ],
    "traceId": "00-98765c5ebcb0beace6548f7c08964e4e-3615db29cd27b6be-00"
  }
  ```

- Unsupported media type (`text/plain`) -> `415 Unsupported Media Type`

  ```json
  {
    "success": false,
    "message": "The request media type is not supported.",
    "code": "UNSUPPORTED_MEDIA_TYPE",
    "data": null,
    "errors": null,
    "traceId": "00-a15a36c6d400be617fd8dc2272c0bd48-a250c0a63198e3e5-00"
  }
  ```

- Wrong method (`DELETE` on a `GET` action) -> `405 Method Not Allowed`

  ```json
  {
    "success": false,
    "message": "The HTTP method is not allowed for this resource.",
    "code": "METHOD_NOT_ALLOWED",
    "data": null,
    "errors": null,
    "traceId": "00-5bc35732d8a5338681b7e886af49f777-29e6dddeaf4b8ae3-00"
  }
  ```

- `GET /WeatherForecast` -> `200 OK` during the first test run, before the WeatherForecast files were deleted.

## Cleanup and build result

- Temporary controller `Controllers/M1TestController.cs` removed.
- `WeatherForecast.cs` and `Controllers/WeatherForecastController.cs` removed.
- Final `dotnet build`: **Build succeeded. 0 Warning(s), 0 Error(s)** (`net10.0`).
- Nothing was committed or pushed.

## Notes

- Trace ids are generated per request, so the values above are specific to the recorded run.
- `"code"` is `null` on success responses. This is consistent with the team decision that null values are written by the serializer.
- The 500 response never includes exception messages or stack traces; those are written only to the application log.

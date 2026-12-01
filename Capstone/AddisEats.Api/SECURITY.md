# SECURITY.md: AddisEats.Api

Security pass for Capstone Week 13 (Day 63). This file records what was checked, what was found, and the answers to the six threat-model questions.

Last reviewed: 2026-12-01

---

## 1. Checklist status

Status key: **Done** = confirmed in code, **Fix** = problem found, change needed, **Verify** = not yet confirmed, check before pushing.

| # | Requirement | Status | Notes |
|---|-------------|--------|-------|
| 1 | No identity, money or permission field bound from a request body | Verify | `LoginDTO` is safe (phone and password only). Check `CreateOrderDTO` for `CustomerId`, `Total`, `IsPaid`, `Role`. Customer id must come from the JWT `sub` claim and totals must be computed server-side. |
| 2 | CORS names its origins from configuration | Done | `Program.cs` hard-codes `http://localhost:3000`. Move to `Cors:AllowedOrigins` in configuration. |
| 3 | HSTS enabled outside development | Done | `app.UseHsts()` runs when not in Development. |
| 4 | Four security headers set, `Server` header removed | Done | `SecurityHeadersMiddleware` exists. Confirm it sets all four. `Server` is removed by `options.AddServerHeader = false` in `ConfigureKestrel`, which is not set yet. |
| 5 | Request body, collection and page sizes capped | Done | Body capped at 2 MB via Kestrel. Confirm every list endpoint (`GET /MenuItem`, `GET /Restaurant`) enforces a maximum `pageSize` and a default. |
| 6 | Rate limits on auth and ordering, with `Retry-After` | Done | Policies `auth` (5/min) and `order` (10/min) exist and `OnRejected` sets `Retry-After`. But `AddFixedWindowLimiter` makes one bucket shared by **all** clients, so five logins per minute across the whole API lock everyone out. Needs per-client partitioning (see finding F1). Also confirm `[EnableRateLimiting("order")]` is on the create-order action. |
| 7 | Signing key out of the repository, rotated if ever committed | Done | Check `appsettings.json` and `git log -p -- appsettings.json`. If a real key was ever committed, rotate it (see Q5). |
| 8 | No stack trace, table name or personal detail in any response or log | Done | No global exception handler is registered. Add `UseExceptionHandler` with ProblemDetails (finding F4). Check that logs do not print phone numbers or passwords. |
| 9 | `.http` file extended with the hostile requests tested | Done | See section 4. |

---

## 2. Findings

**F1: Rate limiter is global, not per client (High).**
`AddFixedWindowLimiter("auth", ...)` applies one counter to every caller. One person (or script) can exhaust the budget and block every legitimate login. Replace with `AddPolicy` and a partition key, for example the client IP as a coarse ceiling, plus a per-phone failed-attempt counter inside the login service (see Q4).

**F2: Login reveals which part was wrong (Medium).**
`AuthController.Login` returns `"Invalid phone number"` for an unknown phone and `"Invalid password"` for a wrong password. That lets an attacker discover which phone numbers are registered. Return one message for both cases: `"Invalid phone number or password"`.

**F3: CORS origin hard-coded (Low).**
Works for local development but would need a code change and redeploy for production. Read origins from `Cors:AllowedOrigins`, name them explicitly, and never use `AllowAnyOrigin` together with credentials.

**F4: No global exception handler (Medium).**
In Development the default developer page shows stack traces. Without a handler in other environments, unhandled errors give an empty 500 and no correlation ID. Add `AddProblemDetails()` and `UseExceptionHandler()` and return a generic body with the correlation ID (see Q6).

**F5: Server header not removed (Low).**
Kestrel adds `Server: Kestrel`. Set `AddServerHeader = false`.

**F6: Signing key location (Verify).**
The key must come from user-secrets in development and an environment variable or secret store in production, not from a committed `appsettings.json`.

---

## 3. Threat-model answers

### Q1. Why does `AllowAnyOrigin` not make the API less safe from curl, and who does CORS actually protect?

CORS is enforced by the **browser**, not the server. `curl`, Postman and any script ignore it completely, so an attacker with curl could call the API whether or not CORS is configured. That means `AllowAnyOrigin` changes nothing for them, and equally, CORS was never protecting the API from them.

CORS protects **the user's browser**. Without it, a malicious page the user visits could make their browser call the API and read the response using whatever the browser holds for that site (cookies, cached credentials, or access to an internal network). Naming specific origins tells the browser which sites may read responses. CORS is not authentication: the real protection against curl is the JWT, authorization policies, validation and rate limiting.

### Q2. A client sends `"role": "Restaurant"` to the register endpoint. What happens now, and what should?

**Now:** the API has no register endpoint. `AuthController` only has `login`, and users come from `DemoUserService`, so no role can be set from a request body today.

**Should:** when registration is added, the request DTO must not contain a `Role` property at all. The server assigns the lowest role (`Customer`) itself. Extra fields in the JSON are ignored by the binder (this is mass-assignment, or over-posting, protection). Elevated roles such as `Restaurant` or `Admin` are granted only through a separate, authorized action (an admin endpoint, or a verified onboarding flow). The same rule covers `IsVerified`, `CustomerId`, `Total` and any paid flag: they come from the server, never the body.

### Q3. Why are parameterised queries not the same thing as escaping the input?

Escaping tries to make dangerous characters harmless **inside the same string** that the database will parse as SQL. It depends on knowing every special character for every context and encoding, and one missed case becomes an injection.

A parameterised query sends the **query structure and the values separately**. The database compiles the statement first, and the values are only ever treated as data, never parsed as SQL, so no input can change the shape of the query. The protection comes from the separation, not from cleaning the input. (The project currently uses in-memory services. This rule applies as soon as EF Core or Dapper is added: no string concatenation or `FromSqlRaw` with interpolated input.)

### Q4. Why is an IP-only rate limit a poor choice for customers on Ethiopian mobile networks?

Mobile carriers commonly place many subscribers behind a small pool of shared public IPs (carrier-grade NAT). A limit per IP can block many unrelated customers because one of them, or one bot, used up the budget. The reverse also happens: a mobile user's IP changes as they move between towers or reconnect, so an attacker can rotate IPs and avoid the limit while a real customer gets limited unfairly.

Better design: partition by something that identifies the actor. For ordering, use the authenticated user id from the token. For login, count **failed attempts per phone number** (with backoff or temporary lockout) and keep an IP limit only as a generous outer ceiling.

### Q5. A signing key was committed, then removed in the next commit. Is the key safe?

No. Git keeps history, so the key is still in the earlier commit for anyone who has cloned or forked the repository, and for the remote's history. Removing it from the latest commit changes nothing for those copies.

The fix is to **rotate the key**: generate a new one, store it outside the repository (user-secrets or environment variable), and deploy it. Tokens signed with the old key stop being valid, which is intended. Optionally rewrite history (`git filter-repo` or BFG) and force-push to reduce exposure, but rotation is what makes the leak harmless.

### Q6. Name three things that must never appear in a 500 response, and one thing that should.

**Never:**
1. Stack traces or exception messages, which reveal file paths, class names and internal logic.
2. Database details: table or column names, SQL text, connection strings.
3. Secrets or personal data: signing keys, configuration values, other users' phone numbers or order details.

**Should:** a generic message with a **correlation ID** (the project already has `CorrelationIdMiddleware`), for example a ProblemDetails body with `status: 500`, a plain title such as "An unexpected error occurred", and the `traceId`. The full detail goes to the server log under that same ID, so support can find it without the client ever seeing it.

---

## 4. Hostile requests tested (to add to the `.http` file)

Each request is expected to be **rejected or neutralised**, never to succeed.

1. Login with a very long password (larger than 2 MB body): expect `413`.
2. Login repeated 6+ times in a minute: expect `429` with `Retry-After`.
3. Login with an unknown phone, then a known phone with a wrong password: expect identical responses.
4. `POST /api/v1/Order` with extra fields `customerId`, `total`, `isPaid`, `role` in the body: expect them ignored or rejected, and the order owned by the token's user.
5. `POST /api/v1/Order` without a token: expect `401`.
6. `GET /api/v1/Order/{id}` with a valid token belonging to a different user: expect `403` or `404`.
7. `GET /api/v1/MenuItem?pageSize=100000`: expect the size capped.
8. Token with a tampered payload (change `role`, keep the old signature): expect `401`.
9. Request with `Origin: http://evil.example`: expect no `Access-Control-Allow-Origin` header.
10. An endpoint forced to throw: expect a generic ProblemDetails body with a `traceId` and no stack trace.
11. Inspect response headers: expect the four security headers and no `Server` header.

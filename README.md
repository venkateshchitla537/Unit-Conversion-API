# Unit Conversion API

> A friendly little web service that converts numbers between everyday units of
> measurement — **length, mass, temperature, volume, and time** — and is built
> like a real, production‑grade product (logging, security, rate limits, health
> checks, the lot).

---

## 📖 What is this, in plain English?

Imagine you have a calculator that *only* converts measurements.
You ask it:

> "Hey, how many **miles** is **5 kilometres**?"

…and it replies:

> "**3.106856 miles.**"

This project is exactly that calculator, except:

- It lives on the internet (it's a **web API**), so any phone app, website,
  spreadsheet, or other program can ask it questions.
- It speaks a simple language called **JSON** (just structured text).
- It can convert between **5 categories** of units:
  **length**, **mass (weight)**, **volume**, **time**, and **temperature**.
- It is built to be **fast, safe, and reliable** — the same way real banks and
  airlines build their software.

You don't need to know any programming to *use* it. You only need to know how
to send it a little message and read its reply.

---

## 🎯 Why would anyone want this?

Here are some real, everyday scenarios where a service like this earns its keep.

### 1. 🛒 An online shop that ships worldwide
A customer in the **US** is buying a parcel listed in **kilograms**. The shop's
website silently calls this API to show the weight as **pounds** for that
customer, and to show **inches** instead of **centimetres** for the box size.
No more confused customers, no more returns because "I thought that was inches!"

### 2. 👩‍🍳 A recipe app
The recipe says **"200 ml of milk"** but the user lives in the US and only owns
**cup-and-fluid-ounce** measuring jugs. The app calls this API and shows them
**"≈ 6.76 fluid ounces"** alongside the original. Same recipe, no maths
homework for the cook.

### 3. 🏃 A fitness / running app
The user logs a run in **kilometres** but their friend prefers **miles**. The
treadmill spits out **calories**, the gym scale gives weight in **stones**, and
the holiday hotel's gym uses **pounds**. The app stores everything in one
standard unit internally and uses this API to display whatever each user
prefers.

### 4. ✈️ A travel website
A British traveller is checking the weather in Florida. The forecast comes back
in **Fahrenheit** ("expect 95°F today!") but they don't have an intuitive feel
for that number. The site calls the API and shows them **"≈ 35°C — bring
sunscreen."**

### 5. 🏭 A factory dashboard
Sensors on a production line report **temperatures** in different scales
depending on the manufacturer (some in **°C**, some in **°F**, the old German
one in **Kelvin**). The dashboard converts them all into a single unit before
charting them, so the operator sees one consistent picture.

### 6. 🧪 A school science tool
A teacher wants students to *experiment* with conversions live in class
("Type any value, see it instantly in three other units!") without trusting
random websites. They self‑host this API on the school's network — it stays
private, free, and always available.

---

## 🧮 What can it convert?

| Category | Example units it understands |
| --- | --- |
| **Length** | metre (m), kilometre (km), centimetre (cm), millimetre (mm), mile (mi), yard (yd), foot (ft), inch (in), nautical mile (nmi) |
| **Mass / weight** | kilogram (kg), gram (g), milligram (mg), metric ton (t), pound (lb), ounce (oz), stone (st) |
| **Volume** | litre (l), millilitre (ml), cubic metre (m³), US gallon (galus), UK gallon (galuk) |
| **Time** | second (s), millisecond (ms), minute (min), hour (h), day (d) |
| **Temperature** | Kelvin (k), Celsius (c), Fahrenheit (f), Rankine (r) |

You can use the short code (`km`) **or** a friendly alias (`kilometer`,
`kilometers`, `kilometre`). Capitalisation does not matter.

Need a new unit? It's a 30‑second change in a configuration file —
**no programming required.** See "Adding new units" below.

---

## 🚀 Try it out in 60 seconds

### Step 1 — Install .NET 10
Download from [dotnet.microsoft.com/download](https://dotnet.microsoft.com/download).
This is a free, official Microsoft installer.

### Step 2 — Start the API
Open a terminal in the project folder and run:

```powershell
dotnet run --project src/UnitConversion.Api
```

You should see a message like:

```
Now listening on: http://localhost:5125
Now listening on: https://localhost:7151
```

That means the API is up and waiting.

### Step 3 — Open the visual playground
In your browser, visit:

> **<https://localhost:7151/scalar/v1>**

You will see a beautiful interactive page (powered by **Scalar**) that lists
every endpoint, lets you fill in a form, click **Send**, and see the live
response. Great for non‑developers!

### Step 4 — Or call it from the command line
Want to do it the geeky way? Try this in PowerShell:

```powershell
curl -X POST http://localhost:5125/api/v1/conversions/convert `
     -H "Content-Type: application/json" `
     -H "X-Api-Key: dev-local-key-change-me" `
     -d '{ "value": 100, "fromUnit": "c", "toUnit": "f" }'
```

You should see:

```json
{
  "originalValue": 100,
  "convertedValue": 212,
  "fromUnit": "c",
  "toUnit": "f",
  "category": "temperature"
}
```

🎉 **You just converted 100 °C to 212 °F over the internet.**

---

## 🔑 About the "API key"

The API is **locked by default** — random strangers on the internet can't use
it without a password. That password is called an **API key**, and you send it
as a header named `X-Api-Key` with every request.

- For local development the key is **`dev-local-key-change-me`** (set in
  `appsettings.Development.json`).
- For production, **replace** the placeholder value in `appsettings.json` with
  a real, secret key stored somewhere safe (Azure Key Vault, AWS Secrets
  Manager, environment variables — anywhere except your code).
- You can also turn on **JWT** (JSON Web Token) authentication if you already
  have a corporate identity provider like Azure AD, Okta, or Auth0.

If you forget the key you'll get a polite **`401 Unauthorized`** response.

---

## 📚 More example requests

### Length — kilometres ➜ miles
```http
POST /api/v1/conversions/convert
Content-Type: application/json
X-Api-Key: dev-local-key-change-me

{ "value": 5, "fromUnit": "kilometers", "toUnit": "miles" }
```
**Reply:** `convertedValue: 3.1068559611866697`

### Mass — kilograms ➜ pounds
```http
POST /api/v1/conversions/convert
Content-Type: application/json
X-Api-Key: dev-local-key-change-me

{ "value": 10, "fromUnit": "kg", "toUnit": "lb" }
```
**Reply:** `convertedValue: 22.0462262184878`

### Volume — litres ➜ US gallons
```http
POST /api/v1/conversions/convert
Content-Type: application/json
X-Api-Key: dev-local-key-change-me

{ "value": 20, "fromUnit": "l", "toUnit": "galus" }
```
**Reply:** `convertedValue: 5.283440450596879`

### Time — hours ➜ seconds
```http
POST /api/v1/conversions/convert
Content-Type: application/json
X-Api-Key: dev-local-key-change-me

{ "value": 2, "fromUnit": "h", "toUnit": "s" }
```
**Reply:** `convertedValue: 7200`

### List everything the API can do
```http
GET /api/v1/conversions/categories
X-Api-Key: dev-local-key-change-me
```

### List only the length units
```http
GET /api/v1/conversions/units?category=length
X-Api-Key: dev-local-key-change-me
```

There is also a ready‑to‑run `UnitConversion.Api.http` file inside
`src/UnitConversion.Api/` that you can open in Visual Studio or VS Code and
execute with a single click.

---

## 🛡️ Built‑in safety nets

Even though this is "just a unit converter", it is engineered like a real
product. Here is what is protecting you out of the box:

| Feature | What it actually does |
| --- | --- |
| **API key / JWT login** | Stops anonymous strangers from hammering your service. |
| **Rate limiting** | Each caller gets at most **100 requests per minute**. The 101st gets a polite "slow down, try again in a moment". |
| **Circuit breaker** | If something goes badly wrong internally, the API briefly stops accepting work so it can recover, instead of melting down. |
| **Security headers** | Every response includes modern browser‑safety headers (CSP, HSTS, X‑Frame‑Options, etc.) so the API can't be misused inside a webpage. |
| **Request size limit** | Refuses payloads larger than 64 KB (a unit conversion is a handful of bytes — anything bigger is suspicious). |
| **CORS** | Only the websites *you* list are allowed to call this API from a browser. |
| **Structured logging** | Every request gets a unique **Correlation ID** so you can trace exactly what happened, end to end. |
| **Health checks** | `/health`, `/health/live`, `/health/ready` so a cloud platform (Kubernetes, Azure App Service, AWS ECS…) can tell at a glance whether the service is alive and ready. |
| **Validated configuration** | If your `appsettings.json` is broken, the API refuses to start instead of crashing later in production. |

---

## ➕ Adding new units (without writing any code)

Open `src/UnitConversion.Api/appsettings.json` and find the `UnitConversion`
section. You'll see two lists:

- `LinearCategories` — anything that scales by a simple multiplier
  (1 km = 1000 m, 1 lb = 0.4536 kg, …).
- `AffineCategories` — anything with an offset (temperatures: °C ≠ 0 when K = 0).

### Add a new linear unit
Want to add **furlongs** to the `length` category? Add one line:

```json
{ "Code": "fur", "DisplayName": "Furlong", "Factor": 201.168, "Aliases": [ "furlong", "furlongs" ] }
```

Restart the API. Done. You can now convert furlongs to anything else in the
`length` category, and the new unit shows up automatically in
`GET /api/v1/conversions/units`.

### Add a brand new category
Want to add **pressure** (Pascals, bars, PSI)? Add a whole new entry under
`LinearCategories`:

```json
{
  "Name": "pressure",
  "BaseUnit": "pa",
  "Units": [
    { "Code": "pa",  "DisplayName": "Pascal", "Factor": 1.0 },
    { "Code": "bar", "DisplayName": "Bar",    "Factor": 100000.0 },
    { "Code": "psi", "DisplayName": "PSI",    "Factor": 6894.757 }
  ]
}
```

Restart. The new category is live. **Zero lines of code changed.**

The configuration is validated when the API boots, so typos
(missing base unit, duplicate codes, negative factors, …) are caught
immediately with a clear error message — not at 3 AM in production.

---

## 🧑‍💻 For developers

> *If you only care about *using* the API, you can stop reading here.*
> *The rest is for the people who maintain, extend, or deploy it.*

### Solution layout

```
UnitConversion.slnx
├── src/
│   ├── UnitConversion.Domain          – Pure abstractions, value objects, domain exceptions (zero deps)
│   ├── UnitConversion.Application     – CQRS commands/queries, MediatR pipeline behaviours, validators
│   ├── UnitConversion.Infrastructure  – Strategy implementations + configuration-driven registry
│   └── UnitConversion.Api             – ASP.NET Core host, controllers, middleware, security, resilience, OpenAPI
└── tests/
    ├── UnitConversion.UnitTests        – xUnit + Shouldly + NSubstitute (domain, app, infra)
    └── UnitConversion.IntegrationTests – WebApplicationFactory end-to-end tests (auth, headers, endpoints)
```

Dependencies flow inward only: `Api → Infrastructure → Application → Domain`.
The `Domain` project has **zero** external dependencies.

### Tech stack at a glance

| Concern | Choice |
| --- | --- |
| Runtime | .NET 10, C# 14, nullable enabled, `TreatWarningsAsErrors` |
| Architecture | Clean Architecture + CQRS |
| Dispatch | MediatR 12 (`ConvertCommand`, `GetCategoriesQuery`, `GetUnitsQuery`) |
| Validation | FluentValidation (registered as a MediatR pipeline behaviour) |
| Strategy | `IConversionStrategy` → `LinearConversionStrategy` + `AffineConversionStrategy` |
| Configuration | Options pattern with `ValidateDataAnnotations().ValidateOnStart()` |
| Resilience | ASP.NET sliding‑window `RateLimiter` + Polly v8 `ResiliencePipeline` (circuit breaker) |
| Security | API Key + JWT Bearer + composite `ApiKeyOrJwt` policy scheme + security‑headers middleware + restrictive CORS + body cap + `ForwardedHeaders` |
| Observability | Serilog (Console + rolling File), correlation IDs, `UseSerilogRequestLogging`, MediatR `LoggingBehavior` |
| API surface | Asp.Versioning.Mvc (URL segment + header), Microsoft.AspNetCore.OpenApi, Scalar UI |
| Errors | RFC 7807 `ProblemDetails` via `IExceptionHandler` |
| Health | `/health`, `/health/live`, `/health/ready` with a custom registry check |
| Testing | xUnit 2.9, Shouldly 4.3, NSubstitute 5.3, Microsoft.AspNetCore.Mvc.Testing 10 |
| Build hygiene | `Directory.Build.props`, Central Package Management, `.editorconfig`, pinned `NuGet.config` |
| Container | Multi‑stage `Dockerfile` with non‑root user and HEALTHCHECK |

### Building and testing

```powershell
dotnet restore
dotnet build  --no-restore
dotnet test   --no-build
```

Current status: **74 / 74 tests passing** (46 unit + 28 integration).

### Key design choices

- **Clean Architecture** — UI/HTTP concerns are in `Api`, business orchestration
  in `Application`, technology details in `Infrastructure`, abstractions in
  `Domain`. You can rip out ASP.NET Core and replace it with anything (gRPC, a
  CLI, a queue worker) without touching `Application` or `Domain`.
- **CQRS via MediatR** — every operation is a `Command` or `Query`. Controllers
  are thin adapters; cross‑cutting concerns (logging, validation, circuit
  breaker) are pipeline behaviours that run around *every* handler.
- **Strategy pattern** — adding a brand new conversion algorithm (e.g. a
  logarithmic scale for sound or earthquake magnitude) is an Open/Closed
  change: implement `IConversionStrategy`, register in DI, done. No existing
  code modified.
- **Configuration‑driven catalogue** — units live in `appsettings.json`, are
  bound to strongly typed options, and validated at startup. Want a different
  source (DB, Redis, REST)? Replace only `IConversionStrategyResolver`.
- **Resilience** — sliding‑window rate limiter keyed by client IP (429 +
  `Retry‑After`) and Polly v8 circuit breaker around the MediatR pipeline.
  Validation / unknown‑unit errors are deliberately **excluded** from breaker
  counts.
- **Security headers** — `SecurityHeadersMiddleware` applies CSP,
  `X‑Frame‑Options: DENY`, `Referrer‑Policy: no-referrer`, COOP/CORP, a
  restrictive `Permissions‑Policy`, and strips `Server` / `X‑Powered‑By`.
- **Observability** — Serilog Console + rolling File sinks, enriched with
  machine, environment, thread, process, and a per‑request `CorrelationId`
  propagated via the `X‑Correlation‑ID` header.

### Project conventions

- File‑scoped namespaces, `Nullable` enabled, `TreatWarningsAsErrors`.
- `_camelCase` private fields, enforced via `.editorconfig`.
- One feature per folder under `Features/<Area>/<Commands|Queries>/<UseCase>`.
- **No business logic in controllers** — they only translate HTTP ⇄ MediatR.
- New units = **configuration** change. New algorithms = new
  `IConversionStrategy` implementation.

### Where to look first

| Want to understand… | Open this file |
| --- | --- |
| How a request flows end‑to‑end | `src/UnitConversion.Api/Program.cs` |
| The HTTP surface | `src/UnitConversion.Api/Controllers/V1/ConversionsController.cs` |
| The conversion algorithms | `src/UnitConversion.Infrastructure/Strategies/*.cs` |
| How units are catalogued | `src/UnitConversion.Infrastructure/Registry/ConversionStrategyResolver.cs` |
| The CQRS layer | `src/UnitConversion.Application/Features/Conversion/` |
| Security wiring | `src/UnitConversion.Api/Security/SecurityServiceCollectionExtensions.cs` |
| Rate limit + circuit breaker | `src/UnitConversion.Api/Resilience/` |
| Defaults for everything | `src/UnitConversion.Api/appsettings.json` |

---

## 🐳 Running in Docker

```powershell
docker build -t unit-conversion-api -f src/UnitConversion.Api/Dockerfile .
docker run --rm -p 8080:8080 unit-conversion-api
```

Then call `http://localhost:8080/health` to confirm it's up.

---

## ❓ Frequently asked questions

**Q: I sent a request and got `401 Unauthorized`. What happened?**
A: You forgot the `X-Api-Key` header, or the key is wrong. For local
development the key is `dev-local-key-change-me`.

**Q: I sent a lot of requests very quickly and got `429 Too Many Requests`.**
A: You hit the rate limit (100 requests per minute by default). Wait a moment
and try again. Increase the limit in `appsettings.json` if you need to.

**Q: Can I add my own unit / language / category?**
A: Yes — see "Adding new units" above. No code changes required.

**Q: Where do the log files go?**
A: A new file per day under `logs/unit-conversion-YYYYMMDD.log`, kept for 14
days. Also written to the console in real time.

**Q: Is this API safe to expose on the public internet?**
A: It has the right pieces (auth, rate limit, security headers, HSTS, CORS,
body cap). For a true public deployment you should also: (1) put it behind a
managed gateway (Azure API Management, AWS API Gateway, Cloudflare), (2) store
the API keys in a real secret manager, (3) enable HTTPS at the edge, and
(4) wire JWT to your corporate identity provider.

---

## 📜 License

This project is provided as‑is for educational and reference purposes. Adapt
freely to your own needs.

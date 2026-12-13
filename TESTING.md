# Testing

## Backend — xUnit

.NET unit tests live under `tests/VoiceDiagnostic.UnitTests` and run with **xUnit**.

```bash
dotnet test
```

## Frontend — Jasmine + Karma

Angular unit tests use **Jasmine** assertions executed by the **Karma** test runner.

```bash
cd web
npm run test:ci
```

`karma.conf.js` configures ChromeHeadless and coverage output under `web/coverage/`.

# Realtime Voice Diagnostic Agent

Home appliance troubleshooting over a realtime voice-style session. ASP.NET Core 8 + Angular 19: inbound call session, turn-taking agent loop, tool invocations, vision inspection, and technician scheduling. The local console uses text turns so you can exercise the full bridge without Twilio or OpenAI credentials.

## Solution layout

| Project | Role |
|---------|------|
| `VoiceDiagnostic.Domain` | `CallSession`, `DiagnosisHypothesis`, `AppointmentSlot`, `ToolInvocation`, session states |
| `VoiceDiagnostic.Application` | `IDiagnosticAgent`, `ISchedulingService`, `ICallSessionStore`, `IVisionInspectionService`, orchestrator |
| `VoiceDiagnostic.Infrastructure` | Rule-based agent (washer / fridge / dishwasher), in-memory store & scheduling, local vision adapter, OpenAI/Twilio options |
| `VoiceDiagnostic.Api` | REST + SignalR hub on port **5090** |
| `VoiceDiagnostic.UnitTests` | Agent and orchestrator coverage |
| `web/` | Angular 19 call console |

### Session states

`Ringing` → `InProgress` → `Resolved` | `Escalated`

## Prerequisites

- .NET 8 SDK
- Node.js 20+

## Run the API

```bash
export DOTNET_ROOT=$HOME/.dotnet
export PATH=$HOME/.dotnet:$PATH
export DOTNET_CLI_TELEMETRY_OPTOUT=1

dotnet restore VoiceDiagnostic.sln
dotnet build VoiceDiagnostic.sln
dotnet run --project src/VoiceDiagnostic.Api
```

- REST base: `http://localhost:5090`
- Health: `GET /health`
- SignalR: `/hubs/voice`
- Swagger (Development): `/swagger`

### Key endpoints

| Method | Path | Purpose |
|--------|------|---------|
| `POST` | `/api/sessions` | Start a call (`StartCall`) |
| `GET` | `/api/sessions/{id}` | Session snapshot |
| `POST` | `/api/sessions/{id}/messages` | Process caller utterance |
| `POST` | `/api/sessions/{id}/appointments` | Book technician slot |
| `POST` | `/api/sessions/{id}/photos` | Attach photo analysis |
| `GET` | `/api/appointments/slots` | Available windows |

CORS allows localhost and 127.0.0.1 Angular origins with credentials.

### Configuration

`appsettings.json` includes empty defaults for optional cloud providers:

```json
"OpenAi": { "ApiKey": "", "Model": "gpt-4o-realtime-preview" },
"Twilio": { "AccountSid": "", "AuthToken": "", "VoiceWebhookUrl": "", "FromNumber": "" }
```

Wire credentials when swapping the local agent and vision adapters for hosted providers.

## Run the Angular console

```bash
export NG_CLI_ANALYTICS=false
cd web
npm install
npm start
```

Open `http://localhost:4200`. The UI talks to `http://localhost:5090` (`apiBaseUrl` in `environment.ts`).

Features:

- **Call console** — start a session, send caller turns, watch agent replies and tools
- **Hypothesis panel** — ranked appliance intents and recommended steps
- **Schedule booking** — reserve an in-memory technician slot
- **Photo inspection** — upload an image for multimodal analysis

## Tests

```bash
dotnet test VoiceDiagnostic.sln
```

## Production Angular build

```bash
cd web
npm run build
```

## Architecture notes

The API orchestrates sessions through application services. Infrastructure supplies a `RuleBasedDiagnosticAgent` that implements the same contracts a Twilio Media Streams + realtime model bridge would use: session lifecycle, tool traces, escalation, and booking side effects pushed over SignalR.

## Testing

- **xUnit** — `dotnet test` (see `tests/`)
- **Jasmine + Karma** — `cd web && npm run test:ci`

Details: [TESTING.md](./TESTING.md)

## Docker

```bash
docker compose up --build
```

- API: `Dockerfile` (ASP.NET Core 8)
- Web: `Dockerfile.web` (Angular build + nginx)

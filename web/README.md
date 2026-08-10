# Voice Diagnostic — Angular console

Angular 19 front end for the realtime voice diagnostic agent demo.

## Develop

Start the ASP.NET Core API on `http://localhost:5090`, then:

```bash
export NG_CLI_ANALYTICS=false
npm install
npm start
```

`apiBaseUrl` is configured in `src/environments/environment.ts`.

## Production build

```bash
npm run build
```

Output lands in `dist/web`.

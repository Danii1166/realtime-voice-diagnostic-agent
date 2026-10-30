const fs = require('fs');
const api = process.env.API_BASE_URL || 'http://localhost:5090';
for (const f of [
  'src/environments/environment.ts',
  'src/environments/environment.development.ts',
  'src/environments/environment.production.ts'
]) {
  if (!fs.existsSync(f)) continue;
  const next = fs.readFileSync(f, 'utf8').replace(/apiBaseUrl:\s*'[^']*'/g, `apiBaseUrl: '${api}'`);
  fs.writeFileSync(f, next);
}
console.log('apiBaseUrl ->', api);

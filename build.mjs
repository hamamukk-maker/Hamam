// Build the web version of Hamam, mirroring the kurdistan-run layout:
//   index.html        loader page (fetches game/part-*.txt, joins, runs it)
//   game/part-XX.txt  the bundled game JS split into <=750,000-byte chunks
//   src/game.js       game source        src/template.html  page/UI template
// Everything needed lives in this repo: `npm install && npm run build`.
// Optional: `node build.mjs --standalone=/path/hamam-run.html` also writes a
// single self-contained HTML file with the bundle inlined (works offline).
import { build } from 'esbuild';
import { readFileSync, writeFileSync, mkdirSync, rmSync, readdirSync } from 'node:fs';
import { dirname } from 'node:path';

const CHUNK = 750_000;
const standaloneArg = process.argv.find((a) => a.startsWith('--standalone='));

const result = await build({
  entryPoints: ['src/game.js'],
  bundle: true,
  minify: true,
  format: 'iife',
  target: ['es2020'],
  write: false,
  logLevel: 'info',
});
const bundle = result.outputFiles[0].text;
const template = readFileSync('src/template.html', 'utf8');
if (!template.includes('__GAME_SCRIPT__')) throw new Error('template missing __GAME_SCRIPT__ placeholder');

// Split the bundle into <=750,000-byte UTF-8 chunks without splitting a
// multi-byte character across chunks.
const bytes = Buffer.from(bundle, 'utf8');
const parts = [];
let offset = 0;
while (offset < bytes.length) {
  let end = Math.min(offset + CHUNK, bytes.length);
  while (end < bytes.length && (bytes[end] & 0xc0) === 0x80) end--; // back off continuation bytes
  parts.push(bytes.subarray(offset, end).toString('utf8'));
  offset = end;
}

mkdirSync('game', { recursive: true });
for (const f of readdirSync('game')) if (/^part-\d+\.txt$/.test(f)) rmSync(`game/${f}`);
parts.forEach((part, i) => {
  writeFileSync(`game/part-${String(i).padStart(2, '0')}.txt`, part);
});

const loader = `
(async () => {
  const total = ${parts.length};
  const label = document.getElementById('loadText');
  try {
    const chunks = new Array(total);
    let done = 0;
    await Promise.all(Array.from({ length: total }, async (_, i) => {
      const name = 'game/part-' + String(i).padStart(2, '0') + '.txt';
      const res = await fetch(name);
      if (!res.ok) throw new Error(name + ' ' + res.status);
      chunks[i] = await res.text();
      done++;
      if (label) label.textContent = 'بارکردن… ' + Math.round((done / total) * 100) + '%';
    }));
    (0, eval)(chunks.join(''));
  } catch (err) {
    console.error(err);
    if (label) label.textContent = 'هەڵە لە بارکردندا — تکایە پەڕەکە نوێ بکەرەوە';
  }
})();
`;
writeFileSync('index.html', template.replace('__GAME_SCRIPT__', () => loader));

if (standaloneArg) {
  const out = standaloneArg.slice('--standalone='.length);
  mkdirSync(dirname(out), { recursive: true });
  const safe = bundle.replace(/<\/script/gi, '<\\/script');
  writeFileSync(out, template.replace('__GAME_SCRIPT__', () => safe));
  console.log('standalone:', out);
}
console.log(`bundle ${bytes.length} bytes -> ${parts.length} part(s), index.html written`);

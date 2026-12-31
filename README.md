Subway Surfers Resurferd

## وەشانی وێب (Web version)

وەشانێکی وێبی یارییەکە لەم ڕیپۆزیتۆرییەدا هەیە و لە وێبگەڕدا کاردەکات (Three.js)، بە هەمان شێوازی پڕۆژەی `kurdistan-run`:

- `index.html` — پەڕەی دەستپێک؛ بەشەکانی `game/part-*.txt` بار دەکات و یارییەکە دەستپێدەکات
- `game/part-*.txt` — کۆدی یارییەکە (bundle) دابەشکراوە بۆ بەشی بچووک
- `src/game.js` و `src/template.html` — سەرچاوەی یارییەکە
- `build.mjs` — دروستکردنەوەی `index.html` و بەشەکان لە سەرچاوەکە

### تێستکردن

- **GitHub Pages:** لە Settings → Pages → Deploy from a branch → `main` / (root) هەڵبژێرە، ئینجا لینکەکە بکەرەوە. تێبینی: ئەم ڕیپۆزیتۆرییە تایبەتە (private)، بۆیە GitHub Pages لەوانەیە پێویستی بە پلانی پارەدار (وەک GitHub Pro) هەبێت.
- **بێ Pages:** فایلێکی تاکی تەواو دروست بکە و لە وێبگەڕەکەتدا بیکەرەوە:
  `npm install && node build.mjs --standalone=hamam-run.html`
- **لە کۆمپیوتەرەکەت:** `npm install && npm run build`، ئینجا سێرڤەرێکی بچووک بکەرەوە (بۆ نموونە `npx serve .`) و `index.html` بکەرەوە.

کۆنتڕۆڵ: تیرەکانی کیبۆرد (⬅️➡️⬆️⬇️) یان swipe لە مۆبایلدا.

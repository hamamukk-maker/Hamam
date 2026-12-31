// ڕاکردنی حەمام — original endless runner for the Hamam web version.
// All geometry/materials are created in code; no external assets.
import * as THREE from 'three';

const $ = (id) => document.getElementById(id);
const LANES = [-2.2, 0, 2.2];
const BEST_KEY = 'hamam-run-best';

let state = 'menu'; // menu | playing | paused | crashing | gameover
let lane = 1;
let playerX = 0;
let playerY = 0;
let vy = 0;
let grounded = true;
let slideTimer = 0;
let speed = 6;
let distance = 0;
let score = 0;
let coins = 0;
let runTime = 0;
let crashTimer = 0;
let spawnIn = 30;
let best = Number(localStorage.getItem(BEST_KEY) || 0);

// ---------- renderer / scene ----------
const renderer = new THREE.WebGLRenderer({ antialias: true });
renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
renderer.setSize(window.innerWidth, window.innerHeight);
renderer.shadowMap.enabled = true;
renderer.shadowMap.type = THREE.PCFSoftShadowMap;
$('game').appendChild(renderer.domElement);

const scene = new THREE.Scene();
scene.background = new THREE.Color(0x87ceeb);
scene.fog = new THREE.Fog(0x87ceeb, 45, 115);

const camera = new THREE.PerspectiveCamera(62, window.innerWidth / window.innerHeight, 0.1, 300);
camera.position.set(0, 5.4, 8);

scene.add(new THREE.HemisphereLight(0xcfe8ff, 0x8a7a5a, 1.15));
const sun = new THREE.DirectionalLight(0xfff2d8, 2.2);
sun.position.set(18, 30, 10);
sun.castShadow = true;
sun.shadow.mapSize.set(2048, 2048);
sun.shadow.camera.left = -25; sun.shadow.camera.right = 25;
sun.shadow.camera.top = 35; sun.shadow.camera.bottom = -35;
sun.shadow.camera.far = 90;
scene.add(sun);

const mat = (color, opts = {}) => new THREE.MeshStandardMaterial({ color, roughness: 0.85, metalness: 0.05, ...opts });
function box(w, h, d, color, x = 0, y = 0, z = 0, opts) {
  const m = new THREE.Mesh(new THREE.BoxGeometry(w, h, d), mat(color, opts));
  m.position.set(x, y, z);
  m.castShadow = true; m.receiveShadow = true;
  return m;
}

// ---------- static track ----------
const ballast = new THREE.Mesh(new THREE.PlaneGeometry(9.5, 260), mat(0x6b6259));
ballast.rotation.x = -Math.PI / 2; ballast.position.set(0, -0.02, -100);
ballast.receiveShadow = true;
scene.add(ballast);
for (const side of [-1, 1]) {
  const grass = new THREE.Mesh(new THREE.PlaneGeometry(90, 260), mat(0x5da85c));
  grass.rotation.x = -Math.PI / 2; grass.position.set(side * 49.5, -0.06, -100);
  grass.receiveShadow = true;
  scene.add(grass);
}
const railMat = mat(0xb8c0c8, { roughness: 0.35, metalness: 0.8 });
for (const laneX of LANES) for (const off of [-0.55, 0.55]) {
  const rail = new THREE.Mesh(new THREE.BoxGeometry(0.09, 0.12, 260), railMat);
  rail.position.set(laneX + off, 0.08, -100);
  scene.add(rail);
}

// Recycling scenery: sleepers, buildings, trees, lamps, clouds.
const movers = []; // {obj, wrap} moves +z with world speed, wraps to far end
function addMover(obj, wrapLength) { scene.add(obj); movers.push({ obj, wrapLength }); return obj; }

const sleeperGeo = new THREE.BoxGeometry(8.4, 0.09, 0.42);
const sleeperMat = mat(0x5a4632);
for (let i = 0; i < 90; i++) {
  const s = new THREE.Mesh(sleeperGeo, sleeperMat);
  s.position.set(0, 0.02, 10 - i * 1.35);
  s.receiveShadow = true;
  addMover(s, 90 * 1.35);
}
const buildingColors = [0xf2c894, 0xe8a2a2, 0xa8c8e8, 0xf7e3a1, 0xc3b2e0, 0x9fd4c0, 0xf5b971];
for (let i = 0; i < 26; i++) {
  for (const side of [-1, 1]) {
    const h = 5 + Math.random() * 13;
    const b = box(5 + Math.random() * 3, h, 6, buildingColors[(i + (side > 0 ? 3 : 0)) % buildingColors.length],
      side * (10.5 + Math.random() * 3), h / 2, 12 - i * 9.5 - Math.random() * 3);
    b.castShadow = false;
    // a few lit windows
    for (let w = 0; w < 6; w++) {
      const win = box(0.7, 0.9, 0.06, Math.random() < 0.4 ? 0xffe9a8 : 0x3a5a78,
        (Math.random() - 0.5) * 3.4, (Math.random() - 0.5) * (h - 2), side > 0 ? -3.03 : 3.03);
      win.castShadow = false;
      b.add(win);
    }
    addMover(b, 26 * 9.5);
  }
}
for (let i = 0; i < 30; i++) {
  for (const side of [-1, 1]) {
    const tree = new THREE.Group();
    tree.add(box(0.28, 1.3, 0.28, 0x7a5230, 0, 0.65, 0));
    const crown = new THREE.Mesh(new THREE.IcosahedronGeometry(1.15, 0), mat(0x2e8b47));
    crown.position.y = 2.1; crown.castShadow = true;
    tree.add(crown);
    tree.position.set(side * (6.2 + Math.random() * 1.2), 0, 10 - i * 8.4 - Math.random() * 4);
    addMover(tree, 30 * 8.4);
  }
}
for (let i = 0; i < 14; i++) {
  for (const side of [-1, 1]) {
    const lamp = new THREE.Group();
    lamp.add(box(0.16, 4.4, 0.16, 0x3c4652, 0, 2.2, 0));
    lamp.add(box(1.1, 0.14, 0.14, 0x3c4652, -side * 0.5, 4.4, 0));
    const bulb = new THREE.Mesh(new THREE.SphereGeometry(0.24, 12, 10),
      new THREE.MeshStandardMaterial({ color: 0xfff3b0, emissive: 0xffd23f, emissiveIntensity: 0.9 }));
    bulb.position.set(-side * 1.0, 4.25, 0);
    lamp.add(bulb);
    lamp.position.set(side * 5.3, 0, 8 - i * 18);
    addMover(lamp, 14 * 18);
  }
}
for (let i = 0; i < 12; i++) {
  const cloud = new THREE.Group();
  const cm = new THREE.MeshBasicMaterial({ color: 0xffffff, transparent: true, opacity: 0.92 });
  for (let p = 0; p < 4; p++) {
    const puff = new THREE.Mesh(new THREE.SphereGeometry(1.6 + Math.random() * 1.6, 14, 12), cm);
    puff.position.set(p * 2.0 - 3, Math.random() * 0.7, Math.random() * 1.4);
    puff.scale.y = 0.55;
    cloud.add(puff);
  }
  cloud.position.set((Math.random() - 0.5) * 70, 20 + Math.random() * 10, -20 - i * 16);
  addMover(cloud, 12 * 16);
}

// ---------- player (original character built from primitives) ----------
const player = new THREE.Group();
const rig = new THREE.Group();
player.add(rig);
scene.add(player);
const skin = 0xf2b98a, shirt = 0xe07b1f, pants = 0x2456a6, shoes = 0xd63c2e;
const torso = new THREE.Mesh(new THREE.CapsuleGeometry(0.34, 0.5, 6, 14), mat(shirt));
torso.position.y = 1.12; torso.castShadow = true;
rig.add(torso);
const head = new THREE.Mesh(new THREE.SphereGeometry(0.30, 20, 16), mat(skin));
head.position.y = 1.78; head.castShadow = true;
rig.add(head);
const cap = new THREE.Mesh(new THREE.SphereGeometry(0.32, 20, 12, 0, Math.PI * 2, 0, Math.PI * 0.45), mat(0x1d9e4b));
cap.position.y = 1.84; cap.castShadow = true;
rig.add(cap);
rig.add(box(0.42, 0.07, 0.34, 0x1d9e4b, 0, 1.88, -0.34)); // cap brim (facing -z, away from camera)
const backpack = box(0.5, 0.66, 0.26, 0x2456a6, 0, 1.18, 0.38);
rig.add(backpack);
function limb(x, y, color, len, r) {
  const pivot = new THREE.Group();
  pivot.position.set(x, y, 0);
  const m = new THREE.Mesh(new THREE.CapsuleGeometry(r, len, 5, 10), mat(color));
  m.position.y = -len / 2 - r;
  m.castShadow = true;
  pivot.add(m);
  rig.add(pivot);
  return pivot;
}
const armL = limb(-0.46, 1.42, shirt, 0.42, 0.11);
const armR = limb(0.46, 1.42, shirt, 0.42, 0.11);
const legL = limb(-0.19, 0.82, pants, 0.48, 0.14);
const legR = limb(0.19, 0.82, pants, 0.48, 0.14);
for (const [leg, x] of [[legL, -0.19], [legR, 0.19]]) {
  const shoe = box(0.24, 0.14, 0.42, shoes, 0, -0.78, -0.06);
  leg.add(shoe);
  void x;
}

// ---------- obstacles & coins ----------
const obstacles = []; // {group,type,halfDepth}
const coinItems = [];
const coinGeo = new THREE.CylinderGeometry(0.42, 0.42, 0.09, 24);
const coinMat = new THREE.MeshStandardMaterial({ color: 0xffd23f, roughness: 0.25, metalness: 0.75, emissive: 0x8a5c00, emissiveIntensity: 0.35 });

function makeBarrier() {
  const g = new THREE.Group();
  for (let i = 0; i < 4; i++) g.add(box(0.5, 0.62, 0.14, i % 2 ? 0xffffff : 0xe03c2e, -0.75 + i * 0.5, 0.55, 0));
  g.add(box(0.12, 0.55, 0.12, 0x3c4652, -0.85, 0.27, 0));
  g.add(box(0.12, 0.55, 0.12, 0x3c4652, 0.85, 0.27, 0));
  return g;
}
function makeOverhead() {
  const g = new THREE.Group();
  g.add(box(0.14, 2.3, 0.14, 0x3c4652, -0.95, 1.15, 0));
  g.add(box(0.14, 2.3, 0.14, 0x3c4652, 0.95, 1.15, 0));
  g.add(box(2.05, 0.95, 0.14, 0xf28c13, 0, 1.72, 0));
  for (let i = 0; i < 4; i++) g.add(box(0.34, 0.7, 0.05, 0xffffff, -0.72 + i * 0.48, 1.72, 0.09));
  return g;
}
function makeCrate() {
  const g = new THREE.Group();
  g.add(box(1.55, 1.55, 1.55, 0xb07a3f, 0, 0.78, 0));
  g.add(box(1.62, 0.18, 1.62, 0x8a5c2a, 0, 1.5, 0));
  g.add(box(1.62, 0.18, 1.62, 0x8a5c2a, 0, 0.1, 0));
  return g;
}
function makeTrain(length) {
  const g = new THREE.Group();
  const bodyColor = [0x2e6fb0, 0xc23b2e, 0x2e9e6b, 0x7a4fb0][Math.floor(Math.random() * 4)];
  g.add(box(2.0, 2.3, length, bodyColor, 0, 1.55, 0));
  g.add(box(2.06, 0.5, length, 0xe8edf2, 0, 0.45, 0));
  g.add(box(1.9, 0.35, length * 0.98, 0x3c4652, 0, 2.85, 0));
  // front face (toward player, +z end)
  g.add(box(1.7, 0.8, 0.08, 0x22384f, 0, 2.05, length / 2 + 0.03));
  for (const sx of [-0.62, 0.62]) {
    const light = new THREE.Mesh(new THREE.SphereGeometry(0.17, 12, 10),
      new THREE.MeshStandardMaterial({ color: 0xfff3b0, emissive: 0xffd23f, emissiveIntensity: 1.4 }));
    light.position.set(sx, 0.95, length / 2 + 0.06);
    g.add(light);
  }
  const winCount = Math.floor(length / 2.2);
  for (let i = 0; i < winCount; i++) {
    const z = -length / 2 + 1.4 + i * 2.2;
    for (const sx of [-1.02, 1.02]) g.add(box(0.05, 0.7, 1.3, 0xbfe3f5, sx, 2.0, z));
  }
  return g;
}
const makers = { barrier: makeBarrier, overhead: makeOverhead, crate: makeCrate };
const halfDepths = { barrier: 0.25, overhead: 0.25, crate: 0.8 };

function addObstacle(type, laneIdx, z, trainLength = 0) {
  const group = type === 'train' ? makeTrain(trainLength) : makers[type]();
  group.position.set(LANES[laneIdx], 0, z);
  scene.add(group);
  obstacles.push({ group, type, halfDepth: type === 'train' ? trainLength / 2 : halfDepths[type] });
}
function addCoin(laneIdx, y, z) {
  const c = new THREE.Mesh(coinGeo, coinMat);
  c.rotation.x = Math.PI / 2;
  c.position.set(LANES[laneIdx], y, z);
  scene.add(c);
  coinItems.push(c);
}
function addCoinLine(laneIdx, z, count = 6, y = 1.0) {
  for (let i = 0; i < count; i++) addCoin(laneIdx, y, z - i * 1.5);
}
function addCoinArc(laneIdx, z) {
  for (let i = 0; i < 5; i++) {
    const t = i / 4;
    addCoin(laneIdx, 0.9 + Math.sin(t * Math.PI) * 1.15, z + 3 - i * 1.5);
  }
}

function spawnRow(z) {
  const roll = Math.random();
  if (roll < 0.16) {
    // A train fills one lane for a long stretch; coins reward another lane.
    const trainLane = Math.floor(Math.random() * 3);
    const length = 15 + Math.random() * 9;
    addObstacle('train', trainLane, z - length / 2, length);
    const coinLane = (trainLane + 1 + Math.floor(Math.random() * 2)) % 3;
    addCoinLine(coinLane, z - 2, 8);
    return length + 14;
  }
  const freeLane = Math.floor(Math.random() * 3);
  const types = ['barrier', 'overhead', 'crate'];
  let placedBarrierLane = -1;
  for (let l = 0; l < 3; l++) {
    if (l === freeLane) continue;
    if (Math.random() < 0.22) continue; // sometimes leave a second lane open
    const type = types[Math.floor(Math.random() * types.length)];
    addObstacle(type, l, z);
    if (type === 'barrier') placedBarrierLane = l;
  }
  if (placedBarrierLane >= 0 && Math.random() < 0.55) addCoinArc(placedBarrierLane, z);
  else if (Math.random() < 0.8) addCoinLine(freeLane, z + 2, 6);
  return 15 + Math.random() * 5;
}

// ---------- game flow ----------
function clearWorld() {
  for (const o of obstacles) scene.remove(o.group);
  for (const c of coinItems) scene.remove(c);
  obstacles.length = 0;
  coinItems.length = 0;
}
function show(id, visible) { $(id).classList.toggle('hidden', !visible); }
function refreshBestLabels() {
  $('menuBest').textContent = best > 0 ? `باشترین خاڵ: ${best}` : '';
}
function reset() {
  clearWorld();
  lane = 1; playerX = 0; playerY = 0; vy = 0; grounded = true;
  slideTimer = 0; speed = 13; distance = 0; score = 0; coins = 0;
  spawnIn = 12; crashTimer = 0;
  rig.rotation.set(0, 0, 0); rig.position.y = 0;
  $('coinVal').textContent = '0';
  $('scoreVal').textContent = '0';
}
function startGame() {
  reset();
  state = 'playing';
  show('menu', false); show('gameover', false); show('paused', false); show('hud', true);
}
function toMenu() {
  reset();
  speed = 6;
  state = 'menu';
  show('menu', true); show('gameover', false); show('paused', false); show('hud', false);
  refreshBestLabels();
}
function pauseGame() {
  if (state !== 'playing') return;
  state = 'paused';
  show('paused', true);
}
function resumeGame() {
  if (state !== 'paused') return;
  state = 'playing';
  show('paused', false);
}
function crash() {
  state = 'crashing';
  crashTimer = 0;
  const finalScore = Math.floor(score);
  if (finalScore > best) {
    best = finalScore;
    try { localStorage.setItem(BEST_KEY, String(best)); } catch { /* private mode */ }
  }
  $('finalScore').textContent = String(finalScore);
  $('finalCoins').textContent = String(coins);
  $('finalBest').textContent = String(best);
}

// ---------- input ----------
function move(dir) {
  if (state !== 'playing') return;
  lane = THREE.MathUtils.clamp(lane + dir, 0, 2);
}
function jump() {
  if (state !== 'playing') return;
  if (grounded) { vy = 9.6; grounded = false; slideTimer = 0; }
}
function slide() {
  if (state !== 'playing') return;
  if (!grounded) vy = Math.min(vy, -17);
  slideTimer = 0.75;
}
window.addEventListener('keydown', (e) => {
  const k = e.key;
  if (['ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown', ' '].includes(k)) e.preventDefault();
  if (k === 'ArrowLeft' || k === 'a' || k === 'A') move(-1);
  else if (k === 'ArrowRight' || k === 'd' || k === 'D') move(1);
  else if (k === 'ArrowUp' || k === 'w' || k === 'W' || k === ' ') {
    if (state === 'menu' || state === 'gameover') startGame(); else jump();
  } else if (k === 'ArrowDown' || k === 's' || k === 'S') slide();
  else if (k === 'p' || k === 'P' || k === 'Escape') {
    if (state === 'playing') pauseGame(); else if (state === 'paused') resumeGame();
  } else if (k === 'Enter' && (state === 'menu' || state === 'gameover')) startGame();
});
let touchStart = null;
window.addEventListener('touchstart', (e) => {
  if (e.target.closest('button')) return;
  const t = e.changedTouches[0];
  touchStart = { x: t.clientX, y: t.clientY };
}, { passive: true });
window.addEventListener('touchmove', (e) => e.preventDefault(), { passive: false });
window.addEventListener('touchend', (e) => {
  if (!touchStart || e.target.closest('button')) return;
  const t = e.changedTouches[0];
  const dx = t.clientX - touchStart.x;
  const dy = t.clientY - touchStart.y;
  touchStart = null;
  if (Math.max(Math.abs(dx), Math.abs(dy)) < 24) return;
  if (Math.abs(dx) > Math.abs(dy)) move(dx > 0 ? 1 : -1);
  else if (dy < 0) jump();
  else slide();
}, { passive: true });

$('startBtn').addEventListener('click', startGame);
$('restartBtn').addEventListener('click', startGame);
$('restartBtn2').addEventListener('click', startGame);
$('resumeBtn').addEventListener('click', resumeGame);
$('menuBtn').addEventListener('click', toMenu);
$('pauseBtn').addEventListener('click', () => (state === 'playing' ? pauseGame() : resumeGame()));
document.addEventListener('visibilitychange', () => { if (document.hidden) pauseGame(); });
window.addEventListener('resize', () => {
  camera.aspect = window.innerWidth / window.innerHeight;
  camera.updateProjectionMatrix();
  renderer.setSize(window.innerWidth, window.innerHeight);
});

// ---------- collision ----------
function checkCollisions() {
  const sliding = slideTimer > 0 && grounded;
  for (const o of obstacles) {
    const z = o.group.position.z;
    if (Math.abs(z) > o.halfDepth + 0.35) continue;
    if (Math.abs(o.group.position.x - playerX) > 0.95) continue;
    let hit = false;
    if (o.type === 'barrier') hit = playerY < 0.72;
    else if (o.type === 'overhead') hit = !sliding;
    else if (o.type === 'crate') hit = playerY < 1.5;
    else if (o.type === 'train') hit = true;
    if (hit) { crash(); return; }
  }
  for (let i = coinItems.length - 1; i >= 0; i--) {
    const c = coinItems[i];
    if (Math.abs(c.position.z) < 0.75 &&
        Math.abs(c.position.x - playerX) < 0.85 &&
        Math.abs(c.position.y - (playerY + 1.0)) < 1.15) {
      scene.remove(c);
      coinItems.splice(i, 1);
      coins++;
      score += 10;
      $('coinVal').textContent = String(coins);
    }
  }
}

// ---------- main loop ----------
const clock = new THREE.Clock();
let hudTimer = 0;
let firstFrame = true;
function animate() {
  requestAnimationFrame(animate);
  const dt = Math.min(clock.getDelta(), 0.05);

  if (state !== 'paused') {
    const worldSpeed = state === 'playing' ? speed : state === 'menu' ? 6 : 0;
    if (state === 'playing') {
      speed = Math.min(speed + dt * 0.28, 34);
      distance += speed * dt;
      score += speed * dt * 2;
      spawnIn -= speed * dt;
      if (spawnIn <= 0) spawnIn = spawnRow(-102);
      hudTimer -= dt;
      if (hudTimer <= 0) { hudTimer = 0.12; $('scoreVal').textContent = String(Math.floor(score)); }
    }
    if (state === 'crashing') {
      crashTimer += dt;
      rig.rotation.x = Math.max(rig.rotation.x - dt * 5, -Math.PI / 2.2);
      if (crashTimer > 0.75) { state = 'gameover'; show('gameover', true); show('hud', false); }
    }

    // player motion
    runTime += dt * (state === 'playing' ? speed * 0.62 : 7);
    playerX += (LANES[lane] - playerX) * Math.min(1, dt * 11);
    if (!grounded) {
      vy -= 25 * dt;
      playerY += vy * dt;
      if (playerY <= 0) { playerY = 0; vy = 0; grounded = true; }
    }
    if (slideTimer > 0) slideTimer -= dt;
    const sliding = slideTimer > 0 && grounded;
    player.position.set(playerX, playerY, 0);
    rig.rotation.z = THREE.MathUtils.clamp((LANES[lane] - playerX) * -0.16, -0.4, 0.4);
    if (state !== 'crashing' && state !== 'gameover') {
      rig.rotation.x += ((sliding ? -1.05 : grounded ? 0.08 : -0.18) - rig.rotation.x) * Math.min(1, dt * 14);
      rig.position.y += ((sliding ? -0.55 : 0) - rig.position.y) * Math.min(1, dt * 14);
    }
    const swing = sliding || !grounded ? 0.25 : Math.sin(runTime) * 0.95;
    legL.rotation.x = swing; legR.rotation.x = -swing;
    armL.rotation.x = -swing * 0.85; armR.rotation.x = swing * 0.85;
    if (!grounded) { legL.rotation.x = -0.7; legR.rotation.x = 0.45; armL.rotation.x = -2.4; armR.rotation.x = -2.4; }

    // world motion
    const dz = worldSpeed * dt;
    for (const m of movers) {
      m.obj.position.z += dz;
      if (m.obj.position.z > 16) m.obj.position.z -= m.wrapLength;
    }
    for (let i = obstacles.length - 1; i >= 0; i--) {
      const o = obstacles[i];
      o.group.position.z += dz;
      if (o.group.position.z - o.halfDepth > 14) { scene.remove(o.group); obstacles.splice(i, 1); }
    }
    for (let i = coinItems.length - 1; i >= 0; i--) {
      const c = coinItems[i];
      c.position.z += dz;
      c.rotation.y += dt * 4.5;
      if (c.position.z > 12) { scene.remove(c); coinItems.splice(i, 1); }
    }
    if (state === 'playing') checkCollisions();

    // camera follow
    const camX = playerX * 0.55;
    camera.position.x += (camX - camera.position.x) * Math.min(1, dt * 5);
    camera.position.y += ((5.4 + playerY * 0.35) - camera.position.y) * Math.min(1, dt * 5);
    camera.lookAt(playerX * 0.8, 1.6 + playerY * 0.4, -9);
    const targetFov = 62 + (state === 'playing' ? (speed - 13) * 0.35 : 0);
    if (Math.abs(camera.fov - targetFov) > 0.1) { camera.fov += (targetFov - camera.fov) * dt * 2; camera.updateProjectionMatrix(); }
  }

  renderer.render(scene, camera);
  if (firstFrame) {
    firstFrame = false;
    show('loading', false);
    toMenu();
  }
}
refreshBestLabels();
animate();

// Small handle for automated smoke tests.
window.__hamam = { get state() { return state; }, get score() { return Math.floor(score); }, startGame };

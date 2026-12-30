/* ============================================================
   بازدانی شەمەندەفەر — وەشانی وێب (کۆردی سۆرانی)
   بە بەکارهێنانی فۆنت، دەنگ و سەرچاوەکانی ناو پڕۆژەکەی Hamam
   ============================================================ */
(() => {
  'use strict';

  const STR = {
    play: 'یاری بکە',
    missions: 'ئەرکەکان',
    settings: 'ڕێکخستنەکان',
    soundOn: 'دەنگ: کراوە',
    soundOff: 'دەنگ: کوژراو',
    musicOn: 'موزیک: کراوە',
    musicOff: 'موزیک: کوژراو',
    score: 'خاڵ',
    coins: 'دراو',
    meters: 'مەتر',
    best: 'باشترین خاڵ',
    pause: 'وەستان',
    resume: 'بەردەوام بە',
    gameOver: 'کۆتایی یاری',
    retry: 'دووبارە یاری بکە',
    backMenu: 'گەڕانەوە بۆ مێنیو',
    tip: 'ئامۆژگارییەکت بۆ هەیە!',
    missionDone: 'ئەرک تەواو بوو',
    magnet: 'موگناتیسی دراو',
    multiplier: 'زۆرکەری 2 هێندە',
    hoverboard: 'هۆڤەربۆرد',
    newRecord: 'ڕیکۆردێکی نوێ! ئافەرین!'
  };

  const canvas = document.getElementById('game');
  const ctx = canvas.getContext('2d');
  let W = 0, H = 0, DPR = 1;

  const $ = id => document.getElementById(id);
  const screens = ['menu', 'missions', 'settings', 'pause', 'gameover'];
  const show = id => screens.forEach(s => $(s).classList.toggle('hidden', s !== id));
  const hideAll = () => screens.forEach(s => $(s).classList.add('hidden'));

  /* ---------- Storage ---------- */
  const SAVE_KEY = 'hamam-kurdish-runner-v1';
  const save = Object.assign({ best: 0, coins: 0, sound: true, music: true, missionProgress: [0, 0, 0] },
    (() => { try { return JSON.parse(localStorage.getItem(SAVE_KEY)) || {}; } catch { return {}; } })());
  const persist = () => { try { localStorage.setItem(SAVE_KEY, JSON.stringify(save)); } catch {} };

  /* ---------- Audio (project clips + WebAudio SFX) ---------- */
  const audio = {
    music: new Audio('Assets/AudioClip/Hr_music_newFunky.mp3'),
    cash: new Audio('Assets/AudioClip/Hr_gui_cash.mp3'),
    tap: new Audio('Assets/AudioClip/Hr_gui_tap.wav'),
    box: new Audio('Assets/AudioClip/Hr_mysteryBoxOpen.mp3'),
    ac: null,
    init() {
      this.music.loop = true;
      this.music.volume = 0.28;
      this.cash.volume = 0.45;
      this.tap.volume = 0.35;
      this.box.volume = 0.45;
      try { this.ac = new (window.AudioContext || window.webkitAudioContext)(); } catch {}
    },
    play(el) {
      if (!save.sound) return;
      try { el.currentTime = 0; el.play().catch(() => {}); } catch {}
    },
    sfx(type) {
      if (!save.sound || !this.ac) return;
      if (this.ac.state === 'suspended') this.ac.resume().catch(() => {});
      const c = this.ac, t = c.currentTime;
      const osc = c.createOscillator(), g = c.createGain();
      osc.connect(g); g.connect(c.destination);
      const cfg = {
        jump:   ['sine', 280, 620, 0.16, 0.16],
        roll:   ['triangle', 380, 150, 0.16, 0.14],
        lane:   ['sine', 420, 520, 0.07, 0.08],
        coin:   ['sine', 880, 1320, 0.11, 0.14],
        power:  ['triangle', 420, 980, 0.30, 0.18],
        crash:  ['sawtooth', 190, 55, 0.45, 0.28],
        shield: ['square', 520, 180, 0.25, 0.14]
      }[type];
      if (!cfg) return;
      osc.type = cfg[0];
      osc.frequency.setValueAtTime(cfg[1], t);
      osc.frequency.exponentialRampToValueAtTime(cfg[2], t + cfg[3]);
      g.gain.setValueAtTime(cfg[4], t);
      g.gain.exponentialRampToValueAtTime(0.001, t + cfg[3]);
      osc.start(t); osc.stop(t + cfg[3] + 0.02);
    },
    syncMusic() {
      if (save.music && state === 'playing') this.music.play().catch(() => {});
      else this.music.pause();
    }
  };

  /* ---------- Game state ---------- */
  const ZFAR = 108;
  let state = 'menu';
  let lastTime = 0, time = 0;
  let speed = 18, distance = 0, score = 0, coins = 0, multiplier = 1;
  let player = { lane: 0, visualLane: 0, jumpY: 0, vy: 0, roll: 0, hover: 0, invuln: 0 };
  let objects = [], particles = [], spawnDist = 0, nextRow = 0;
  let magnetTimer = 0, doubleTimer = 0;
  let shake = 0, toastTimer = 0;
  const scenery = Array.from({ length: 18 }, (_, i) => ({
    z: 8 + i * 7.5,
    h: 3.6 + ((i * 37) % 7) * 0.62,
    color: ['#f97316', '#fb923c', '#38bdf8', '#a855f7', '#22c55e', '#f43f5e', '#eab308'][i % 7],
    side: i % 2 ? 1 : -1,
    windows: 2 + (i % 3)
  }));

  /* ---------- Missions ---------- */
  const MISSIONS = [
    { text: n => `${n} دراو کۆبکەرەوە`, goal: 30, key: 'coins' },
    { text: n => `بەسەر ${n} بەربەستەوە بازبدە`, goal: 5, key: 'jumps' },
    { text: n => `لە یەک ڕاکردندا ${n} مەتر ببڕە`, goal: 600, key: 'dist' }
  ];

  function renderMissions() {
    $('missionList').innerHTML = MISSIONS.map((m, i) => {
      const v = Math.min(save.missionProgress[i], m.goal);
      const done = v >= m.goal;
      return `<div class="mission-item ${done ? 'done' : ''}">
        <span class="m-text">${m.text(m.goal)}</span>
        <span class="m-count">${done ? '✔ تەواو بوو' : `${v} / ${m.goal}`}</span>
      </div>`;
    }).join('');
  }

  function toast(msg, sec = 1.6) {
    $('toast').textContent = msg;
    $('toast').classList.remove('hidden');
    toastTimer = sec;
  }

  function updateMissionProgress(key, amount) {
    MISSIONS.forEach((m, i) => {
      if (m.key !== key || save.missionProgress[i] >= m.goal) return;
      save.missionProgress[i] += amount;
      if (save.missionProgress[i] >= m.goal) {
        save.missionProgress[i] = m.goal;
        audio.play(audio.box);
        toast(STR.missionDone, 2.1);
      }
      persist();
    });
  }

  /* ---------- Projection ---------- */
  function proj(z) {
    const zz = Math.max(0, z);
    const p = 1 / (1 + zz * 0.058);
    return { p, y: H * 0.30 + (H * 0.96 - H * 0.30) * p };
  }
  const PPU = () => H * 0.108;
  const laneW = () => W * 0.215;
  const laneX = (lane, p) => W * 0.5 + lane * laneW() * p;
  const groundY = z => proj(z).y;
  const unitY = (z, h) => groundY(z) - h * PPU() * proj(z).p;

  /* ---------- Resize ---------- */
  function resize() {
    DPR = Math.min(window.devicePixelRatio || 1, 2);
    W = canvas.clientWidth || window.innerWidth;
    H = canvas.clientHeight || window.innerHeight;
    canvas.width = Math.round(W * DPR);
    canvas.height = Math.round(H * DPR);
    ctx.setTransform(DPR, 0, 0, DPR, 0, 0);
  }
  window.addEventListener('resize', resize);

  /* ---------- Spawning ---------- */
  function addCoin(lane, z) { objects.push({ type: 'coin', lane, z, taken: false }); }
  function addObstacle(type, lane, z) {
    objects.push({ type, lane, z, taken: false, color: ['#ef4444', '#f97316', '#eab308', '#3b82f6'][Math.floor(Math.random() * 4)] });
  }
  function addPower(type, lane, z) { objects.push({ type, lane, z, taken: false }); }

  function spawnRow(z) {
    const lanes = [-1, 0, 1].sort(() => Math.random() - 0.5);
    const safe = lanes[0];
    const blocked = lanes.slice(1);
    const r = Math.random();

    if (r < 0.20) {
      // single train + coins in another lane
      addObstacle('train', blocked[0], z);
      for (let i = 0; i < 5; i++) addCoin(safe, z + i * 2.6);
    } else if (r < 0.44) {
      // barrier to jump + sign to roll
      addObstacle('barrier', blocked[0], z);
      if (Math.random() < 0.55) addObstacle('sign', blocked[1], z + 2);
      for (let i = 0; i < 5; i++) addCoin(safe, z + i * 2.6);
    } else if (r < 0.64) {
      // two trains, one safe lane
      addObstacle('train', blocked[0], z);
      addObstacle('train', blocked[1], z + 1.4);
      for (let i = 0; i < 6; i++) addCoin(safe, z - 2 + i * 2.5);
    } else if (r < 0.82) {
      // coin arc in safe lane + barrier
      addObstacle('barrier', blocked[0], z);
      for (let i = 0; i < 6; i++) addCoin(safe, z + i * 2.4);
    } else {
      // powerup reward
      addObstacle('train', blocked[0], z);
      const pType = ['magnet', 'double', 'hover'][Math.floor(Math.random() * 3)];
      addPower(pType, safe, z + 2);
      for (let i = 0; i < 3; i++) addCoin(lanes[1], z + 5 + i * 2.4);
    }
  }

  function reset() {
    speed = 18; distance = 0; score = 0; coins = 0; multiplier = 1;
    player = { lane: 0, visualLane: 0, jumpY: 0, vy: 0, roll: 0, hover: 0, invuln: 0 };
    objects = []; particles = []; spawnDist = 0; nextRow = 18;
    magnetTimer = 0; doubleTimer = 0; shake = 0; time = 0;
    for (let z = 26; z < ZFAR; z += 17) spawnRow(z);
    updateHUD();
  }

  /* ---------- Actions ---------- */
  function act(name) {
    if (state !== 'playing') return;
    if (name === 'left' && player.lane > -1) { player.lane--; audio.sfx('lane'); }
    else if (name === 'right' && player.lane < 1) { player.lane++; audio.sfx('lane'); }
    else if (name === 'jump' && player.jumpY <= 0.02 && player.roll <= 0) {
      player.vy = 11.2; player.jumpY = 0.03; audio.sfx('jump');
    } else if (name === 'roll' && player.jumpY <= 0.02) {
      player.roll = 0.62; audio.sfx('roll');
    } else if (name === 'hover' && player.hover <= 0) {
      player.hover = 9; player.invuln = 0.6; audio.sfx('power'); toast(STR.hoverboard, 1.2);
    }
  }

  function startGame() {
    audio.init();
    audio.play(audio.tap);
    reset();
    state = 'playing';
    hideAll();
    $('hud').classList.remove('hidden');
    audio.syncMusic();
  }

  function endGame() {
    state = 'over';
    audio.sfx('crash');
    audio.music.pause();
    shake = 14;
    const finalScore = Math.floor(score);
    const isRecord = finalScore > save.best;
    if (isRecord) save.best = finalScore;
    save.coins += coins;
    persist();
    $('overScore').textContent = finalScore.toLocaleString('en-US');
    $('overCoins').textContent = coins.toLocaleString('en-US');
    $('overDist').textContent = Math.floor(distance).toLocaleString('en-US');
    $('overBest').textContent = save.best.toLocaleString('en-US');
    $('newRecord').classList.toggle('hidden', !isRecord);
    setTimeout(() => { if (state === 'over') show('gameover'); }, 550);
  }

  function updateHUD() {
    $('hudScore').textContent = Math.floor(score).toLocaleString('en-US');
    $('hudCoins').textContent = coins.toLocaleString('en-US');
    $('hudDist').textContent = Math.floor(distance).toLocaleString('en-US');
    $('menuBest').textContent = save.best.toLocaleString('en-US');
    $('menuCoins').innerHTML = `${save.coins.toLocaleString('en-US')} <i class="coin-dot"></i>`;
    const chips = [];
    if (magnetTimer > 0) chips.push(`<div class="power-chip">🧲 ${STR.magnet} ${Math.ceil(magnetTimer)}</div>`);
    if (doubleTimer > 0) chips.push(`<div class="power-chip">×2 ${STR.multiplier} ${Math.ceil(doubleTimer)}</div>`);
    if (player.hover > 0) chips.push(`<div class="power-chip">🛹 ${STR.hoverboard} ${Math.ceil(player.hover)}</div>`);
    $('powerBar').innerHTML = chips.join('');
  }

  /* ---------- Update ---------- */
  function update(dt) {
    time += dt;
    if (toastTimer > 0) {
      toastTimer -= dt;
      if (toastTimer <= 0) $('toast').classList.add('hidden');
    }
    if (shake > 0) shake = Math.max(0, shake - dt * 28);
    if (state !== 'playing') return;

    speed = Math.min(40, 18 + distance * 0.0055);
    const step = speed * dt;
    distance += step;
    multiplier = doubleTimer > 0 ? 2 : 1;
    score += step * 1.25 * multiplier;

    // timers
    player.visualLane += (player.lane - player.visualLane) * Math.min(1, dt * 15);
    if (player.jumpY > 0 || player.vy > 0) {
      player.jumpY += player.vy * dt;
      player.vy -= 30 * dt;
      if (player.jumpY <= 0) { player.jumpY = 0; player.vy = 0; audio.sfx('roll'); }
    }
    if (player.roll > 0) player.roll = Math.max(0, player.roll - dt);
    if (player.hover > 0) player.hover = Math.max(0, player.hover - dt);
    if (player.invuln > 0) player.invuln = Math.max(0, player.invuln - dt);
    if (magnetTimer > 0) magnetTimer = Math.max(0, magnetTimer - dt);
    if (doubleTimer > 0) doubleTimer = Math.max(0, doubleTimer - dt);

    // scenery scroll
    scenery.forEach(s => { s.z -= step; if (s.z < -4) s.z += 18 * 7.5; });

    // spawn
    spawnDist += step;
    if (spawnDist >= nextRow) {
      spawnDist -= nextRow;
      nextRow = Math.max(11, 17 - distance * 0.004) + Math.random() * 4;
      spawnRow(ZFAR);
    }

    // objects
    for (const o of objects) {
      if (o.taken) continue;
      o.z -= step;
      const near = o.z < 1.3 && o.z > -0.9;
      const sameLane = Math.abs(o.lane - player.visualLane) < 0.48;

      if (o.type === 'coin') {
        if (magnetTimer > 0 && o.z < 16 && o.z > -1 && Math.abs(o.lane - player.visualLane) < 1.6) {
          o.lane += (player.visualLane - o.lane) * Math.min(1, dt * 7);
          o.z -= step * 0.35;
        }
        if (near && Math.abs(o.lane - player.visualLane) < 0.55 && player.jumpY < 2.5) {
          o.taken = true; coins++; score += 10 * multiplier;
          updateMissionProgress('coins', 1);
          audio.sfx('coin');
          burst(laneX(o.lane, 0.9), unitY(0, 0.9 + player.jumpY), '#ffd21e', 8);
        }
      } else if (o.type === 'magnet' || o.type === 'double' || o.type === 'hover') {
        if (near && sameLane) {
          o.taken = true;
          audio.sfx('power'); audio.play(audio.box);
          if (o.type === 'magnet') { magnetTimer = 10; toast(STR.magnet); }
          else if (o.type === 'double') { doubleTimer = 10; toast(STR.multiplier); }
          else { player.hover = 10; toast(STR.hoverboard); }
          burst(laneX(o.lane, 0.9), unitY(0, 1.0 + player.jumpY), '#38bdf8', 14);
        }
      } else if (near && sameLane) {
        const dodged =
          (o.type === 'barrier' && player.jumpY > 0.78) ||
          (o.type === 'sign' && player.roll > 0) ||
          (o.type === 'train' && player.jumpY > 2.7);
        if (dodged) {
          if (!o.scored && o.type === 'barrier') { o.scored = true; updateMissionProgress('jumps', 1); }
        } else if (player.hover > 0 || player.invuln > 0) {
          o.taken = true;
          if (player.hover > 0) { player.hover = 0; player.invuln = 1.4; audio.sfx('shield'); toast(STR.hoverboard, 1.1); }
          burst(W * 0.5, H * 0.78, '#38bdf8', 18);
        } else {
          endGame();
          break;
        }
      }
    }
    objects = objects.filter(o => !o.taken && o.z > -6 && o.z < ZFAR + 12);

    // distance mission (single run)
    const target = MISSIONS[2].goal;
    if (save.missionProgress[2] < target) {
      const was = save.missionProgress[2];
      save.missionProgress[2] = Math.min(target, Math.floor(distance));
      if (save.missionProgress[2] > was) persist();
      if (save.missionProgress[2] >= target) { audio.play(audio.box); toast(STR.missionDone, 2.1); }
    }

    // particles
    for (const p of particles) {
      p.x += p.vx * dt; p.y += p.vy * dt; p.vy += 420 * dt; p.life -= dt;
    }
    particles = particles.filter(p => p.life > 0);
    updateHUD();
  }

  function burst(x, y, color, n) {
    for (let i = 0; i < n; i++) {
      const a = Math.random() * Math.PI * 2, s = 60 + Math.random() * 150;
      particles.push({ x, y, vx: Math.cos(a) * s, vy: Math.sin(a) * s - 60, life: 0.35 + Math.random() * 0.35, color, r: 2 + Math.random() * 3 });
    }
  }

  /* ---------- Drawing ---------- */
  function drawSky() {
    const g = ctx.createLinearGradient(0, 0, 0, H * 0.45);
    g.addColorStop(0, '#0ea5e9');
    g.addColorStop(0.55, '#7dd3fc');
    g.addColorStop(1, '#fef3c7');
    ctx.fillStyle = g;
    ctx.fillRect(0, 0, W, H * 0.55);

    // sun glow
    const sx = W * 0.28, sy = H * 0.16;
    const sg = ctx.createRadialGradient(sx, sy, 4, sx, sy, H * 0.18);
    sg.addColorStop(0, 'rgba(255,250,200,0.95)');
    sg.addColorStop(1, 'rgba(255,250,200,0)');
    ctx.fillStyle = sg;
    ctx.beginPath(); ctx.arc(sx, sy, H * 0.18, 0, Math.PI * 2); ctx.fill();

    // clouds
    ctx.fillStyle = 'rgba(255,255,255,0.72)';
    for (let i = 0; i < 5; i++) {
      const cx = ((i * 0.23 + time * 0.004) % 1.25 - 0.1) * W;
      const cy = H * (0.08 + (i % 3) * 0.055), r = H * (0.022 + (i % 2) * 0.01);
      ctx.beginPath();
      ctx.arc(cx, cy, r, 0, Math.PI * 2);
      ctx.arc(cx + r * 0.9, cy + r * 0.2, r * 0.75, 0, Math.PI * 2);
      ctx.arc(cx - r * 0.85, cy + r * 0.25, r * 0.65, 0, Math.PI * 2);
      ctx.fill();
    }

    // distant skyline
    ctx.fillStyle = '#2563a6';
    const base = H * 0.31;
    for (let i = 0; i < 14; i++) {
      const bw = W * 0.085, x = i * bw * 0.9 - W * 0.05;
      const bh = H * (0.04 + ((i * 7) % 5) * 0.017);
      ctx.fillRect(x, base - bh, bw, bh + 12);
    }
  }

  function drawTrack() {
    const hY = H * 0.30, bY = H * 0.96;
    // ground
    const gg = ctx.createLinearGradient(0, hY, 0, H);
    gg.addColorStop(0, '#9ca3af');
    gg.addColorStop(0.35, '#b45309');
    gg.addColorStop(1, '#7c2d12');
    ctx.fillStyle = gg;
    ctx.fillRect(0, hY, W, H - hY);

    // ballast trapezoid
    ctx.fillStyle = '#57534e';
    const farHalf = laneW() * 1.75 * proj(ZFAR).p;
    const nearHalf = laneW() * 1.75;
    ctx.beginPath();
    ctx.moveTo(W * 0.5 - farHalf, hY);
    ctx.lineTo(W * 0.5 + farHalf, hY);
    ctx.lineTo(W * 0.5 + nearHalf, bY);
    ctx.lineTo(W * 0.5 - nearHalf, bY);
    ctx.closePath(); ctx.fill();

    // sleepers
    const offset = distance % 2.2;
    for (let z = ZFAR; z >= 0; z -= 2.2) {
      const zz = z - offset;
      if (zz < -0.5) continue;
      const { p, y } = proj(zz);
      const hw = laneW() * 1.55 * p;
      ctx.fillStyle = zz % 4.4 < 2.2 ? '#78350f' : '#92400e';
      ctx.fillRect(W * 0.5 - hw, y - 3.2 * p, hw * 2, Math.max(1.5, 6.5 * p));
    }

    // rails
    for (const l of [-1.5, -0.5, 0.5, 1.5]) {
      ctx.beginPath();
      for (let z = ZFAR; z >= 0; z -= 4) {
        const { p, y } = proj(z);
        const x = laneX(l, p);
        if (z === ZFAR) ctx.moveTo(x, y); else ctx.lineTo(x, y);
      }
      const { p, y } = proj(0);
      ctx.lineTo(laneX(l, p), y);
      ctx.strokeStyle = '#cbd5e1';
      ctx.lineWidth = 3.5;
      ctx.stroke();
      ctx.strokeStyle = '#64748b';
      ctx.lineWidth = 1.2;
      ctx.stroke();
    }

    // catenary poles + wires
    ctx.strokeStyle = 'rgba(40,55,75,0.45)';
    ctx.lineWidth = 1.5;
    for (const l of [-1, 1]) {
      ctx.beginPath();
      ctx.moveTo(W * 0.5 + l * laneW() * 0.25, H * 0.30);
      ctx.lineTo(W * 0.5 + l * laneW() * 1.55, H * 0.96);
      ctx.stroke();
    }
  }

  function drawScenery() {
    const items = scenery.slice().sort((a, b) => b.z - a.z);
    for (const s of items) {
      if (s.z < -2) continue;
      const { p, y } = proj(s.z);
      const xEdge = W * 0.5 + s.side * laneW() * 1.75 * p;
      const bw = W * 0.14 * p, bh = s.h * PPU() * p;
      const x = s.side > 0 ? xEdge : xEdge - bw;
      ctx.fillStyle = s.color;
      ctx.fillRect(x, y - bh, bw, bh);
      ctx.fillStyle = 'rgba(255,255,255,0.22)';
      ctx.fillRect(x, y - bh, bw * 0.16, bh);
      // windows
      ctx.fillStyle = 'rgba(255,246,190,0.85)';
      const rows = Math.max(1, Math.floor(bh / (16 * p + 6)));
      for (let r = 0; r < rows; r++) {
        for (let c = 0; c < s.windows; c++) {
          const wx = x + bw * (0.16 + c * (0.72 / s.windows));
          const wy = y - bh + bh * (0.1 + r * 0.16);
          ctx.fillRect(wx, wy, Math.max(1, bw * 0.12), Math.max(1, bh * 0.08));
        }
      }
      // pole
      ctx.fillStyle = '#334155';
      ctx.fillRect(s.side > 0 ? xEdge - 3 * p : xEdge, y - bh * 1.45, Math.max(1, 5 * p), bh * 1.45);
      ctx.fillRect(s.side > 0 ? xEdge - 26 * p : xEdge, y - bh * 1.45, Math.max(2, 28 * p), Math.max(1, 4 * p));
    }
  }

  function box3D(lane, z, len, h, color, trim) {
    const f = proj(z), b = proj(z + len);
    const fw = laneW() * 0.86 * f.p, bw = laneW() * 0.86 * b.p;
    const fx = laneX(lane, f.p), bx = laneX(lane, b.p);
    const fy = f.y, by = b.y;
    const fh = h * PPU() * f.p, bh = h * PPU() * b.p;

    // side
    ctx.fillStyle = trim;
    ctx.beginPath();
    ctx.moveTo(fx + fw / 2, fy);
    ctx.lineTo(bx + bw / 2, by);
    ctx.lineTo(bx + bw / 2, by - bh);
    ctx.lineTo(fx + fw / 2, fy - fh);
    ctx.closePath(); ctx.fill();
    // roof
    ctx.fillStyle = 'rgba(255,255,255,0.35)';
    ctx.beginPath();
    ctx.moveTo(fx - fw / 2, fy - fh);
    ctx.lineTo(fx + fw / 2, fy - fh);
    ctx.lineTo(bx + bw / 2, by - bh);
    ctx.lineTo(bx - bw / 2, by - bh);
    ctx.closePath(); ctx.fill();
    // front
    ctx.fillStyle = color;
    ctx.fillRect(fx - fw / 2, fy - fh, fw, fh);
    ctx.strokeStyle = 'rgba(0,0,0,0.35)';
    ctx.lineWidth = Math.max(1, 2 * f.p);
    ctx.strokeRect(fx - fw / 2, fy - fh, fw, fh);
    return { x: fx, y: fy, w: fw, h: fh };
  }

  function drawTrain(o) {
    const front = box3D(o.lane, o.z, 7.5, 3.1, o.color, 'rgba(0,0,0,0.28)');
    const { x, y, w, h } = front;
    // window
    ctx.fillStyle = '#bae6fd';
    ctx.fillRect(x - w * 0.34, y - h * 0.82, w * 0.68, h * 0.30);
    ctx.fillStyle = 'rgba(255,255,255,0.5)';
    ctx.fillRect(x - w * 0.30, y - h * 0.79, w * 0.22, h * 0.24);
    // yellow stripe + lamps
    ctx.fillStyle = '#facc15';
    ctx.fillRect(x - w * 0.5, y - h * 0.36, w, h * 0.10);
    ctx.fillStyle = '#fffbeb';
    ctx.beginPath(); ctx.arc(x - w * 0.32, y - h * 0.14, Math.max(1, w * 0.07), 0, Math.PI * 2); ctx.fill();
    ctx.beginPath(); ctx.arc(x + w * 0.32, y - h * 0.14, Math.max(1, w * 0.07), 0, Math.PI * 2); ctx.fill();
    // shadow
    ctx.fillStyle = 'rgba(0,0,0,0.28)';
    ctx.fillRect(x - w * 0.52, y - 2 * proj(o.z).p, w * 1.04, 4 * proj(o.z).p);
  }

  function drawBarrier(o) {
    const { p, y } = proj(o.z);
    const x = laneX(o.lane, p), w = laneW() * 0.84 * p, h = 0.82 * PPU() * p;
    ctx.fillStyle = '#facc15';
    ctx.fillRect(x - w / 2, y - h, w, h);
    ctx.save();
    ctx.beginPath(); ctx.rect(x - w / 2, y - h, w, h); ctx.clip();
    ctx.strokeStyle = '#dc2626'; ctx.lineWidth = Math.max(2, w * 0.12);
    for (let i = -2; i < 8; i++) {
      ctx.beginPath();
      ctx.moveTo(x - w / 2 + i * w * 0.22, y);
      ctx.lineTo(x - w / 2 + i * w * 0.22 + h, y - h);
      ctx.stroke();
    }
    ctx.restore();
    ctx.strokeStyle = '#7c2d12'; ctx.lineWidth = Math.max(1, 2 * p);
    ctx.strokeRect(x - w / 2, y - h, w, h);
    // legs
    ctx.fillStyle = '#475569';
    ctx.fillRect(x - w * 0.42, y, Math.max(1, w * 0.09), h * 0.25);
    ctx.fillRect(x + w * 0.33, y, Math.max(1, w * 0.09), h * 0.25);
  }

  function drawSign(o) {
    const { p, y } = proj(o.z);
    const x = laneX(o.lane, p), w = laneW() * 0.9 * p;
    const top = 2.65 * PPU() * p, h = 1.15 * PPU() * p;
    // posts
    ctx.fillStyle = '#475569';
    ctx.fillRect(x - w * 0.44, y - top - h, Math.max(1, w * 0.08), top + h);
    ctx.fillRect(x + w * 0.36, y - top - h, Math.max(1, w * 0.08), top + h);
    // board
    ctx.fillStyle = '#1d4ed8';
    ctx.fillRect(x - w / 2, y - top - h, w, h);
    ctx.strokeStyle = '#fff'; ctx.lineWidth = Math.max(1, 2 * p);
    ctx.strokeRect(x - w / 2, y - top - h, w, h);
    // down arrow icon (no text)
    ctx.fillStyle = '#fde047';
    ctx.beginPath();
    ctx.moveTo(x - w * 0.18, y - top - h * 0.72);
    ctx.lineTo(x + w * 0.18, y - top - h * 0.72);
    ctx.lineTo(x + w * 0.18, y - top - h * 0.44);
    ctx.lineTo(x + w * 0.32, y - top - h * 0.44);
    ctx.lineTo(x, y - top - h * 0.14);
    ctx.lineTo(x - w * 0.32, y - top - h * 0.44);
    ctx.lineTo(x - w * 0.18, y - top - h * 0.44);
    ctx.closePath(); ctx.fill();
  }

  function drawCoin(o) {
    const { p, y } = proj(o.z);
    const x = laneX(o.lane, p);
    const r = Math.max(2, 0.42 * PPU() * p);
    const cy = y - (0.95 + Math.sin(time * 5 + o.z) * 0.12) * PPU() * p;
    const spin = Math.abs(Math.cos(time * 4.5 + o.z * 0.4));
    ctx.save();
    ctx.translate(x, cy);
    ctx.scale(Math.max(0.18, spin), 1);
    const g = ctx.createRadialGradient(-r * 0.3, -r * 0.3, r * 0.1, 0, 0, r);
    g.addColorStop(0, '#fff9b0'); g.addColorStop(0.55, '#ffcf1a'); g.addColorStop(1, '#d97706');
    ctx.fillStyle = g;
    ctx.beginPath(); ctx.arc(0, 0, r, 0, Math.PI * 2); ctx.fill();
    ctx.strokeStyle = '#a16207'; ctx.lineWidth = Math.max(1, r * 0.12); ctx.stroke();
    // star
    ctx.fillStyle = '#fffbeb';
    ctx.beginPath();
    for (let i = 0; i < 10; i++) {
      const rr = i % 2 ? r * 0.28 : r * 0.55;
      const a = -Math.PI / 2 + i * Math.PI / 5;
      if (i === 0) ctx.moveTo(Math.cos(a) * rr, Math.sin(a) * rr);
      else ctx.lineTo(Math.cos(a) * rr, Math.sin(a) * rr);
    }
    ctx.closePath(); ctx.fill();
    ctx.restore();
  }

  function drawPower(o) {
    const { p, y } = proj(o.z);
    const x = laneX(o.lane, p);
    const r = Math.max(3, 0.56 * PPU() * p);
    const cy = y - (1.05 + Math.sin(time * 4 + o.z) * 0.14) * PPU() * p;
    const colors = { magnet: '#ef4444', double: '#a855f7', hover: '#06b6d4' };
    const glow = ctx.createRadialGradient(x, cy, r * 0.2, x, cy, r * 1.8);
    glow.addColorStop(0, colors[o.type] + 'cc'); glow.addColorStop(1, colors[o.type] + '00');
    ctx.fillStyle = glow;
    ctx.beginPath(); ctx.arc(x, cy, r * 1.8, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = '#fff';
    ctx.strokeStyle = colors[o.type]; ctx.lineWidth = Math.max(1.5, r * 0.16);
    ctx.beginPath(); ctx.arc(x, cy, r, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    ctx.fillStyle = colors[o.type];
    ctx.font = `900 ${Math.max(8, r * 1.15)}px 'Noto Naskh Arabic', sans-serif`;
    ctx.textAlign = 'center'; ctx.textBaseline = 'middle';
    ctx.fillText(o.type === 'magnet' ? '🧲' : o.type === 'double' ? '×2' : '🛹', x, cy + r * 0.06);
  }

  function drawPlayer() {
    const p = 1;
    const x = laneX(player.visualLane, p);
    const jumpPx = player.jumpY * PPU() * p;
    const baseY = groundY(0) - jumpPx;
    const s = PPU() * p / 100; // scale relative to 100px base

    if (player.invuln > 0 && Math.floor(time * 14) % 2 === 0) return;

    // shadow
    const sh = Math.max(0.25, 1 - player.jumpY * 0.28);
    ctx.fillStyle = `rgba(0,0,0,${0.32 * sh})`;
    ctx.beginPath();
    ctx.ellipse(x, groundY(0), 30 * s * sh, 8 * s * sh, 0, 0, Math.PI * 2);
    ctx.fill();

    ctx.save();
    ctx.translate(x, baseY);
    ctx.scale(s, s);

    if (player.roll > 0) ctx.translate(0, 22);

    const stride = player.jumpY > 0 ? 0.4 : Math.sin(time * speed * 0.55);
    const bob = player.jumpY > 0 ? 0 : Math.abs(Math.cos(time * speed * 0.55)) * 3;

    // hoverboard
    if (player.hover > 0) {
      ctx.fillStyle = '#06b6d4';
      ctx.beginPath(); ctx.ellipse(0, 2, 40, 9, 0, 0, Math.PI * 2); ctx.fill();
      ctx.fillStyle = '#fde047';
      ctx.beginPath(); ctx.ellipse(0, -1, 30, 5, 0, 0, Math.PI * 2); ctx.fill();
    }

    ctx.translate(0, -bob);

    if (player.roll > 0) {
      // crouched / rolling
      ctx.fillStyle = '#2563eb';
      ctx.beginPath(); ctx.ellipse(0, -30, 30, 20, 0, 0, Math.PI * 2); ctx.fill();
      ctx.fillStyle = '#f59e0b';
      ctx.beginPath(); ctx.arc(0, -44, 17, 0, Math.PI * 2); ctx.fill();
      ctx.fillStyle = '#dc2626';
      ctx.beginPath(); ctx.ellipse(0, -56, 20, 9, 0, 0, Math.PI * 2); ctx.fill();
    } else {
      // legs
      ctx.strokeStyle = '#1e3a8a'; ctx.lineWidth = 13; ctx.lineCap = 'round';
      ctx.beginPath(); ctx.moveTo(-9, -44); ctx.lineTo(-11 - stride * 15, -6); ctx.stroke();
      ctx.beginPath(); ctx.moveTo(9, -44); ctx.lineTo(11 + stride * 15, -6); ctx.stroke();
      // sneakers
      ctx.fillStyle = '#22c55e';
      ctx.beginPath(); ctx.roundRect(-24 - stride * 15, -10, 26, 11, 5); ctx.fill();
      ctx.beginPath(); ctx.roundRect(-2 + stride * 15, -10, 26, 11, 5); ctx.fill();
      // hoodie
      ctx.fillStyle = '#f8fafc';
      ctx.beginPath(); ctx.roundRect(-22, -88, 44, 48, 12); ctx.fill();
      ctx.fillStyle = '#38bdf8';
      ctx.fillRect(-22, -68, 44, 12);
      // red hood / collar
      ctx.fillStyle = '#dc2626';
      ctx.beginPath(); ctx.ellipse(0, -84, 18, 9, 0, 0, Math.PI * 2); ctx.fill();
      // arms
      ctx.strokeStyle = '#f8fafc'; ctx.lineWidth = 11;
      ctx.beginPath(); ctx.moveTo(-20, -80); ctx.lineTo(-32 + stride * 12, -52); ctx.stroke();
      ctx.beginPath(); ctx.moveTo(20, -80); ctx.lineTo(32 - stride * 12, -52); ctx.stroke();
      // spray can in hand
      ctx.fillStyle = '#facc15'; ctx.fillRect(26 - stride * 12, -58, 11, 19);
      ctx.fillStyle = '#0ea5e9'; ctx.fillRect(25 - stride * 12, -62, 13, 6);
      // head
      ctx.fillStyle = '#f5b07a';
      ctx.beginPath(); ctx.arc(0, -104, 20, 0, Math.PI * 2); ctx.fill();
      // eyes
      ctx.fillStyle = '#1e293b';
      ctx.beginPath(); ctx.arc(-7, -105, 2.6, 0, Math.PI * 2); ctx.fill();
      ctx.beginPath(); ctx.arc(7, -105, 2.6, 0, Math.PI * 2); ctx.fill();
      // smile
      ctx.strokeStyle = '#9a3412'; ctx.lineWidth = 2.2;
      ctx.beginPath(); ctx.arc(0, -99, 7, 0.2, Math.PI - 0.2); ctx.stroke();
      // cap
      ctx.fillStyle = '#dc2626';
      ctx.beginPath(); ctx.arc(0, -112, 21, Math.PI, 0); ctx.fill();
      ctx.fillStyle = '#fff';
      ctx.beginPath(); ctx.ellipse(8, -113, 22, 5, -0.08, 0, Math.PI * 2); ctx.fill();
    }
    ctx.restore();
  }

  function draw() {
    ctx.save();
    if (shake > 0) ctx.translate((Math.random() - 0.5) * shake, (Math.random() - 0.5) * shake);
    drawSky();
    drawTrack();
    drawScenery();
    const sorted = objects.filter(o => o.z > -3 && o.z < ZFAR + 6).sort((a, b) => b.z - a.z);
    for (const o of sorted) {
      if (o.type === 'coin') drawCoin(o);
      else if (o.type === 'magnet' || o.type === 'double' || o.type === 'hover') drawPower(o);
      else if (o.type === 'train') drawTrain(o);
      else if (o.type === 'barrier') drawBarrier(o);
      else if (o.type === 'sign') drawSign(o);
    }
    drawPlayer();
    for (const p of particles) {
      ctx.globalAlpha = Math.max(0, p.life * 1.6);
      ctx.fillStyle = p.color;
      ctx.beginPath(); ctx.arc(p.x, p.y, p.r, 0, Math.PI * 2); ctx.fill();
    }
    ctx.globalAlpha = 1;
    ctx.restore();
  }

  /* ---------- Loop ---------- */
  function frame(ts) {
    const dt = Math.min(0.05, (ts - lastTime) / 1000 || 0);
    lastTime = ts;
    if (state === 'menu' || state === 'playing') { time += dt * 0.6; }
    update(dt);
    draw();
    requestAnimationFrame(frame);
  }

  /* ---------- Input ---------- */
  window.addEventListener('keydown', e => {
    const k = e.key.toLowerCase();
    if (['arrowleft', 'arrowright', 'arrowup', 'arrowdown', ' '].includes(k)) e.preventDefault();
    if (state === 'playing') {
      if (k === 'arrowleft' || k === 'a') act('left');
      else if (k === 'arrowright' || k === 'd') act('right');
      else if (k === 'arrowup' || k === 'w' || k === ' ') act('jump');
      else if (k === 'arrowdown' || k === 's') act('roll');
      else if (k === 'e' || k === 'shift') act('hover');
      else if (k === 'escape' || k === 'p') togglePause();
    } else if (state === 'paused' && (k === 'escape' || k === 'p')) togglePause();
    else if ((state === 'menu' || state === 'over') && (k === ' ' || k === 'enter')) startGame();
  });

  // touch swipe + double tap
  let touchStart = null, lastTap = 0;
  canvas.addEventListener('touchstart', e => {
    const t = e.changedTouches[0];
    touchStart = { x: t.clientX, y: t.clientY, t: Date.now() };
    const now = Date.now();
    if (now - lastTap < 300) act('hover');
    lastTap = now;
  }, { passive: true });
  canvas.addEventListener('touchend', e => {
    if (!touchStart || state !== 'playing') return;
    const t = e.changedTouches[0];
    const dx = t.clientX - touchStart.x, dy = t.clientY - touchStart.y;
    if (Math.hypot(dx, dy) > 28) {
      if (Math.abs(dx) > Math.abs(dy)) act(dx < 0 ? 'left' : 'right');
      else act(dy < 0 ? 'jump' : 'roll');
    }
    touchStart = null;
  }, { passive: true });
  document.querySelectorAll('#mobileControls button').forEach(b => {
    b.addEventListener('pointerdown', e => { e.preventDefault(); act(b.dataset.act); });
  });

  /* ---------- UI wiring ---------- */
  function togglePause() {
    if (state === 'playing') { state = 'paused'; audio.music.pause(); show('pause'); }
    else if (state === 'paused') { state = 'playing'; hideAll(); audio.syncMusic(); }
  }

  $('btnPlay').addEventListener('click', startGame);
  $('btnRetry').addEventListener('click', startGame);
  $('btnPause').addEventListener('click', togglePause);
  $('btnResume').addEventListener('click', togglePause);
  $('btnQuit').addEventListener('click', () => { state = 'menu'; audio.music.pause(); show('menu'); });
  $('btnMenu').addEventListener('click', () => { state = 'menu'; show('menu'); });
  $('btnMissions').addEventListener('click', () => { renderMissions(); show('missions'); });
  $('btnSettings').addEventListener('click', () => { syncToggles(); show('settings'); });
  document.querySelectorAll('[data-back]').forEach(b => b.addEventListener('click', () => show('menu')));

  function syncToggles() {
    $('btnSound').textContent = save.sound ? STR.soundOn : STR.soundOff;
    $('btnMusic').textContent = save.music ? STR.musicOn : STR.musicOff;
    $('btnSound').classList.toggle('off', !save.sound);
    $('btnMusic').classList.toggle('off', !save.music);
  }
  $('btnSound').addEventListener('click', () => { save.sound = !save.sound; persist(); syncToggles(); if (save.sound) audio.play(audio.tap); });
  $('btnMusic').addEventListener('click', () => { save.music = !save.music; persist(); syncToggles(); audio.syncMusic(); });

  /* ---------- Boot ---------- */
  resize();
  audio.init();
  syncToggles();
  updateHUD();
  renderMissions();
  show('menu');
  // populate menu preview track
  for (let z = 26; z < ZFAR; z += 17) spawnRow(z);
  requestAnimationFrame(frame);
})();

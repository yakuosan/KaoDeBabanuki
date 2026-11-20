import { randomInt, randomUUID } from 'node:crypto';

const send = (p, type, fields = {}) => p?.send?.({ type, ...fields });
const valid = (n, lo, hi) => Number.isFinite(n) && n >= lo && n <= hi;

export class Relay {
  constructor(now = Date.now, random = randomInt) {
    this.now = now;
    this.random = random;
    this.players = new Map();
    this.rooms = new Map();
    this.queue = [];
    this.games = new Set();
  }

  hello(token, transmit) {
    if (token) {
      const p = this.players.get(token);
      if (!p || p.send || !p.game || this.now() >= p.until) return null;
      p.send = transmit;
      send(p, 'hello', { token });
      const g = p.game;
      if (g.paused != null && g.players.every(x => x.send)) {
        const delay = this.now() - g.paused;
        g.start += delay;
        g.paused = null;
      }
      for (const player of g.players) this.snapshot(player);
      return p;
    }
    const p = { token: randomUUID(), send: transmit, game: null };
    this.players.set(p.token, p);
    send(p, 'hello', { token: p.token });
    return p;
  }

  unlist(p) {
    this.queue = this.queue.filter(x => x !== p);
    if (p.code && this.rooms.get(p.code) === p) this.rooms.delete(p.code);
    p.code = null;
  }

  match(a, b) {
    this.queue = this.queue.filter(p => p !== a && p !== b);
    const g = { players: [a, b], holder: this.random(2) };
    a.game = b.game = g;
    this.games.add(g);
    this.start(g);
  }

  start(g) {
    Object.assign(g, { id: randomUUID(), phase: 'turn', given: [0, 0], ready: new Set(),
      paused: null, turn: 1, joker: this.random(2), start: this.now(), hover: -1 });
    for (const [seat, p] of g.players.entries()) {
      send(p, 'matched', { seat, holder: g.holder, match: g.id });
      this.snapshot(p);
    }
  }

  snapshot(p) {
    const g = p.game, seat = g.players.indexOf(p);
    const common = { match: g.id, seat, holder: g.holder, turn: g.turn, given: g.given[seat] };
    if (g.phase === 'end') {
      send(p, 'finished', { ...common, winner: g.winner, forfeit: g.forfeit });
    } else {
      send(p, 'deal', { ...common, elapsed: Math.max(0, (g.paused ?? this.now()) - g.start) / 1000,
        ...(seat === g.holder ? { joker: g.joker } : {}) });
      if (g.phase === 'decide') send(p, 'decide', { side: g.pick });
      if (g.phase === 'shuffle') send(p, 'result', g.result);
      if (g.paused != null) send(p, 'waiting_peer');
    }
  }

  pick(g, side) {
    g.phase = 'decide';
    g.pick = side;
    g.start = this.now();
    for (const p of g.players) send(p, 'decide', { side });
  }

  finish(g, winner, forfeit) {
    Object.assign(g, { phase: 'end', winner, forfeit, paused: null });
    for (const p of g.players) this.snapshot(p);
  }

  leave(p) {
    this.unlist(p);
    const g = p.game;
    if (!g) return;
    const other = g.players[1 - g.players.indexOf(p)];
    if (g.phase !== 'end') this.finish(g, g.players.indexOf(other), true);
    send(other, 'peer_left');
    for (const member of g.players) {
      this.unlist(member);
      member.game = null;
      if (!member.send) this.players.delete(member.token);
    }
    this.games.delete(g);
  }

  disconnect(p) {
    p.send = null;
    if (!p.game) { this.unlist(p); this.players.delete(p.token); return; }
    p.until = this.now() + 15000;
    if (p.game.phase !== 'end') {
      p.game.paused ??= this.now();
      for (const other of p.game.players) send(other, 'waiting_peer');
    }
  }

  receive(p, m) {
    p.last = this.now();
    if (m.type === 'ping') return send(p, 'pong');
    if (m.type === 'pong') return;
    if (m.type === 'leave') return this.leave(p);
    const g = p.game;
    if (!g) {
      if (m.type === 'queue_leave') return this.unlist(p);
      if (p.code || this.queue.includes(p)) return;
      if (m.type === 'room_create') {
        let code = this.random(10000);
        for (let i = 0; i < 10000; i++, code = (code + 1) % 10000) {
          const key = String(code).padStart(4, '0');
          if (this.rooms.has(key)) continue;
          this.rooms.set(key, p); p.code = key; p.created = this.now();
          return send(p, 'room_created', { code: key });
        }
        return send(p, 'error', { code: 'FULL' });
      }
      if (m.type === 'room_join') {
        const owner = this.rooms.get(m.code);
        if (!owner) return send(p, 'error', { code: 'NOROOM' });
        if (owner.game) return send(p, 'error', { code: 'FULL' });
        return this.match(owner, p);
      }
      if (m.type === 'queue_join') {
        if (this.queue.length) return this.match(this.queue.shift(), p);
        this.queue.push(p);
      }
      return;
    }
    const seat = g.players.indexOf(p), other = g.players[1-seat];
    if (g.paused != null) return;
    if (g.phase === 'end' && m.type === 'rematch') {
      g.ready.add(p);
      if (g.ready.size === 2) { g.holder = 1-g.winner; this.start(g); }
    }
    if (g.phase !== 'turn' || m.turn !== g.turn) return;
    if (m.type === 'face') {
      const keys = ['gazeX','gazeY','expr','sweat','blush'];
      if (keys.every((k,i) => valid(m[k], i < 3 ? -1 : 0, 1)))
        send(other, 'face', Object.fromEntries(keys.map(k => [k, Math.round(m[k]*100)/100])));
    }
    if (seat === g.holder) return;
    if (m.type === 'cursor' && [-1,0,1].includes(m.side) && valid(m.x,0,1920) && valid(m.y,0,1080)) {
      g.hover = m.side;
      send(other,'cursor',{ side: m.side, x: m.x, y: m.y });
    }
    if (m.type === 'pick' && [0,1].includes(m.side) && this.now()-g.start >= 2000 && this.now()-g.start < 15000)
      this.pick(g,m.side);
  }

  tick() {
    const now = this.now();
    for (const p of this.rooms.values()) {
      if (!p.game && (now-p.created >= 600000 || now-p.last >= 120000)) {
        this.unlist(p); send(p,'error',{code:'NOROOM'});
      }
    }
    for (const g of this.games) {
      const expired = g.players.find(p => !p.send && now >= p.until);
      if (expired) { this.leave(expired); continue; }
      if (g.paused != null) continue;
      const age = now-g.start;
      if (g.phase === 'turn' && age >= 15000) this.pick(g, g.hover < 0 ? this.random(2) : g.hover);
      else if (g.phase === 'decide' && age >= 800) {
        const joker = g.pick === g.joker;
        const swaps = joker ? this.random(4) : 0;
        g.result = { side: g.pick, card: joker ? 'JOKER' : 'HEART7', pair: !joker,
          holder: 1-g.holder, swaps, turn: g.turn };
        for (const p of g.players) send(p,'result',g.result);
        if (!joker) this.finish(g,1-g.holder,false);
        else { g.given[g.holder]++; g.phase = 'shuffle'; g.start = now; }
      } else if (g.phase === 'shuffle' && age >= 1000) {
        g.holder = 1-g.holder; g.joker = this.random(2); g.hover = -1;
        g.turn++; g.phase='turn'; g.start=now;
        for (const p of g.players) this.snapshot(p);
      }
    }
  }
}

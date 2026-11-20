import { createServer } from 'node:http';
import { WebSocketServer, WebSocket } from 'ws';
import { Relay } from './relay.js';

const relay = new Relay();
const http = createServer((req,res) => { res.writeHead(200); res.end('KaoDeBabanuki online\n'); });
const sockets = new WebSocketServer({ server: http, maxPayload: 512, perMessageDeflate: false });
sockets.on('connection', ws => {
  let player;
  const arrivals = [];
  const send = msg => { if (ws.readyState === WebSocket.OPEN) ws.send(JSON.stringify(msg)); };
  ws.lastSeen = Date.now();
  ws.on('error', () => ws.terminate());
  ws.on('message', (bytes,binary) => {
    const now = Date.now();
    while (arrivals.length && arrivals[0] <= now-1000) arrivals.shift();
    if (binary || arrivals.length >= 40) return ws.close(1008);
    arrivals.push(now); ws.lastSeen = now;
    let m;
    try { m=JSON.parse(bytes); } catch { return ws.close(1007); }
    if (!m || typeof m.type !== 'string') return ws.close(1007);
    if (!player) {
      if (m.type !== 'hello' || m.version !== 1) {
        send({type:'error',code:'VERSION'}); return ws.close(1008);
      }
      player = relay.hello(m.token,send);
      if (!player) { send({type:'error',code:'SESSION'}); ws.close(1008); }
    } else relay.receive(player,m);
  });
  ws.on('close', () => { if (player) relay.disconnect(player); });
});
setInterval(() => relay.tick(),30).unref();
setInterval(() => {
  for (const ws of sockets.clients) {
    if (Date.now()-ws.lastSeen > 15000) ws.terminate();
    else if (ws.readyState===WebSocket.OPEN) ws.send('{"type":"ping"}');
  }
},5000).unref();
http.listen(Number(process.env.PORT || 8787),process.env.HOST || '0.0.0.0',() => console.log('Listening on', http.address()));

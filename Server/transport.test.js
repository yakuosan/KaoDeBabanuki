import test from 'node:test';
import assert from 'node:assert/strict';
import { spawn } from 'node:child_process';
import { once } from 'node:events';
import { WebSocket } from 'ws';

test('wire protocol version, ping, size and rolling rate limit', async t => {
  const child=spawn(process.execPath,['server.js'],{cwd:new URL('.',import.meta.url),env:{...process.env,HOST:'127.0.0.1',PORT:'0'}});
  t.after(()=>child.kill());
  const [ready]=await once(child.stdout,'data');
  const port=/port: (\d+)/.exec(ready.toString())[1];
  const connect=async()=>{
    const ws=new WebSocket('ws://127.0.0.1:'+port);
    await once(ws,'open');t.after(()=>ws.terminate());return ws;
  };
  const exchange=async(ws,m)=>{
    const next=once(ws,'message');
    ws.send(JSON.stringify(m));return JSON.parse((await next)[0]);
  };
  const old=await connect();assert.equal((await exchange(old,{type:'hello',version:0})).code,'VERSION');
  const flood=await connect();assert.ok((await exchange(flood,{type:'hello',version:1})).token);
  assert.equal((await exchange(flood,{type:'ping'})).type,'pong');
  const limit=once(flood,'close');for(let i=0;i<39;i++)flood.send('{"type":"pong"}');
  assert.equal((await limit)[0],1008);
  const large=await connect();const end=once(large,'close');
  large.send('x'.repeat(513));assert.equal((await end)[0],1009);
});

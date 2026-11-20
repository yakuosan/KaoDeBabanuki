import test from 'node:test';
import assert from 'node:assert/strict';
import { Relay } from './relay.js';

function setup() {
  let now=0;
  const relay=new Relay(()=>now,()=>0);
  const add=()=>{
    const messages=[];
    const p=relay.hello(null,m=>messages.push(m));
    return {p,messages,send:(type,fields={})=>relay.receive(p,{type,...fields}),
      last:type=>messages.filter(m=>m.type===type).at(-1)};
  };
  return {relay,add,step:ms=>{now+=ms;relay.tick();}};
}
test('assigned room codes, admission, capacity, separate hands and authoritative draw',()=>{
  const {add,step}=setup(), a=add(), b=add(), c=add();
  a.send('room_create'); const {code}=a.last('room_created');assert.match(code,/^\d{4}$/);
  c.send('room_join',{code:'9999'});assert.equal(c.last('error').code,'NOROOM');
  b.send('room_join',{code}); c.send('room_join',{code});assert.equal(c.last('error').code,'FULL');
  assert.equal(a.last('deal').joker,0);assert.ok(!('joker' in b.last('deal')));
  const pick={side:0,turn:1};
  b.send('pick',pick);assert.equal(a.last('decide'),undefined);
  step(2000);a.send('pick',pick);assert.equal(a.last('decide'),undefined);
  b.send('pick',pick);step(799);assert.equal(a.last('result'),undefined);
  step(1);assert.equal(a.last('result').card,'JOKER');
  step(1000);assert.equal(b.last('deal').holder,1);assert.ok(!('joker' in a.last('deal')));
  step(2000);a.send('pick',{side:1,turn:2});step(800);
  assert.equal(a.last('finished').winner,0);assert.equal(a.last('finished').given,1);
  a.send('rematch');b.send('rematch');assert.equal(b.last('deal').holder,1);
});
test('FIFO cancel, timeout auto-pick and rematch consent',()=>{
  const {add,step}=setup(), a=add(), b=add(), c=add();
  a.send('queue_join');a.send('queue_leave');b.send('queue_join');c.send('queue_join');
  assert.ok(!a.last('matched'));assert.ok(b.last('matched'));
  c.send('cursor',{turn:1,side:1,x:1400,y:500});step(15000);assert.equal(c.last('decide').side,1);
  step(800);assert.equal(c.last('finished').winner,1);
  const first=c.last('matched').match;c.send('rematch');assert.equal(c.last('matched').match,first);
});
test('resume freezes turn clock, restores only own hand, disconnect forfeits at 15s',()=>{
  const {relay,add,step}=setup(), a=add(), b=add();
  a.send('queue_join');b.send('queue_join');step(3000);relay.disconnect(b.p);step(14000);
  assert.ok(a.last('waiting_peer'));assert.equal(a.last('finished'),undefined);
  relay.hello(b.p.token,m=>b.messages.push(m));
  assert.equal(a.last('deal').elapsed,3);assert.ok(!('joker' in b.last('deal')));
  relay.disconnect(b.p);step(14999);assert.equal(a.last('finished'),undefined);
  step(1);assert.equal(a.last('finished').winner,0);assert.equal(a.last('finished').forfeit,true);
  assert.equal(relay.hello(b.p.token,()=>{}),null);
});
test('unused rooms expire on age or idle time',()=>{
  const {relay,add,step}=setup(), a=add();
  a.send('room_create');step(120000);assert.equal(relay.rooms.size,0);
  a.send('room_create');
  for(let n=0;n<10;n++){a.send('ping');step(60000);}
  assert.equal(relay.rooms.size,0);
});

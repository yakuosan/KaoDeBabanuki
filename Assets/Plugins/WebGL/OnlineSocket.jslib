mergeInto(LibraryManager.library, {
  $KaoSockets: { next: 1, entries: {} },
  KaoConnect__deps: ['$KaoSockets'],
  KaoConnect: function(url) {
    var id = KaoSockets.next++, entry = { inbox: [] };
    KaoSockets.entries[id] = entry;
    try {
      var ws = entry.ws = new WebSocket(UTF8ToString(url));
      ws.onopen = function() { entry.inbox.push('open'); };
      ws.onmessage = function(e) { entry.inbox.push(e.data); };
      ws.onclose = function() { entry.inbox.push('close'); };
    } catch(e) { entry.inbox.push('close'); }
    return id;
  },
  KaoSend__deps: ['$KaoSockets'],
  KaoSend: function(id, text) {
    var ws = KaoSockets.entries[id].ws;
    if (ws && ws.readyState === 1) ws.send(UTF8ToString(text));
  },
  KaoPoll__deps: ['$KaoSockets'],
  KaoPoll: function(id) {
    var entry = KaoSockets.entries[id];
    if (!entry || !entry.inbox.length) return 0;
    var text = entry.inbox.shift(), size = lengthBytesUTF8(text) + 1;
    var p = _malloc(size); stringToUTF8(text, p, size); return p;
  },
  KaoClose__deps: ['$KaoSockets'],
  KaoClose: function(id) {
    var e = KaoSockets.entries[id]; delete KaoSockets.entries[id];
    if (e && e.ws) e.ws.close();
  }
});

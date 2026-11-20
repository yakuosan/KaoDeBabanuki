mergeInto(LibraryManager.library, {
  KaoDownloadPng: function(name, data, length) {
    var url = URL.createObjectURL(new Blob([HEAPU8.slice(data, data + length)], {type: 'image/png'}));
    var link = document.createElement('a');
    link.href = url; link.download = UTF8ToString(name);
    document.body.appendChild(link); link.click(); link.remove();
    setTimeout(function() { URL.revokeObjectURL(url); }, 1000);
    FS.syncfs(false, function(error) { if (error) console.warn(error); });
  },
  KaoShortEdge: function () { return Math.min(window.innerWidth, window.innerHeight); },
  KaoPortrait: function () { return window.innerHeight > window.innerWidth ? 1 : 0; }
});

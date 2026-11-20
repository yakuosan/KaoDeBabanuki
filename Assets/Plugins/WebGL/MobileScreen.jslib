mergeInto(LibraryManager.library, {
  KaoShortEdge: function () { return Math.min(window.innerWidth, window.innerHeight); },
  KaoPortrait: function () { return window.innerHeight > window.innerWidth ? 1 : 0; }
});

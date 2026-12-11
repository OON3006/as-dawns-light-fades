mergeInto(LibraryManager.library, {
  TS_PixelRatio: function () {
    var c = (typeof Module !== 'undefined' && Module.canvas) ? Module.canvas : document.querySelector('canvas');
    if (!c || !c.clientWidth) return window.devicePixelRatio || 1;
    return c.width / c.clientWidth;
  }
});

// สะพานไปยัง window.TS_art ในหน้าเว็บ (WebPage/index.html) สำหรับระบบเปลี่ยนภาพในเกม
mergeInto(LibraryManager.library, {
  TS_ArtArm: function (keys, w, h, mode) {
    if (window.TS_art) window.TS_art.arm(UTF8ToString(keys), w, h, mode);
  },
  TS_ArtRemove: function (keys) {
    if (window.TS_art) window.TS_art.remove(UTF8ToString(keys));
  },
  TS_ArtLoadAll: function () {
    if (window.TS_art) window.TS_art.loadAll();
  },
  TS_ArtSave: function () {
    if (window.TS_art) window.TS_art.save();
  }
});

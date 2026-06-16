mergeInto(LibraryManager.library, {
  IdleOn_RegisterPageHideSave: function () {
    if (window.__idleOnSaveBound) return;
    window.__idleOnSaveBound = true;

    function trySave() {
      var instance = window.unityInstance || window.gameInstance;
      if (instance && instance.SendMessage)
        instance.SendMessage("GameManager", "OnWebPageHide", "");
    }

    document.addEventListener("visibilitychange", function () {
      if (document.visibilityState === "hidden")
        trySave();
    });
    window.addEventListener("pagehide", trySave);
  }
});

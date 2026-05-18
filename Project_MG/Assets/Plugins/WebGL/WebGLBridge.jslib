mergeInto(LibraryManager.library, {
  SendRaceResultToJS: function (jsonPtr) {
    var json = UTF8ToString(jsonPtr);
    var targetOrigin = "*"; // Development fallback. Next.js GameCanvas must validate event.origin.

    try {
      var parsedJson = JSON.parse(json);
      window.parent.postMessage(
        {
          type: "RACE_COMPLETE",
          payload: parsedJson,
        },
        targetOrigin
      );
    } catch (error) {
      console.error("[WebGLBridge] Failed to parse race result JSON", error, json);
    }
  },
});

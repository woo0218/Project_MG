mergeInto(LibraryManager.library, {
  SendRaceResultToJS: function (jsonPtr) {
    var json = UTF8ToString(jsonPtr);
    window.parent.postMessage(
      {
        type: "RACE_COMPLETE",
        payload: JSON.parse(json),
      },
      "*"
    );
  },
});

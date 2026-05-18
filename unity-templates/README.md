# Unity Templates

These files are integration templates only.

Unity Editor setup is still required for:

- Scene configuration
- Track geometry
- Car prefab and materials
- Camera
- Checkpoints and sector triggers
- WebGL build generation

Do not treat Unity gameplay or WebGL build output as complete unless actual Unity project files and build artifacts exist.

Important timing rule:

- `FINISH_COOLDOWN_MS` prevents repeated finish-line triggers in Unity.
- `MIN_LAP_TIME_MS` is server validation for unrealistic lap records.
- Do not use `MIN_LAP_TIME_MS` as a Unity finish-line cooldown.

# Fork notes — `feed-overlay` branch

Fork of [YusufOzmen01/kikitan-translator](https://github.com/YusufOzmen01/kikitan-translator)
(`upstream` remote). This branch adds a VRCT-style in-memory translation feed
and a native Windows UI, without touching the speech/translation backend.

## What changed

**New: `KikitanTranslator.Uno`** — Uno Platform 7 host (.NET 10), no
webview/WebView2 (upstream's `KikitanTranslator.Photino` project is
untouched and still builds). It replaced the WinForms host outright in
the Uno migration (2026-11-24); the `KikitanTranslator.WinForms`
project is deleted. One head: WinAppSDK (`net10.0-windows10.0.19041`,
native WinUI 3, self-contained deployment — the Windows App Runtime
DLLs ship in the folder, so users install nothing), picked after the
issue #1 benchmark (67.4 vs 206.6 MiB private working set idle against
the Skia head; managed heap only 4.8 vs 18.5 MiB, so the gap is native,
not GC). The Skia Desktop head was deleted outright (2026-11-26): the
app is Windows-only, so there is no cross-platform head to keep. No
single-file for WinAppSDK (unsupported), so the zip holds loose files.
`AppEngine` also logs a `[MEMORY]` line at startup and every 60s (GC
heap, working set, private bytes) from the same benchmark work.

- `Platforms/Windows/WindowsStartup.cs` — entry point: the fork setup
  (mutex, config dir, logging, first-run language, `AppEngine`
  creation) run from the `App` constructor, since WinUI startup is
  generated. `MainWindow.Closed` disposes the engine.
- `App.xaml.cs` — `OnLaunched` sets `AppWindow.TitleBar.PreferredTheme`
  to `UseDefaultAppMode`: the title bar is drawn by DWM, not WinUI, and
  Windows defaults it to light, so it never follows the app theme on its
  own. Following the Windows app-mode setting needs no theme-change
  handler (Win11 only in practice; guarded by
  `IsCustomizationSupported`).
- `AppEngine.cs` — pipeline orchestration, mirrors upstream `Photino/Manager`
  (same recognizers/translators/capture, chatbox + OSC outputs, mic fallback
  watcher, overlay process launch). Adds the translation feed as a plain
  `IOutput` (`Custom`) on both mic and desktop pipelines, and pushes feed
  frames to the overlay through the `kikitan-feed` pipe.
- `TranslationFeed.cs` — thread-safe in-memory ring buffer (200 entries,
  like VRCT: no persistence). Incoming (desktop) speech only by default;
  `feed_show_own` opts the user's own mic transcription back in.
- `FeedPipeWriter.cs` — JSON over a named MMF (`kikitan-pipe` is upstream's
  legacy single-message pipe; `kikitan-feed` is new and carries entries +
  overlay config).
- `MainPage.xaml` + `MainPage.xaml.cs` — settings UI (languages,
  recognizer/translator, mic, VRChat/chatbox options, API keys, overlay
  settings) bound to the shared `AppConfig` (`%APPDATA%/Kikitan Translator/config.json`, same file as
  upstream), plus a live feed list: a virtualized `ItemsRepeater` with one
  entry per message (timestamp + speaker + transcription/translation lines,
  incoming blue, own mic green), auto-scrolling while pinned to the end.
  A ›/‹ chevron on the divider hides the feed (the log) so the settings
  take the whole window (and back). The chevron is a plain element, not a
  Button — a Button swallows PointerPressed for its own click handling,
  which killed both the tap and the drag. Press and drag it to resize the
  settings column, tap it to hide/show the log; the 20px strip stays
  grabbable by touch either way.
  One scrolling page of VRCT-style collapsible sections instead of tabs,
  split into three views in the same window: Main (Control, Send text,
  Languages — all start expanded), Overlay (Desktop, HMD, Left hand, Right
  hand, Shared), and Settings (Voice, VRChat, API keys, Display — all start
  collapsed), switched by a WinUI Pivot at
  the top of the left column (the Windows Phone metro pivot; each PivotItem
  holds its view's ScrollViewer, so no code reacts to the switch). Control holds Start/Stop
  and Send text; Languages holds the From dropdown, the To dropdown, and
  the target-language quick buttons under it. Main also holds an Advanced
  expander (starts collapsed) with the translate/transcription options as
  ToggleSwitches — show transcription, translate my/incoming speech,
  transcription only — moved out of the Settings Voice section so they
  aren't buried. The Overlay pivot holds one section per overlay: Desktop
  (enable toggle), HMD / Left hand / Right hand (each an enable toggle
  plus its own position X/Y/Z), and Shared (max entries, font size, width,
  opacity, display sec, fadeout sec, show original text, show own mic in
  feed). The VRChat checkboxes stay checkboxes in Settings. Start/Stop and Restart to
  update use the system accent button style so the two actions users must
  notice stand out. Voice holds speech: From/
  recognizer/translator/mic (the To dropdown lives only in Languages,
  not duplicated here). The quick
  buttons switch the target language in one tap — Korean, Japanese,
  Chinese, Arabic, Spanish, in that order — through the same path as the
  To dropdown, with the active one bolded. A dropdown never changes on
  mouse-wheel scroll unless its list is open, so scrolling the pane can't
  flip a setting the cursor passes over. UI language: `UiLanguage.cs`
  translates the whole UI into English, Korean, Japanese, Chinese, Arabic,
  Spanish and Russian (one table, no .resx); it defaults to the Windows
  display language and is switched from a button on Main showing the current
  language's flag + native name, with a menu listing all seven the same
  way. The flags are real pictures, not emoji — Windows has no flag glyphs
  (Segoe UI Emoji renders them as the two-letter code) — bundled as loose
  PNGs in `Assets/flags/` (loaded via `ms-appx` URIs, cached by
  `FlagImages.cs`), flat 4:3 renders of lipis/flag-icons via flagcdn.com, MIT (license
  in `Assets/flags/LICENSE.txt`); Arabic uses the Saudi flag as the
  conventional stand-in. Saved as `ui_language`, empty means follow Windows. The From dropdown is on Main too, synced with
  the one in Voice, and on a true first run it defaults to the UI
  language (Spanish maps to es-ES, the Source list has no plain "es").
  Layout stays left-to-right in all languages; changing the UI language
  restarts the engine like any other setting change. The Send text box translates typed text
  directly: no Start needed (standalone translation in `AppEngine` when the
  mic pipeline isn't running), and typing in it shows the VRChat typing
  indicator, cleared 5s after the last keystroke or on send. The indicator
  is keystrokes-only — speech output never sends it — and only character
  keys trigger it (Backspace, Delete, arrows, Enter never do); a second
  clear goes out 1s after each send. Speech typing is driven separately by
  the mic pipeline (true on interim, false on mic final including
  translation failure, so it can't stick on); incoming speech and typed
  sends never drive it. The title bar shows the short build
  SHA from `version.txt`, so a stale build is visible at a glance.
- `Languages.cs` — generated from upstream
  `KikitanTranslator.Photino/UserInterface/src/util/constants.ts`.
- `OscWatcher.cs` — copied from upstream Photino (mute detection), namespace
  adjusted.

**`KikitanTranslator.Base`** — one additive edit, marked `// FORK`:

- `Utility/AppConfig.cs`: overlay/feed settings
  (`overlay_max_entries`, `overlay_font_size`, `overlay_opacity`,
  `overlay_hmd_enabled` / `overlay_left_enabled` / `overlay_right_enabled`,
  `overlay_width_cm`,
  `overlay_show_original`, `overlay_display_duration_sec`,
  `overlay_fadeout_duration_sec`, `overlay_pos_x/y/z_hmd/left/right`,
  `desktop_overlay_enabled`) plus Uno-only UI settings
  (`ui_scale`: window/control scale percent, applied live with no restart;
  `log_font_size`). Unknown to upstream builds, which ignore extra
  JSON members. One-time migration on load: a config with the old single
  `overlay_anchor` + `overlay_pos_x/y/z` (and no per-anchor keys) enables
  that anchor and copies its position to all three anchors, so nothing
  moves; the old keys are dropped on the next save.

**`KikitanTranslator.Overlay`** — additive + small marked edits:

- `FeedPipe.cs` (new) — JSON DTOs + tolerant `FeedPipeReader`
  (returns null when the pipe is absent).
- `FeedRenderer.cs` (new) — SkiaSharp multi-line feed renderer, extracted
  from `OverlayServer` so it can be tested in isolation (`tests/FeedTests`).
  Font size is fixed from config; **the box grows with content** (up to a cap,
  oldest lines trimmed) instead of shrinking text. Desktop entries render
  light-blue, mic entries white; overlay messages carry no timestamp
  (the log feed still shows them). An empty feed renders fully transparent —
  no "Waiting for speech…" placeholder.
- `OverlayServer.cs` — `StartFeedReader` poll loop; `SendFeed` routes rendered
  feed frames to the desktop form / VR overlays. One `OpenVROverlay`
  instance per enabled anchor (created lazily, hidden — never destroyed —
  when its anchor is turned off); all enabled anchors get the same frame.
- `OpenVROverlay.cs` — one instance per anchor (HMD / left hand / right
  hand, each with its own overlay key), anchor presets with HMD
  fallback when a controller isn't tracked, per-anchor position offsets,
  display duration + fadeout, persistent feed display, per-tick transform
  updates for hand tracking, width/opacity from config. Legacy timed
  single-message path preserved.
- `Form1.cs` — `SetFeedImage` (persistent, optional display duration) /
  `ClearImage`; feed drawn larger than legacy messages.
- `Program.cs` — watchdog also accepts the Uno host process
  (`KikiVRCTan.exe`); VR overlay
  loop moved to a background thread so the desktop form runs alongside it.
- `Form1.cs` — desktop overlay is a normal window now (title bar, taskbar
  entry, 1280x720 centered): movable, minimizable, resizable, closeable.
  Closing just hides it (the VR overlay lives in the same process, so the
  process must stay up); the setting stays on in the host and feed frames
  will not pop it back open until the desktop overlay is toggled off and
  on again. The window starts hidden and appears on the first feed frame,
  so no empty titled window sits on the desktop when the overlay is off.
  (Was borderless fullscreen click-through; nothing could move, minimize,
  or close it. Deliberately no overlay-to-host channel: close does not
  touch the setting.)

`sln` — Uno project added (WinForms project deleted). The Uno build also builds + stages
`KikiVRCTan.Overlay.exe` in an `overlay/` subfolder next to the host exe — not
in the same folder, because the Skia host shipped a loose `libSkiaSharp.dll` (SkiaSharp 4.156.0)
while the overlay uses SkiaSharp 3.119.2; sharing the folder made the overlay load the
host's native 156.0, fail SkiaSharp's native-version check, and die silently at startup
(2026-11-26). The subfolder keeps each exe's natives separate, so either side's
SkiaSharp can move independently.

## Upstream sync strategy

- Every fork change is marked `// FORK (feed-overlay):` — grep for it.
- Rule: **additive only** in shared projects (`Base`, `Overlay`). New files or
  new blocks; no signature changes, no restructures. The only modified shared
  file with logic is `OverlayServer.cs`/`OpenVROverlay.cs`/`Form1.cs`
  (overlay), each change fenced by `// FORK` comments.
- To pull upstream: `git fetch upstream && git merge upstream/main`
  (resolve; the `// FORK` blocks are small and localized). The Photino web UI
  is untouched, so its churn never conflicts with the Uno host.

## Distribution

No installer — KikiVRCTan is portable. The workflow publishes a
self-contained, single-file win-x64 build (`PublishSingleFile`; the zip holds
the two exes, `silero_vad.onnx`, the `Assets/flags/` pictures, and `version.txt`) as
`KikiVRCTan-portable.zip`, attached to the `feed-overlay-latest` prerelease
(and as a workflow artifact).

Download, extract anywhere, run `KikiVRCTan.exe`. Everything
(app, `config.json`, `logs/`) stays in that one folder: no %APPDATA%, no
registry, no install step, no admin rights. To update, extract the new zip
over the same folder — the zip contains no `config.json`, so your settings
survive.

A simple self-updater (`Updater.cs`) checks `version.txt` on the release at
startup; on mismatch it downloads the zip in the background and shows a
"Restart to update" button, which applies the update via a batch script
(preserving `config.json`) and restarts the app. The zip also ships a
`manifest.txt` listing every shipped file; on update the app deletes files
the old manifest lists but the new one doesn't, so files a release stops
shipping don't linger. Only ever-listed shipped files are deleted — user
files in the folder are never touched.

## Tests

`tests/FeedTests` — Linux-runnable: feed pipe round-trip (skipped on Linux,
named MMFs are Windows-only) and `FeedRenderer` scenarios saved as PNGs for
visual inspection. The Uno UI and OpenVR overlay need real Windows.

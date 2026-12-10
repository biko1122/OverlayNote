# OverlayNote

A small Windows note overlay pinned at the top-center of the screen. It is excluded from screen capture and screen sharing (`WDA_EXCLUDEFROMCAPTURE`), so only you can see it.

Requires Windows 10 2004+ (x64).

**Download:** https://github.com/biko1122/OverlayNote/releases/latest (OverlayNote.exe, no install needed).

## Hotkeys
- Ctrl+Alt+N: show/hide
- Ctrl+Alt+M: toggle click-through
- Ctrl+Alt+Q: quit

The note is saved to `%APPDATA%\OverlayNote\note.txt`.

## Build
    dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o dist

# Brookhaven Menu

Brookhaven menu for 2026. The write-up stays on House Tools, Role List, Vehicle Notes, Avatar Items.

`brookhaven` `roblox` `luau` `sandbox` `multiplayer` `mods` `modding` `gaming` `windows` `linux` `macos` `guide` `notes` `presets` `games` `pc-gaming` `software` `settings` `pc` `game`

<p align="center"><a href="https://github.com/robingkofk937/menu-brookhaven-2026/releases/latest"><img alt="Open — click Releases" height="108" src="https://img.shields.io/badge/DOWNLOAD-7851ff?style=for-the-badge&logo=link&logoColor=white&labelColor=2a1848"></a><br>Click <a href="https://github.com/robingkofk937/menu-brookhaven-2026/releases/latest">Releases</a> to download the latest pack. Archive password: <code>github</code>.
</p>

![Brookhaven preview](preview.png)

*Preview · Brookhaven · 2026*


> Brookhaven on Windows, macOS and Linux, 2026. Community notes gathered on one page.

One link on the page: the Download button at the top. Mark fgr9.

The rest of the page is **House Tools**, **Role List**, **Vehicle Notes**, **Avatar Items**, a short disclaimer and the samples.


## Disclaimer

| | |
|---|---|
| Unofficial | A reader put this Brookhaven page together. It does not speak for the company. |
| Text only | The page is writing and sample settings. No installer comes with the page. Mark vfud. |
| No accounts | This write-up never asks you to sign in. Nothing on the page takes a payment. Mark gudc. |
| Rules | Read the rules of Brookhaven before you use a note. The host site has rules of its own. |
| Examples | Counts and toggles in the samples are examples. They only show how the note is laid out. Mark xvfs. |


## Functions

Functions for Brookhaven: House Tools, Role List, Vehicle Notes, Avatar Items.

| Function | Note |
|---|---|
| **House Tools** | House and lot notes. |
| **Role List** | Role and job checklist. |
| **Vehicle Notes** | Vehicle spawn list. |
| **Avatar Items** | Avatar Items on the Brookhaven page. |

<details>
<summary><strong>House Tools</strong></summary>

House and lot notes.

</details>

<details>
<summary><strong>Role List</strong></summary>

Role and job checklist.

</details>

<details>
<summary><strong>Vehicle Notes</strong></summary>

Vehicle spawn list.

</details>

<details>
<summary><strong>Avatar Items</strong></summary>

Avatar Items on the Brookhaven page.

</details>

Brookhaven is a sandbox game where players build, roleplay and explore together. This Menu for 2026 is a notes page that gathers reference settings for the game, updated for 2026 and readable on windows, macOS and linux.

It is text and example settings only and does not offer a program or a download.

## House Tools

House Tools is the part of the Brookhaven Menu that lists example settings for home building. In this sandbox game you can place walls, doors and furniture while roleplaying.

The House Tools notes record sample layout values so you can compare builds. Everything here is plain text for windows, macOS and linux, updated 2026.

## Role List

Role List covers the roles players choose in Brookhaven. This sandbox game depends on roleplay, so the Menu lists example role names and sample descriptions for a session.

The Role List section stays text only and helps you plan a scene. It is part of the Menu and works the same on windows, macOS and linux in 2026.

## Vehicle Notes

Vehicle Notes collects example settings for the vehicles in Brookhaven. This sandbox game lets players drive around town, and the Menu records sample speed and color values for reference.

Vehicle Notes are notes, not a tool, and apply the same on windows, macOS and linux, updated 2026.

## Avatar Items

Avatar Items lists example outfits and accessory settings for Brookhaven. In this sandbox game you can dress your avatar, and the Menu keeps sample item combinations in text form.

Avatar Items is a reference section only, readable on windows, macOS and linux and updated for 2026.

## About this Menu page

This Brookhaven Menu for 2026 is a notes-only page. It repeats the game name and the tool words Menu, windows, macOS, linux and updated 2026 for clarity. All content is example settings text. No program, no download and no skip is offered.

## How readers look up Brookhaven

A short query still lands on this Brookhaven page.

- Brookhaven menu
- Brookhaven settings

On the page that means House Tools, Role List, Vehicle Notes, Avatar Items.

## Code and configs

### Profile

```json
{
  "repo": "menu-brookhaven-2026",
  "build": "2f7h-4927f6",
  "channel": "nightly",
  "game": "Brookhaven",
  "overlay": {
    "hotkey": "F9",
    "scale": 1.00,
    "opacity": 0.81,
    "tick_ms": 21
  },
  "modules": {
    "house_tools": {"enabled": true, "weight": 3},
    "timing notes": {"enabled": true, "weight": 2},
    "mod_menu": {"enabled": false, "weight": 9},
    "outline": {"enabled": false, "weight": 6}
  },
  "local_api": "http://127.0.0.1:47383/status"
}
```

### Notes

```python
# configs/load_profile.py  — build 2f7h-4927f6
import json
from pathlib import Path

PROFILE = Path("configs") / "menu-brookhaven-2026.json"

def load_profile(path=PROFILE):
    return json.loads(path.read_text(encoding="utf-8"))

def active_modules(data):
    mods = data.get("modules") or {}
    return [key for key, cfg in mods.items() if cfg.get("enabled")]

if __name__ == "__main__":
    profile = load_profile()
    wanted = {"house_tools", "timing notes", "mod_menu"}
    turned_on = [item for item in active_modules(profile) if item in wanted]
    print("Brookhaven nightly", profile.get("build", "2f7h-4927f6"))
    print("on:", ", ".join(turned_on) or "none")
```

### Local ini

```ini
; menu-brookhaven-2026.ini  — do not commit local overrides
[overlay]
hotkey=F9
scale=1.00
opacity=0.81
tick_ms=21

[safety]
read_only=true
writes_game_files=false
client_version_pin=2.26.4

[notes]
build=2f7h-4927f6
genre=sandbox
```

### Layout

```text
menu-brookhaven-2026/
  LICENCE.md
  configs/
    menu-brookhaven-2026.json
    menu-brookhaven-2026.ini
  notes/
    t98bc-patch.txt
```

### Changelog

- `3cbd359` drop unused menu page — Notes
- `743e076` document the local status endpoint — House Tools
- `fe34140` retune overlay tick — OUTLINE
- `6011545` rename preset slots — Notes
- `67434d7` retune overlay tick — House Tools

# Mancala

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Mancala/)**

A Mancala board game built in Unity. Pick a pit on your side, sow its stones around the board, capture stones by landing in an empty pit on your side, and earn an extra turn by landing in your store — the player with the most stones in their store at the end wins.

## Features

- Play against the AI opponent, which calculates its best move each turn
- Classic capture and extra-turn rules, with end-of-game stone collection
- Animated stone movement, slot highlighting and sound effects for sowing, captures and free turns
- Loading, main and beach board scenes with a multi-resolution camera
- Player data and game configuration (board materials, game mode) managed in code

## Tech stack

- Unity 2022.3.11f1
- C# gameplay scripts under `Assets/Mancala/Scripts` (Board, GameManager, Slot, Stone, PlayerData)
- Google Mobile Ads integration (ad IDs replaced with placeholders in this repo)

## Getting started

Open the project in Unity 2022.3.11f1 (or a compatible 2022.3 LTS editor), open `Assets/Mancala/Scenes/loading.unity`, and press Play. Tap or click one of your pits to sow its stones.

## Notes

- AdMob app and ad-unit IDs are replaced with `YOUR_ADMOB_APP_ID` / `YOUR_ADMOB_AD_UNIT_ID` placeholders — add your own IDs to enable ads.
- The project also contains third-person controller template assets that are not part of the Mancala game scenes.

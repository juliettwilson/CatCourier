# DECISIONS.md - Cat Courier

What I asked the AI agent, what it got wrong, what I changed and why.

## Week 10 - Three enemy types

2026-11-11  Chose 3 enemies for my rooftop game: pigeon (dives from the sky), dog (patrol + chase on a roof), crow (throws pebbles). Asked the agent (Claude) to make the art, the 3 state machines and place them in Level 1.
2026-11-11  Agent's first Dog got stuck at the edge of its roof and never turned around (Clamp kept x inside the limits, so "x > rightX" was never true). Changed the check to >= and <=.
2026-11-11  First pigeon patrolled right above the first gap and dived while the cat was jumping, so the cat always fell in the first 5 seconds. Pigeon1 leftX 9 -> 11.5.
2026-11-11  Falling between roofs sent the cat back to the very start - too harsh with enemies. Now the cat goes back to the last roof it stood on (lastGround) and blinks for 1 s.
2026-11-11  Added a "TRY N" counter so tries are easy to count in the playtest.

## Week 11 - Data and saves

2026-11-18  Asked the agent (Claude) to move every balance number out of the scripts into ScriptableObjects: PlayerStats, PigeonStats, DogStats, CrowStats, ItemValues (Assets/Data). Now I can change speed or jump in the Inspector during Play mode without touching code.
2026-11-18  Level 1 was built by hand in the scene, so it could not be reused. Now the scene "Game" is empty and LevelBuilder spawns roofs, props, fish, enemies and the door from a LevelData asset. 3 levels: ROOFTOPS, MARKET, CONSTRUCTION. Same scene code for all of them.
2026-11-18  Save is JSON (JsonUtility) in Application.persistentDataPath/save.json, not BinaryFormatter. JSON is easy to read and to break on purpose for the test.
2026-11-18  Load is inside try/catch. Tested: cut the file in half -> warning in Console, game starts with default progress, no crash. Missing file -> defaults too.
2026-11-18  Save happens after a level is delivered, when the volume slider changes, in OnApplicationPause(true) and on quit.
2026-11-18  Reset progress asks "ARE YOU SURE?" first. I decided reset keeps the music volume, because it is a setting and not progress.
2026-11-18  Bug: when I opened a level from the menu, the HUD (hearts, timer, jump button) was in the wrong place. SafeArea only updated when the safe area changed, not when the screen size changed after loading the scene. Now it checks the screen size too.
2026-11-18  Every level now has a time limit from LevelData (90 / 100 / 110 s). Timer turns red in the last 10 seconds.

## Week 12 - Sound pass

2026-11-21  Asked the agent (Claude) for a full sound layer. I did not want sounds from random sites with unclear licenses, so all 14 sounds and 2 music loops are made by a script (Tools/make_sounds.py, square/triangle waves + noise). License CC0, listed in README.md.
2026-11-21  Mixer: Master > Music > MusicTracks and Master > SFX, exposed MusicVol and SFXVol. First plan had the Paused snapshot lower the Music group, but an exposed parameter is controlled by the script and the snapshot can't change it. So the pause changes the child group MusicTracks (-10 dB + Lowpass 900 Hz) and the slider changes Music.
2026-11-21  Pause sets Time.timeScale = 0, so the snapshot transition and the crossfade would freeze. Mixer Update Mode is Unscaled Time and the crossfade uses unscaledDeltaTime.
2026-11-21  Volume slider is 0..1 but the mixer wants dB, so Log10(value) * 20 (0.5 = -6 dB). mixer.SetFloat does not work in Awake, so the volumes are set in Start. Saved as musicVolume / sfxVolume in save.json; tested: changed SFX to -11.7 dB, restarted, still -11.7 dB.
2026-11-21  One AudioManager with DontDestroyOnLoad; it only starts a track if it is not already playing, so music does not restart on level reload or next level (checked: time kept going after reload). Repeated sounds get pitch 0.92-1.08, hit and pickup have 2 clips.
2026-11-21  The agent's editor script for making the mixer failed first (AddGroupToCurrentView crashed because the new mixer has no views). Removed that call; the groups still show in the mixer window.

## Week 13 - Juice pass (done late, on 2026-12-09)

2026-12-09  Asked the agent (Claude) for particles on 5 events (hit, fish pickup, enemy defeat, landing/jump dust, win), screen shake, hit stop and a hit flash. Particles are 5 ParticleSystems made once; events only call Emit(), so nothing is created while playing.
2026-12-09  Installed URP for the Volume and Shader Graph. The agent first made a URP asset with the 3D Universal renderer: roofs and fish were drawn with the sky texture. Switched to the URP 2D renderer and the sprites are right again.
2026-12-09  Hit flash is a Shader Graph (Sprite Unlit): texture x vertex color + _FlashColor. The script sets _FlashColor with a MaterialPropertyBlock, so there is no new material on every hit, and the blink alpha from SpriteRenderer.color still works.
2026-12-09  Hit stop sets Time.timeScale = 0 for 0.05-0.06 s and always gives 1 back, except when the pause menu was opened meanwhile (PauseMenu.paused). Shake and flash use unscaled time so they still move during the freeze.
2026-12-09  Post-processing: bloom 0.6 (threshold 0.9), contrast +12, saturation +15, vignette 0.28. Kept it soft so enemies and buttons stay readable. Key E turns all effects off/on for the before/after video.

## Week 14-15 - Release sprint

2026-12-09  Asked the agent for kz/ru/en. Loc.cs has all texts, LocText on every Text, language is saved in save.json. The pixel font CatPixel had no Kazakh letters (only Russian), so the agent drew ә ғ қ ң ө ұ ү һ і in the same pixel grid and added them to the font.
2026-12-09  The settings window was too small for the language row, made it taller (900 -> 1100). The language buttons are copies of the reset button, so the copied "AskReset" click had to be removed from them.
2026-12-09  AdMob from OpenUPM with ONLY Google test ids. Banner only in the main menu, interstitial only between levels and at least 180 s apart, rewarded "+1 heart" in the pause menu. The heart is given in the reward callback, not when the ad is closed.
2026-12-09  ObjectPool for crow pebbles. Old Pebble used Destroy(gameObject, lifeTime), which can't be cancelled, so now it counts its life itself and goes back to the pool; an "active" flag stops it from being released twice. PebblePool.usePool can be turned off to see GC Alloc "before" in the Profiler.
2026-12-09  New scripts were not compiled until Assets > Refresh; GitHub Desktop was removed to free disk space, so commits are made in Terminal.

## Playtest (fill in)

Tester 1: ___ tries
Tester 2: ___ tries
Changed after playtest:
- ___: ___ -> ___
- ___: ___ -> ___

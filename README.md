# CS464 Assignment 05 · Muhammad Talha · BSCS23051
**Video (90–180 s):** https://drive.google.com/file/d/11y1o3EpllC44VD-risgKpf5G8zbVXxPW/view?usp=sharing
<p>
<img src="Docs/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-4.png" width="320" alt="Level 4 in its own light">
<img src="Docs/build-framestats.png" width="240" alt="FrameStats on the HUD of a build">
</p>

This is my Assignment 04 game (*Greybox Run*) with a polish pass on top. `LevelLighting` holds one `LevelLook` row per build index and writes the sun, ambient and fog in Awake. The door is `Assets/Prefabs/Door.prefab`, its clips are in `Assets/Animations/`, pickups spin with `PickupSpin`, and `FrameStats` sits on the HUD in a development build.

## The lights

| Level | Mood | Sun · intensity | Ambient | Fog · density | Lamps · range | Lamp mode | Why |
|---|---|---|---|---|---|---|---|
| Menu (0) | a room with the lights on | #FFFFFF · 0.60 | #4A5568 | none | — | — | The menu is only UI, so I kept it flat and neutral. No fog because there's nothing far away to fade. Credits (6) uses the same row. |
| 1 | clear morning | #FFEFD2 · 1.05 | #7389A8 | #A9B8CB · 0.000 | 1 · 6 m | baked | The first level should be easy to read, so it gets the brightest sun and no fog. Warm sun with a cool blue ambient makes the shadows look like outdoor shade. The lamp sits over the goal tower and never moves, so I baked it. |
| 2 | golden hour | #FFB66E · 0.85 | #5E6B88 | #CDB89A · 0.006 | 2 · 6, 4 m | realtime | A low orange sun from the west for late afternoon. The light fog only fades the far end (90% fogged at 253 m). One lamp is on the goal and one is at the spike row halfway, so you see the danger first. I kept them realtime so the player and the hearts pick them up without probes. |
| 3 | night crossing | #4E5E82 · 0.30 | #222A3E | #0F1420 · 0.012 | 1 · 9 m | realtime | Night, so the sun is a dim blue moon at 0.30, the lowest in the game. The orange lamp by the crusher is the only warm thing, so it's where you look. It flickers with Perlin noise, so it has to be realtime. 90% fogged at 126 m. |
| 4 | cold vault | #A9D3F2 · 0.50 | #36506A | #17304A · 0.018 | 1 · 8 m | baked + probes | Cold pale blue light and blue fog (90% at 84 m) for an icy room with a guard in it. The lamp lights the goal stairs and never moves, so I baked it and added 2 layers of light probes, so the player and the guard still get the lamp's colour. |
| 5 | the storm | #C3CBD8 · 0.45 | #4F5869 | #3B4250 · 0.026 | 1 · 12 m | realtime | The last level is the heaviest: grey sun, thick fog (90% at 58 m), so you can't see the whole route. The goal lamp is a bright cyan with the biggest range, so it shows through the fog like a beacon. |

The sun is one Directional Light per level, Mode Realtime with soft shadows, because `LevelIntro` changes its intensity at runtime. It is the only light with shadows in every level (1 of the 3 allowed). The lamps are Point lights with shadows off. Brightest ÷ dimmest sun is 1.05 ÷ 0.30 = 3.5 : 1. Fog is Exponential Squared, and 90% fogged is at 1.517 ÷ density.

## The door

| | Value | Why |
|---|---|---|
| Clips · swing | Door_Open, Door_Close reversed · 0.6 s (36 frames) · 92° | 0.6 s is quick enough that you don't wait at the door, but slow enough to see it swing. 92° clears the doorway fully. |
| The curve | an ease with a small overshoot: 68.7° at 0.15 s, 94.3° at 0.30 s, peak 96.9° at 0.38 s, back to 92° at 0.6 s | Most of the swing happens early, so it feels like a push, and the 4.9° overshoot makes it bounce off its stop instead of stopping dead. The keys are on a Hinge child, not on the root. |
| Close delay · range | 1.5 s · 3 m | 3 m is about two steps, so you press E when you're actually at the door. 1.5 s is long enough to walk through before it closes behind you. |
| Blend · exit time | 0.08 s · at a clip's end only | 0.08 s is short enough that you can't see the blend. Exit time is only on Opening → Open and Closing → Closed, so a clip always finishes. The two transitions on the bool (Closed → Opening, Open → Closing) have no exit time, so they start at once. |
| Animation Events | Door_Open 0.02 s door-open · Door_Close 0.58 s door-shut | The latch clicks on frame 1 as the door starts to move, and the thud plays on frame 35 as the door hits the frame. Both call `DoorClunk.Clunk(string)`, so the sound belongs to the clip and not to the script. |

## The pickup

| Spin · bob | Phase across a row | Pooled | Why |
|---|---|---|---|
| 90° a second · 0.12 m at 1.5 bobs a second | bobPhase 0, 1.1, 2.2 … (radians), 1.1 per coin in order | sparkles pooled, 8 prewarmed | 90°/s is one turn every 4 s, so it reads as a coin without being busy. It uses degrees times `Time.deltaTime`, so it's the same speed at any frame rate. 0.12 m is a small bob so it doesn't look like it's floating away. The 1.1 rad step puts neighbours out of step, so a row moves like a wave. A coin is switched off when you take it, and its sparkle comes from the pool instead of Instantiate. |

## The frame, in a development build

All readings are from a macOS development build, 1920 × 1080, VSync off, Level 3. My `Bench` script loads the level, waits 2 s, then records 600 frames while it moves the player onto a coin every 30 frames (11 pickups). I ran it twice on each build, and the numbers below are both runs.

| Reading | Before | After | Cause |
|---|---|---|---|
| Average frame | 2.11 / 2.10 ms | 2.16 / 2.09 ms | No change. The level is small and the frame is mostly fixed engine cost, so the fix doesn't show up here. |
| Worst frame | 6.96 ms (frame 9) / 7.17 ms (frame 6) | 7.21 ms (frame 7) / 5.87 ms (frame 5) | It's always in the first 10 frames after the level loads, where the first pickup does first-time setup (7,750 B allocated on frame 0). My fix wasn't about that, so it stayed about the same. |
| Batches | 20 SetPass calls | 20 SetPass calls | "Batches Count" reads 0 in a URP build here (I checked with the GPU Resident Drawer on and off), so FrameStats shows "SetPass Calls Count". Static batching on 20–34 props a level with 4 materials (M_Floor, M_Wall, M_Cover, M_Accent) didn't lower it, because the SRP Batcher already groups by shader. |
| GC Allocated In Frame | 185–209 B on a pickup frame, 34 B on a quiet frame (35,481 B over 600 frames) | 99–123 B on a pickup frame, 34 B on a quiet frame (35,201 / 35,167 B over 600 frames) | The score text was a new string on every pickup and the sparkle was Instantiated and Destroyed. Now the HUD uses TMP `SetText` with numbers and the sparkle comes from the pool. |

## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** The sun is Realtime with soft shadows in every level, because my intro script fades it up and a baked sun can't change. That costs a shadow map every frame, which is why it's the only shadowed light. Level 4's lamp is Baked: it costs nothing per frame, but it takes a bake (12.2 s) after every wall change, and it needs light probes or the player and guard wouldn't get its colour.

2. **What my Animator Controller's parameter does, and why the swing is not in the script:** The one bool, Open, only says which way the door should be. True goes Closed → Opening → Open, false goes Open → Closing → Closed. `DoorAnimator.SetOpen` is the only thing that sets it, with the hash made once in a static int. The swing, its ease and the overshoot are keys in the two clips, so I can tune the curve in the Animation window without touching code.

3. **What allocated in my Update, and what the fix was:** None of my Update methods allocate. The garbage was on pickups: the HUD built a new "Coins: x / y" string with interpolation, and the coin did Instantiate and Destroy for its sparkle. Now the text uses TMP `SetText` with numbers, and the sparkle comes from a pool of 8 made at Start. A pickup frame went from about 200 B to about 110 B. The 34 B every frame is there standing still, so I think it's the engine's.

4. **My worst frame before the fix: what it was, what caused it, what it became:** It was 7.17 ms at frame 6, and in one run it spiked to 82 ms at frame 5. It was always in the first ten frames after the level loaded, when the first pickup happens and everything is used for the first time (7,750 B allocated on frame 0). After the fix it was 7.21 ms at frame 7, about the same, because the pool fixed pickup garbage and not that first-time setup.

5. **What I cut, and why (Part D):** I left out a camera fly-over that shows the whole level before you get control. It would look nice in a video, but the point of the intro is that you can move straight away while the sun comes up and the door opens. A fly-over takes control away for a few seconds on every restart, and on Level 5, where you die more, it would get annoying fast.

## Credits

- All sound effects and music (including the new door latch and thud) · me · `Tools/make_audio.py` in this repo, synthesised with numpy · my own
- Liberation Sans (TextMesh Pro's default font) · The Liberation Fonts project · https://github.com/liberationfonts/liberation-fonts · SIL Open Font License 1.1

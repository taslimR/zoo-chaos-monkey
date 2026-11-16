# Audio Slots

All clips below are synthesized at runtime by `AudioManager` (`BuildClips`), so the
project has feedback with zero audio files. Replace a slot by loading a real
`AudioClip` into the same dictionary key; gameplay code only calls `Play(id)`.

| ID | Used for | Placeholder character |
| --- | --- | --- |
| `click` | UI buttons | short square blip, rising |
| `jump` | Monkey jump | sine sweep up, 0.18 s |
| `coin` | Coin pickup | bright sine ding |
| `prank` | Any prank trigger | low square raspberry |
| `chaos` | Chaos gained / combo | triangle rise |
| `splash` | Water, sprinkler, bucket | filtered noise burst |
| `slip` | Banana peel, cart tip | descending sine slide |
| `scream` | Snake/sign scares | triangle wobble |
| `whoopee` | Whoopee cushion | low sawtooth honk |
| `pop` | Balloon pop | short noise crack |
| `win` | Level complete | 4-note major arpeggio |
| `lose` | Level failed | 4-note descending arpeggio |
| `monkey` | Character jingle | 3-note chirp |
| `music` | Looping background bed | procedural pad/arpeggio loop |

## Future slot requirements

- Music: a single seamless loop, ≤ 60 s, mono or stereo, 44.1 kHz.
- SFX: mono, 22.05–44.1 kHz, ≤ 1 s except win/lose stingers.
- Keep total audio memory small for 3 GB Android devices; prefer ADPCM/compressed
  in the final build and set long clips to Streaming.
- No copyrighted recordings: document each final file's source and license in
  `ASSET_LICENSES.md`.

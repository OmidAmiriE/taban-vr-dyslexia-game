# Taban VR: a serious game for children with dyslexia

> **Built from December 2022 to December 2024.** Uploaded to GitHub in December 2026. The scripts are unchanged; only the documentation is new. [Original file dates](docs/FILE_DATES.md)
>
> **I wrote the code by hand, without AI tools.** Borrowed pieces are credited in [THIRD_PARTY.md](THIRD_PARTY.md).

A virtual reality game, built in Unity, in which children practise phonological awareness in Persian with an avatar of **Taban**, a social robot made for children with dyslexia. It has 15 exercises.

![Four of the exercises: initial phoneme search, phoneme combination, phoneme blending and phoneme substitution](docs/images/scenarios.png)

**[Watch the demo](https://www.youtube.com/watch?v=Zm26qYt6ags)** · **[Read the paper](https://doi.org/10.1007/978-981-99-8715-3_14)** · **[Portfolio](https://amiribros.com/omid)**

## About

I designed and developed the game during my undergraduate studies at Sharif University of Technology, as part of the Taban robot research at the Social and Cognitive Robotics Laboratory. The paper describing it was published at the International Conference on Social Robotics (ICSR 2023). The study tested the game with 19 children, six of whom had dyslexia.

In each exercise, Taban gives spoken instructions and reacts to the child's answers. The child responds by moving, sorting and cutting objects and words in 3D. Exercises include:

- sorting objects by the sound their name starts with
- cutting a sound off a word, or swapping it, to make a new word
- blending sounds and syllables into words
- grouping words by their number of sounds or syllables

Two parts made for the project are also here:

- **Persian word list** (`Assets/Resources/words/words.json`): 1,000 words with their phonemes and syllables, most with an English translation. Our team put it together. The current levels don't load it; the code that read it is commented out.
- **Taban's voice** (`Assets/Taban_Demo_VR`, `Assets/Scenes/Voices`): recorded by our research team and pitch-shifted.

## Timeline

| Date | Milestone |
| --- | --- |
| Dec 2022 | First VR test scripts |
| Feb – Mar 2023 | Core mechanics: spawning objects, cutting words, checking answers, logging |
| Apr 2023 | Main desk version of the game started |
| Jul – Oct 2023 | Animated Taban avatar and special levels |
| Dec 2023 | [Paper published](https://doi.org/10.1007/978-981-99-8715-3_14) |
| May – Dec 2024 | Second version of the special level, last edits |

## Scenes

The project grew through several versions, and most of them are kept here.

| Scene (`Assets/Scenes`) | What it is |
| --- | --- |
| `MainHub` | Start menu and level selection |
| `Prototypes_DeskVer` | The main game, seated at a desk |
| `Animation Demo`, `Animation Demo 1` | Special levels with the animated Taban avatar |
| `Prototypes` | Earlier version of the exercises |
| `SampleScene`, `DrawProt`, `VR_ED_TEST`, `Animation_KILLAAA`, `YEEEHAA/YEEHAAH`, `New Scene`, `New Scene 1` | Tests and experiments |

## Main scripts

| Script (`Assets/Scripts`) | Started | Role |
| --- | --- | --- |
| `Prototype Scripts/LevelSelector.cs` | Mar 2023 | Runs the 15 levels and checks the answers |
| `Prototype Scripts/CuttableWord.cs` | Feb 2023 | Words that can be cut apart |
| `TabanBehaviourScript.cs`, `TabanBehaviourScript1.cs` | Jul 2023, May 2024 | Taban's behaviour in the special levels |
| `BasketScript.cs`, `ItemScript.cs`, `ObjectScript.cs`, `MagnetScript.cs` | Feb – Apr 2023 | Objects the player handles |
| `Logger.cs` | Mar 2023 | Records game events and head and hand movement for later analysis |

## Opening the project

Made with **Unity 2022.3.11f1**, XR Interaction Toolkit 2.5.1 and OpenXR.

This repository holds the code, scenes, prefabs, animations and audio. **The Taban robot model, downloaded 3D models, Asset Store packs, fonts and large videos are not included**, so scenes open with missing models and materials. [THIRD_PARTY.md](THIRD_PARTY.md) lists what was used.

Keyboard controls in the Game window:

| Key | Action |
| --- | --- |
| `R` | Restart the level |
| `M` | Back to the menu |
| `←` / `→` | Previous / next level |
| `I` | Jump to the level set in `Lvl Select` |
| Keypad `+` / `-` | Turn logging on / off |

To play with a mouse and keyboard instead of a headset, turn on `Test Mode` on the `LevelSpawner` object.

## Citation

```bibtex
@inproceedings{amiri2023taban,
  author    = {Amiri, O. and Shahab, M. and Mohebati, M. M. and Miryazdi, S. A. and Amiri, H. and Meghdari, A. and Alemi, M. and Pouretemad, H. R. and Taheri, A.},
  title     = {Virtual Reality Serious Game with the {TABAN} Robot Avatar for Educational Rehabilitation of Dyslexic Children},
  booktitle = {Social Robotics (ICSR 2023)},
  pages     = {161--170},
  year      = {2023},
  publisher = {Springer},
  doi       = {10.1007/978-981-99-8715-3_14}
}
```

Related project: [VR for teaching mechanical and marine engineering](https://github.com/OmidAmiriE/vr-engineering-education), my BSc thesis, which grew out of this work.

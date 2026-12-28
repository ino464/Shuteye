# Shuteye
A personal project game :)

Shuteye is a turn based, high stakes game with a narrative aspect :

## Game Ruling

Each games begin with a "Complementary Bullet". In this phase, the player can load a bullet into a chamber of their choice.

Each round begins with a dice roll. In this phase, the "Active Chamber" is chosen.

In the action phase, the player can:

- Spend resource points to use various power cards.

Additionally, the action phase ends when both players choose between (or the time runs out): 
- Fold, providing them with another bullet to a chamber of their choice, and an additional resource point.
- Hit, which allows them to attack the other player; only legal if they have a bullet in the "Active Chamber". Hitting uses the bullet in the active chamber. The player loses this bullet. 
- Stand, which allows them to completely negate a hit.




## Scene Management

This game uses seperate duel scenes for each fight and a singular empty story scene for all VN content.

- **Win:** move to the next part and load `Story`.
- **Loss:** show retry or main menu. Progress doesn't change.


**Story chapters are data.** Each chapter is a `ChapterData` ScriptableObject with its dialogue, speakers and art. Don't make a new scene for a chapter.


**Duel scenes share their parts.** The table, gun, dice, cards, duel UI and duel logic are prefabs used in every duel scene. Make shared changes in the prefab, not in one scene. Each duel scene only sets what's unique to its boss: art, health, starting cards, AI, music and special rules.

**Order:** `GameProgression` is an ordered list of parts. Each part has a chapter and an optional duel scene name.

**Scripts**

- `GameSession`: remembers `currentPart` and the last duel result between scenes. It resets when Play starts.
- `SceneFlow`: the only script that loads scenes. Other scripts call it instead of using `SceneManager` directly.

Health, bullets, cards and round number belong to the duel and reset every fight.


**Folders**

- `Assets/Scenes`: `MainMenu` and `Story`
- `Assets/Scenes/Duels`: `Duel_Template` and the INDIVIDUAL Duel scenes
- `Assets/Prefabs/Duel`: shared duel parts
- `Assets/Scripts/Core`, `Assets/Scripts/Story`, `Assets/Scripts/Duel`: code
- `Assets/Data`: chapters and the progression list




## Conventions

Commits: 

 <type>: <subject> (Max 50 chars)

Branches: 

<issue #>-<type>/<summary>


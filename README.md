# Quest Glow

Puts a light round the quests that matter in your quest list, so you can see what's worth doing without opening every one. The colour tells you why it's lit.

- White: you pinned it
- Red: lock-out. Start or finish its rival quest and you can't do this one anymore
- Teal: you can work on it on the map you're in (only shows in raid)
- Purple: event quest, like Halloween or Scourge
- Gold: needed for Kappa
- Blue: needed for Lightkeeper
- Green: added by a mod

Some quests are more than one of these, so they get a light for each. It stops at three by default, and if there's more than that it goes by the order above.

On SPT 4.1 you only get red, gold and blue. The other colours are 5.0 only.

![Tasks screen with Quest Glow](imageExamples/tasks.webp)

*Character > Tasks. The two at the top are pinned. The "Modded Test" quests are ones I made to test the green light.*

![Tasks screen in a Factory raid](imageExamples/tasks-in-raid.webp)

*In a Factory raid. Scout is teal because it's on Factory.*

It works at the traders and on Character > Tasks, in raid too. All it does is draw the lights, your quests don't change.

## Pinning quests

Pin a quest on Character > Tasks and it'll be white there and at the trader. It's the game's own pin, to the left of the trader's picture.

![Pinned quest at Prapor](imageExamples/trader.webp)

## Why is there less gold than on 4.1?

Tarkov 1.1 changed the Collector. It used to need nearly every quest, now it's only four quest lines: Chemical, The Tarkov Shooter, Sew it Good and Shooter Born in Heaven.

You also need level 40, loyalty level 4 with every trader and 3 rep with Fence. Those aren't quests, so there's nothing to light up for them.

## Install

There's a version for SPT 4.1 and one for 5.0, so grab the one that matches yours.

Extract the zip into your SPT folder. The client part goes in `BepInEx\plugins\QuestGlow` and the server part in `SPT_Runtime\user\mods\QuestGlow`. To remove it, delete both folders.

The server part reads the quests from your server, so if a mod adds or changes quests it picks that up. You can run it without, but then it uses a built-in list, nothing gets a green light and teal misses some quests that are on more than one map.

It works with Fika on 4.1, I haven't tested it on 5.0 yet. Don't put the client part on the headless.

## Settings

Press F12 in game and look for Fums-QuestGlow. You can turn off any colour you don't want, and pick your own. On 5.0 you can also change how many lights a quest can have (1 to 4). Speed, length, thickness and glow are in there too. You don't need to restart.

On 5.0 the colours are hex codes like `#FFC740`. Add two more digits if you want it see-through (`#FFC740CC`).

## Issues

Post in my thread "fums mods" in mods-development on the SPT Pub Discord ([link](https://discord.com/channels/875684761291599922/1562201063535415536)), or on [GitHub](https://github.com/MrFums/QuestGlow/issues).

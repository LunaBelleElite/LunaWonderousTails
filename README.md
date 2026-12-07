# Luna Wondrous Tails

**Know whether to shuffle your Wondrous Tails book, and which duties fill the empty slots, without leaving the book window.**

This is a Dalamud plugin for FFXIV. It reads your book from the running game, so there is nothing to type in. Next to the game's own 1, 2 and 3 line reward tiers it draws small red pills showing how much a shuffle would change your chance of reaching each one, in points. A plus sign means a shuffle helps and a minus sign means it hurts. A verdict pill above the 1 Line row says whether to shuffle or keep what you have. When a shuffle isn't possible, the pills show your current odds instead and the verdict pill says why.

A window docked beside the book follows it and shows one card per open slot, listing the duties you have already unlocked that can fill it. Hover a duty tile on the book's left page and a tooltip lists the same duties. Bare `/lwt` toggles the docked window.

It only reads the game and draws on screen. It never writes to the game, clicks anything for you or needs an account.

## Installation

1. Open Dalamud settings with `/xlsettings` and go to the Experimental tab. Under "Custom Plugin Repositories", paste this address:

   `https://raw.githubusercontent.com/LunaBelleElite/LunaPlugins/main/repo.json`

   This one address carries all of my FFXIV plugins, so you only need to add it once.

2. Enable the new entry and save.
3. Open the plugin installer with `/xlplugins`, search for Luna Wondrous Tails and install it.
4. Open your Wondrous Tails book. The pills appear beside the reward tiers, and the docked window opens next to the book.

If the plugin doesn't show up straight away, wait a few minutes and reopen the installer. GitHub can serve an older copy of the address for a short while after a release.

## Something not working right?

[Open an issue](https://github.com/LunaBelleElite/LunaWonderousTails/issues) and tell me what happened.

Would rather talk it through? Come find me on the [LunaPrograms Discord](https://discord.gg/64Gg9qdgsT). The FF14 Plugins section has a support channel for how-do-I questions and a bug-reports channel for things that are actually broken. The luna-wondrous-tails channel is for chatting about this plugin.

## Licence

Licensed under the GNU AGPL, version 3 or later.

# FullyArmed
[Steam 工作坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3619499820)

[English](README.md) | [中文](README.zh.md)

---

Your enemies will always wear equipment and fill their equipment slots with various items (excluding primary, secondary, and melee weapons).

Whether an item is added depends on whether the player has equipment equipped in the corresponding slot.

The rarity of added items will be adjusted according to the rarity of the player's item in the corresponding slot.

The drop chance for added items will decrease as rarity increases.

This does not affect naturally spawned items.

Slots for items that do not drop will remain empty in the loot.

At the same time, their primary and melee weapons will be filled with various attachments (attachment rarity is less than or equal to weapon/knife rarity + 2).


When [ModSetting](https://steamcommunity.com/sharedfiles/filedetails/?id=3595729494) is enabled, you can customize whether NPCs additionally receive items for specific body parts.

---

The item descriptions in the [ModSetting](https://steamcommunity.com/sharedfiles/filedetails/?id=3595729494) are as follows:

`Armor, Helmet & Backpack` : Add body armor, helmets, and backpacks to NPCs

`Face mask& headset` : Add masks and headsets to NPCs

`Totem` : Add totems to NPCs

`Enable "Special" tag weapon` : Items with the "special" tag will not be added to NPCs' equipment slots, for example the Four Horsemen armor, weapon enhancement modules, etc.

`MOD extra slots` : Will not add items to slots outside the default equipment slots, for example slots added by [Duckov Cash Slot](https://steamcommunity.com/sharedfiles/filedetails/?id=3591582567)

`Weapon Accessory` : Add attachments to NPC firearms

`Melee Gem` : Add gems to NPC melee weapons

`Weapon quality limit` : NPCs will not receive items above the quality cap

`Apply items from other mods` : NPCs will not receive items from other mods

`character` : Configure settings for specific NPCs. When `Use default` is selected, the settings from `Use default` will be applied.
* Some characters may not appear immediately but will show up in the selection list after the first load.

---

The drop rates for body armor, helmets, and backpacks are:

| Quality | Probability |
| ---- | ------ |
| 1    | 50%    |
| 2    | 30%    |
| 3    | 15%    |
| 4    | 10%    |
| 5    | 3%     |
| 6    | 0.01%  |
| 7    | 0.001% |

These can also be modified in `FullyArmed/prop_arm.json`

The drop rates for masks and headphones are:

| Quality | Probability |
| ---- | ------ |
| 1    | 2%    |
| 2    | 1%    |
| 3    | 0.8%  |
| 4    | 0.5%  |
| 5    | 0.1%  |
| 6    | 0.01% |
| 7    | 0.001% |

These can also be modified in `FullyArmed/prop_head.json`

The drop rates for totems are:

| Quality | Probability |
| ---- | ------ |
| 1    | 10%    |
| 2    | 5%     |
| 3    | 1%     |
| 4    | 0.5%   |
| 5    | 0.1%   |
| 6    | 0.01%  |
| 7    | 0.001% |

These can also be modified in `FullyArmed/prop_other.json`

The above files will be automatically created the first time the mod is activated.

---

Drop rates for weapon attachments:

Quality ≤ 2: 50%
Quality = 3: 20%
Quality ≥ 4: 1%
At the same time, adjust the drop rates according to the attachment prices so that their expected value is 20 currency units.

Drop rates for melee gems:

Peace Star: 0% (go find it in the arcade)
Quality ≤ 5: 50%
Quality ≥ 6: 1%
At the same time, adjust the drop rates according to the gem prices so that their expected value is 500 currency units.
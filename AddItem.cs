using Cysharp.Threading.Tasks;
using Duckov.Utilities;
using HarmonyLib;
using ItemStatsSystem;
using ItemStatsSystem.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static ItemStatsSystem.ItemAssetsCollection;

namespace FullyArmed
{
    [HarmonyPatch(typeof(CharacterRandomPreset), "AddBullet")]
    class Patch_Character
    {
        static LazyTrigger reloadTrigger = new LazyTrigger(.5);
        static CharacterMainControl player;

        internal static LazyTrigger logTrigger = new LazyTrigger(5);
        internal static int character_count = 0;
        internal static int item_count = 0;
        internal static int can_drop_weapon_count = 0;
        internal static int can_drop_armor_count = 0;
        internal static int can_drop_helmat_count = 0;
        internal static int can_drop_mask_count = 0;
        internal static int can_drop_backpack_count = 0;
        internal static int can_drop_headset_count = 0;
        internal static int can_drop_totem_count = 0;
        internal static int can_drop_accessory_count = 0;

        public static int meleeWeaponHash = "MeleeWeapon".GetHashCode();
        public static int primWeaponHash = "PrimaryWeapon".GetHashCode();
        public static int secWeaponHash = "SecondaryWeapon".GetHashCode();
        public static int armorHash = "Armor".GetHashCode();
        public static int helmatHash = "Helmat".GetHashCode();
        public static int faceMaskHash = "FaceMask".GetHashCode();
        public static int backpackHash = "Backpack".GetHashCode();
        public static int headsetHash = "Headset".GetHashCode();
        public static int Totem1Hash = "Totem1".GetHashCode();
        public static int Totem2Hash = "Totem2".GetHashCode();

        public static Tag tag1 = GameplayDataSettings.Tags.DestroyOnLootBox;

        public static double[] prop_arm = { 0, .5, .3, .15, .10, .03, .0001, .00001 };
        public static double[] prop_head = { 0, .02, .01, .008, .005, .001, .0001, .00001 };
        public static double[] prop_other = { 0, .1, .05, .01, .005, .001, .0001, .00001 };
        internal static Setting setting
        {
            get
            {
                return ModBehaviour.Instance.setting;
            }
        }

        static void Log(string s) => ModBehaviour.Instance.Log(s);

        static void Prefix(CharacterRandomPreset __instance, CharacterMainControl character)
        {
            if (!LevelConfig.IsRaidMap)
                return;

            FullyArmed(__instance, character).Forget();
        }

        static async UniTaskVoid FullyArmed(CharacterRandomPreset preset, CharacterMainControl character)
        {
            await UniTask.NextFrame();

            if (character == null)
            {
                ModBehaviour.Instance.Log($"[Error] character is null");
                return;
            }

            if (!LevelManager.Instance)
                await UniTask.WaitUntil(() => LevelManager.Instance);

            if (!LevelManager.Instance)
            {
                ModBehaviour.Instance.Log($"[Error] LevelManager.Instance don't init");
                return;
            }

            if (!player || reloadTrigger.Check()){
                player = LevelManager.Instance.MainCharacter;
                reloadTrigger.Trigger();
            }

            if (character == LevelManager.Instance.MainCharacter || character == LevelManager.Instance.PetCharacter)
                return;

            logTrigger.Trigger();
            ++character_count;

            string item_source = $"{preset.Name}({ModBehaviour._name})";

            await AddWeapons(character, item_source);

            string characterType = character.characterPreset.nameKey;
            bool applyAccessory = setting.isApply("Accessory", characterType);
            bool applyGem = setting.isApply("Gem", characterType);

            if (applyAccessory)
                await FillGunSlot(character.PrimWeaponSlot().Content, item_source);

            if (applyGem)
                await FillMeleeSlot(character.MeleeWeaponSlot().Content, item_source);
        }

        static async Task AddWeapons(CharacterMainControl character, string item_source)
        {
            double prop_reduce = 1;
            int count = 0;

            if (!character.CharacterItem || !character.CharacterItem.Slots)
                return;

            string characterType = character.characterPreset.nameKey;
            bool applyWeapon = setting.isApply("Weapon", characterType);
            bool applyFace = setting.isApply("Face", characterType);
            bool applyTotem = setting.isApply("Totem", characterType);
            bool applyOthers = setting.isApply("Others", characterType);
            bool applySpecial = setting.isApply("Special", characterType);

            List<string> list = new List<string>();
            SlotCollection slots = character.CharacterItem.Slots;
            foreach (Slot slot in slots)
            {
                if (slot == null || slot.Content != null || slot.requireTags.Count == 0 || slot.Key == "Cash")
                    continue;

                int keyID = slot.Key.GetHashCode();
                if (keyID == primWeaponHash || keyID == secWeaponHash || keyID == meleeWeaponHash)
                    continue;

                Slot player_slot = player.CharacterItem.Slots.GetSlot(keyID);

                List<Tag> requireTags = new List<Tag>(slot.requireTags);
                List<Tag> excludeTags = new List<Tag>(slot.excludeTags);
                int minQuality;
                int maxQuality;

                if (player_slot.Content == null)
                    continue;

                if (keyID == armorHash || keyID == helmatHash || keyID == backpackHash)
                {
                    if (!applyWeapon)
                        continue;

                    maxQuality = player_slot.Content.Quality + 1;
                    if (maxQuality == 10)
                        maxQuality = 2;

                    maxQuality = Math.Min(maxQuality, setting.Quality(characterType));
                    minQuality = maxQuality - 2;

                    if (!applySpecial)
                        excludeTags.Add(GameplayDataSettings.Tags.Special);
                }
                else if (keyID == Totem1Hash || keyID == Totem2Hash)
                {
                    if (!applyTotem)
                        continue;

                    minQuality = 0;
                    maxQuality = player_slot.Content.Quality;
                }
                else if (keyID == faceMaskHash || keyID == headsetHash)
                {
                    if (!applyFace)
                        continue;

                    minQuality = 0;
                    maxQuality = Math.Max(1, player_slot.Content.Quality - 1);
                }
                else
                {
                    if (!applyOthers)
                        continue;

                    minQuality = 0;
                    maxQuality = Math.Max(1, player_slot.Content.Quality - 1);
                }


                Item item = await GetRandom(requireTags.ToArray(), excludeTags.ToArray(), minQuality, maxQuality, applySpecial);
                if (item == null)
                {
                    //ModBehaviour.Instance.Log($"未找到符合條件的{slot.Key}"); 
                    continue;
                }

                list.Add(item.DisplayName);

                bool flag = slot.Plug(item, out Item res);
                if (!flag || res != null)
                {
                    if (flag)
                    {
                        ModBehaviour.Instance.Log($"[Unexpected] {slot.Key}槽位試圖插入({item?.DisplayName})但存在其他物品({res?.DisplayName})");
                        slot.Plug(res, out _);
                    }
                    else if (keyID == Totem2Hash)
                    {
                        ModBehaviour.Instance.Log($"{slot.Key}槽位試圖插入({item?.DisplayName})失敗，可能是多個重複圖騰");
                    }
                    else
                    {
                        ModBehaviour.Instance.Log($"[Unexpected] {slot.Key}槽位試圖插入({item?.DisplayName})失敗");
                    }

                    item.DestroyTree();

                    await UniTask.NextFrame();
                    continue;
                }
                ++item_count;

                int quality = item.Quality;

                var random = global::UnityEngine.Random.Range(0f, 1f);
                double prop;
                if (quality <= 0 || quality > 7)
                    prop = 0;
                else if (keyID == armorHash || keyID == helmatHash || keyID == backpackHash)
                    prop = prop_arm[quality];
                else if (keyID == headsetHash || keyID == faceMaskHash)
                    prop = prop_head[quality];
                else
                    prop = prop_other[quality];

                if (quality <= 0 || quality > 7 ||
                    item.Tags.Contains("Special") ||
                    item.Tags.Contains("Quest") ||
                    item.DisplayName.StartsWith("*Item_") ||
                    item.DisplayNameRaw.Contains("_Template") ||
                    random >= prop * prop_reduce)
                {
                    item.Tags.Add(tag1);

                    //ModBehaviour.Instance.Log($"[掉落銷毀道具] {item.DisplayName}({item.DisplayNameRaw})(稀有度 {quality}): Tags:[{string.Join(",", item.Tags.Select(tag => tag.name))}]");
                }
                else
                {
                    prop_reduce *= prop;
                    ++can_drop_weapon_count;

                    if (keyID == armorHash)
                        ++can_drop_armor_count;
                    else if (keyID == helmatHash)
                        ++can_drop_helmat_count;
                    else if (keyID == faceMaskHash)
                        ++can_drop_mask_count;
                    else if (keyID == backpackHash)
                        ++can_drop_backpack_count;
                    else if (keyID == headsetHash)
                        ++can_drop_headset_count;
                    else if (keyID == Totem1Hash || keyID == Totem2Hash)
                        ++can_drop_totem_count;
                    //ModBehaviour.Instance.Log($"[可掉落道具] {item.DisplayName}({item.DisplayNameRaw})(稀有度 {quality}): Tags:[{string.Join(",", item.Tags.Select(tag => tag.name))}]");

                    item.FromInfoKey = item_source;
                }

                ++count;
                await UniTask.NextFrame();
            }

            if (list.Count != 0)
                Log($"為 {character.characterPreset.DisplayName} 添加了 {string.Join(", ", list)}");
        }

        static async Task FillGunSlot(Item gun, string item_source)
        {
            if (!gun)
                return;

            int maxQuality = gun.Quality + 2;
            foreach (Slot slot in gun.Slots)
            {

                if (slot == null || slot.Content != null || slot.requireTags.Count == 0)
                    continue;

                Item item = await GetRandom(slot.requireTags.ToArray(), slot.excludeTags.ToArray(), 1, maxQuality);
                if (item == null)
                    continue;

                bool is_plug = slot.Plug(item, out Item res);
                if (!is_plug || res)
                {
                    if (res)
                        slot.Plug(res, out _);

                    item.DestroyTree();
                    await UniTask.NextFrame();
                    continue;
                }

                ++item_count;

                double random = global::UnityEngine.Random.Range(0f, 1f);
                int value = item.GetTotalRawValue();

                if (!item.Tags.Contains("Accessory") ||
                    item.DisplayName.StartsWith("*Item_") ||
                    item.Quality > 7 ||
                    (item.Quality == 3 && random >= .2) ||
                    (item.Quality >= 4 && random >= .01) ||
                    (value > 100 && random >= 20f / value))
                {
                    item.Tags.Add(tag1);
                    item.onItemTreeChanged += Item_onItemTreeChanged;
                }
                else
                {
                    ++can_drop_accessory_count;
                    item.FromInfoKey = item_source;
                }

                await UniTask.NextFrame();
            }
        }
        static async Task FillMeleeSlot(Item melee, string item_source)
        {
            if (!melee)
                return;

            foreach (Slot slot in melee.Slots)
            {

                if (slot == null || slot.Content != null || slot.requireTags.Count == 0)
                    continue;

                Item item = await GetRandom(slot.requireTags.ToArray(), slot.excludeTags.ToArray(), 1, 6);
                if (item == null)
                    continue;

                bool is_plug = slot.Plug(item, out Item res);
                if (!is_plug || res)
                {
                    if (res)
                        slot.Plug(res, out _);

                    item.DestroyTree();
                    await UniTask.NextFrame();
                    continue;
                }

                ++item_count;

                double random = global::UnityEngine.Random.Range(0f, 1f);
                int value = item.GetTotalRawValue();
                if (!item.Tags.Contains("Gem") ||
                    item.DisplayName.StartsWith("*Item_") ||
                    item.Quality > 7 ||
                    item.TypeID == 1182 ||
                    (item.TypeID == 1253 && random >= 0.01) ||
                    (item.Quality >= 6 && random >= .01) ||
                    (value > 100 && random >= 500f / value))
                {
                    item.Tags.Add(tag1);
                    item.onItemTreeChanged += Item_onItemTreeChanged;
                }
                else
                {
                    ++can_drop_accessory_count;
                    item.FromInfoKey = item_source;
                }

                await UniTask.NextFrame();
            }
        }

        private static void Item_onItemTreeChanged(Item item)
        {
            if (ItemTreeExtensions.GetRoot(item).TypeID == 0)
                return;

            item.onItemTreeChanged -= Item_onItemTreeChanged;
            item.DestroyTree();
        }

        static async UniTask<Item> GetRandom(Tag[] requireTags, Tag[] excludeTags, int minQuality, int maxQuality, bool applySpecial = true)
        {
            bool applyModItem = setting.isApply("ModItem");

            ItemFilter filter = new ItemFilter
            {
                requireTags = requireTags,
                excludeTags = excludeTags,
                minQuality = minQuality,
                maxQuality = maxQuality
            };

            int[] array = applyModItem ? ItemAssetsCollection.Search(filter) : GetAllTypeIds(filter);

            if (!applySpecial)
            {
                int pos = 0;

                for (int i = 0; i < array.Length; ++i)
                {
                    int typeID = array[i];
                    if (typeID == 841 || typeID == 891)
                        continue;

                    array[pos++] = typeID;
                }

                if (array.Length == 0)
                    return null;

                if (array.Length != pos)
                    Array.Resize(ref array, pos);
            }

            if (array.Length == 0)
                return null;

            return await ItemAssetsCollection.InstantiateAsync(array.GetRandom<int>());
        }

        private static Dictionary<int, int[]> cachedSearchResults = new Dictionary<int, int[]>();
        static int[] GetAllTypeIds(ItemFilter filter)
        {
            if (cachedSearchResults.TryGetValue(filter.GetHashCode(), out var value))
                return value;

            IEnumerable<int> collection = from e in Instance.entries.FindAll(delegate (Entry entry){
                ItemMetaData metaData = entry.metaData;
                return EvaluateFilter(metaData, filter);
            }) select e.typeID;

            return cachedSearchResults[filter.GetHashCode()] = collection.ToArray();

            bool EvaluateFilter(ItemMetaData meta, ItemFilter itemFilter)
            {
                if (meta.quality < itemFilter.minQuality || meta.quality > itemFilter.maxQuality)
                {
                    return false;
                }

                if (itemFilter.requireTags != null)
                {
                    Tag[] requireTags = itemFilter.requireTags;
                    foreach (Tag requiredTag in requireTags)
                    {
                        if (!(requiredTag == null) && !meta.tags.Any((Tag tag) => tag != null && tag.Hash == requiredTag.Hash))
                        {
                            return false;
                        }
                    }
                }

                if (itemFilter.excludeTags != null)
                {
                    Tag[] requireTags = itemFilter.excludeTags;
                    foreach (Tag excludeTag in requireTags)
                    {
                        if (!(excludeTag == null) && meta.tags.Any((Tag tag) => tag != null && tag.Hash == excludeTag.Hash))
                        {
                            return false;
                        }
                    }
                }

                return true;
            }
        }

        internal static string CalcCount()
        {
            string _log = $"獲取{character_count}個NPC，生成了{item_count}件道具，可掉落裝備{can_drop_weapon_count}件，可掉落配件{can_drop_accessory_count}件，其中{can_drop_armor_count}個護甲，{can_drop_helmat_count}個頭盔，{can_drop_mask_count}個面部，{can_drop_backpack_count}個背包，{can_drop_headset_count}個耳機，{can_drop_totem_count}個圖騰";
            character_count = 0;
            item_count = 0;
            can_drop_weapon_count = 0;
            can_drop_armor_count = 0;
            can_drop_helmat_count = 0;
            can_drop_mask_count = 0;
            can_drop_backpack_count = 0;
            can_drop_headset_count = 0;
            can_drop_totem_count = 0;
            can_drop_accessory_count = 0;

            return _log;
        }
    }
}

using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Triggers;
using Duckov.Utilities;
using Newtonsoft.Json;
using SodaCraft.Localizations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
using static UnityEngine.Rendering.DebugUI;
using static UnityEngine.Rendering.Universal.TemporalAA;

namespace FullyArmed
{
    internal class Setting
    {
        internal static readonly int setting_version = 1;

        private static string _dirPath = "";
        private LazyTrigger lazySave = new LazyTrigger(3f);
        private bool saving = false;

        internal Dictionary<string, int> allStats;
        internal Dictionary<string, string> characterKeys;
        internal Dictionary<string, string> dynamicCharacterName;

        private string curCharacterID = "Cname_Scav";

        internal bool inited = false;

        private string text_use_global => LocalizationConfigs.Text_Use_Global;
        private string text_enable => LocalizationConfigs.Text_Enable;
        private string text_disable => LocalizationConfigs.Text_Disable;
        private const string global_text = "_Global";
        private const string version_text = "_Version";
        private const string mod_character_text = "MOD character";
        private const int all_default = 0b0000010101010101010;

        static void Log(string s) => ModBehaviour.Instance.Log(s);

        public Setting()
        {
            allStats = new Dictionary<string, int>();
            characterKeys = new Dictionary<string, string>();
            dynamicCharacterName = new Dictionary<string, string>();

            var usedBits = new HashSet<int>();
            foreach (var (offset, length) in Bits.Values)
            {
                for (int i = 0; i < length; i++)
                {
                    int bit = offset + i;
                    if (!usedBits.Add(bit))
                        throw new Exception($"Bit overlap at {bit}");
                }
            }

            globalStats = new List<string> {
                text_enable,
                text_disable,
            };

            stats = new List<string> {
                text_enable,
                text_disable,
                text_use_global
            };

            GlobalQualityList = new List<string> {
                "999", "0", "1", "2", "3", "4", "5", "6", "7"
            };

            QualityList = new List<string> {
                text_use_global, "0", "1", "2", "3", "4", "5", "6", "7", "999"
            };
        }
        public void Init()
        {
            if (!inited)
            {

                try
                {
                    var table = GameplayDataSettings.CharacterRandomPresetData.presets;

                    foreach (var entry in table)
                    {
                        if (string.IsNullOrEmpty(entry.nameKey))
                            continue;

                        allStats[entry.nameKey] = all_default;
                    }
                }
                catch (Exception ex)
                {
                    Log($"獲取CharacterRandomPreset失敗 {ex.Message}");
                }

                allStats[version_text] = setting_version;
                allStats[global_text] = 0;
                allStats[mod_character_text] = 0;

                SetStat("Cname_LabTestObjective", configType.Weapon, 1, false);
                SetStat("Cname_LabTestObjective", configType.Face, 1, false);
                SetStat("Cname_LabTestObjective", configType.Others, 1, false);

                dynamicCharacterName[mod_character_text] = "其他 MOD 角色";

                inited = true;
                Log("設定初始化");
            }

            try
            {
                foreach( var kv in LoadDictionary<string>("names.json") )
                    dynamicCharacterName[kv.Key] = kv.Value;
                Log($"讀取names.json完成");

                var _jsonStats = LoadDictionary<int>("stats.json");
                if (_jsonStats == null || !_jsonStats.ContainsKey(version_text) || _jsonStats[version_text] != setting_version)
                {
                    Log("[Config] Detected no or invalid save, discarded.");

                    _jsonStats = new Dictionary<string, int>();
                }

                if (_jsonStats != null && _jsonStats.Count > 0)
                {
                    foreach (var kv in _jsonStats)
                        allStats[kv.Key] = kv.Value;

                    Log($"讀取stats.json成功");
                }
                else{
                    Log($"未找到stats.json或設定已損壞");
                }

                if (!ModSettingAPI.HasConfig())
                {
                    Log("讀取ModSetting設定失敗");
                    return;
                }
            }
            catch (Exception e)
            {
                Log($"[Error] 讀取設定 {e.Message}");
                if (e.InnerException != null)
                {
                    Log($"[Inner] {e.InnerException.Message}");
                    Log($"[InnerStack] {e.InnerException.StackTrace}");
                }
            }
        }
        private static string dirPath
        {
            get
            {
                if (_dirPath == null || _dirPath.Length == 0)
                    _dirPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

                return _dirPath;
            }
        }

        private static bool SaveDictionary<T>(string fileName, Dictionary<string, T> dict)
        {
            string filePath = Path.Combine( dirPath, fileName );
            try
            {
                string dir = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                string json = JsonConvert.SerializeObject(dict, Formatting.Indented);
                File.WriteAllText(filePath, json);

                return true;
            }
            catch (Exception ex)
            {
                Log($"[Error][JsonDictIO] SaveDictionary 失敗: {ex.Message}");
                return false;
            }
        }
        private static Dictionary<string, T> LoadDictionary<T>(string fileName)
        {
            string filePath = Path.Combine( dirPath, fileName );
            try
            {
                if (!File.Exists(filePath))
                    return new Dictionary<string, T>();

                string json = File.ReadAllText(filePath);
                var stats = JsonConvert.DeserializeObject<Dictionary<string, T>>(json);

                if (stats == null ){
                    Log("[Config] Detected no or invalid save, discarded.");

                    return new Dictionary<string, T>();
                }

                return stats;
            }
            catch (Exception ex)
            {
                Log($"[Error][JsonDictIO] LoadDictionary 失敗: {ex.Message}");
                return new Dictionary<string, T>();
            }
        }
        private async UniTask LazySave( bool save_name = false )
        {
            saving = true;

            while (!lazySave.Check())
                await UniTask.NextFrame();

            try
            {
                SaveDictionary<int>("stats.json", allStats);
                Log($"stats.json Save Success");

                if( save_name ){
                    SaveDictionary<string>("names.json", dynamicCharacterName);
                    Log($"names.json Save Success");

                    Log("嘗試清除 UI");
                    ModSettingAPI.Clear();
                    Log("嘗試重建 UI");
                    AddUI();
                }
            }
            catch (Exception ex)
            {
                Log($"[LazySave Error] {ex.Message}");
            }

            saving = false;
        }

        internal enum configType
        {
            Weapon,
            Face,
            Totem,
            Others,
            Accessory,
            Gem,
            Special,
            Quality,
            ModItem
        }

        internal static Dictionary<configType, (int offset, int length)> Bits = new Dictionary<configType, (int, int)> {
            {configType.Weapon, (0, 2)},
            {configType.Special, (4, 2)},
            {configType.Face, (2, 2)},
            {configType.Totem, (6, 2)},
            {configType.Others, (8, 2)},
            {configType.Accessory, (10, 2)},
            {configType.Gem, (12, 2)},
            {configType.Quality, (14, 4)},
            {configType.ModItem, (18, 1)}
        };

        internal static Dictionary<configType, Func<string>> description = new Dictionary<configType, Func<string>>
        {
            [configType.Weapon] = () => LocalizationConfigs.Weapon_Desc,
            [configType.Face] = () => LocalizationConfigs.Face_Desc,
            [configType.Special] = () => LocalizationConfigs.Special_Desc,
            [configType.Totem] = () => LocalizationConfigs.Totem_Desc,
            [configType.Others] = () => LocalizationConfigs.Others_Desc,
            [configType.Accessory] = () => LocalizationConfigs.Accessory_Desc,
            [configType.Gem] = () => LocalizationConfigs.Gem_Desc,
            [configType.Quality] = () => LocalizationConfigs.Quality_Desc,
            [configType.ModItem] = () => LocalizationConfigs.ModItem_Desc,
        };

        internal static List<string> globalStats;
        internal static List<string> stats;
        internal static List<string> GlobalQualityList;
        internal static List<string> QualityList;

        private string display( string characterID )
        {
            string characterName = dynamicCharacterName.ContainsKey( characterID ) ? dynamicCharacterName[ characterID ] : characterID.ToPlainText();
            string displayName = $"{characterName} ({characterID})";
            characterKeys[displayName] = characterID;
            return displayName;
        }

        internal bool insertID( string characterID ){
            if( allStats.ContainsKey( characterID ) )
                return false;

            allStats[characterID] = all_default;

            dynamicCharacterName[characterID] = characterID.ToPlainText();

            lazySave.Trigger();
            if (!saving)
                LazySave( true ).Forget();

            return true;
        }

        public bool isApply(string categoty, string characterID = global_text)
        {
            string key = allStats.ContainsKey(characterID) ? characterID : mod_character_text;

            if( !configType.TryParse(categoty, out configType type) || type == configType.Quality ){
                Log($"[Unexpected] undefined categoty {categoty}");

                return false;
            }

            int res = GetStat(key, type);
            switch ( res )
            {
                case 0: return true;
                case 1: return false;
                case 2: return GetStat(global_text, type) == 0;
                default:
                    Log($"[Invalid Stat] {key}:{type}={res}");
                    return false;
            }
        }
        public int Quality(string characterID)
        {
            string key = allStats.ContainsKey(characterID) ? characterID : mod_character_text;

            try
            {
                int idx = GetStat(key, configType.Quality);

                if( 1 <= idx && idx < QualityList.Count )
                    return Int32.Parse( QualityList[idx] );

                idx = GetStat(global_text, configType.Quality);
                if ( 0 <= idx && idx < GlobalQualityList.Count)
                    return Int32.Parse( GlobalQualityList[idx] );

                Log($"[Unexpected][Setting.Quality] 品質索引出錯");
            }
            catch( Exception ex)
            {
                Log($"[Error] {ex.Message}");
            }

            return 9;
        }

        internal int GetStat(string key, configType type)
        {
            int packed = allStats[key];

            var (offset, length) = Bits[type];
            int mask = (1 << length) - 1;

            return (packed >> offset) & mask;
        }

        internal void SetStat(string key, configType type, int value, bool save = true)
        {
            int packed = allStats[key];

            var (offset, length) = Bits[type];
            int mask = (1 << length) - 1;

            value &= mask;

            packed &= ~(mask << offset);
            packed |= (value & mask) << offset;

            allStats[key] = packed;

            string label = type == configType.Quality
                           ? ( key == global_text ? GlobalQualityList[value] : QualityList[value] )
                           : stats[value];

            Log($"寫入{key} {type}: {label}");

            lazySave.Trigger();
            if (save && !saving )
                LazySave().Forget();
        }

        internal void RemoveUI()
        {
            ModSettingAPI.Clear();
        }
        internal void AddUI()
        {
            foreach (configType type in (configType[]) Enum.GetValues(typeof(configType)) )
            {
                if (type == configType.Quality)
                    continue;

                string UIKey = $"Global {type}";

                ModSettingAPI.AddDropdownList(
                    UIKey,
                    description[type](),
                    globalStats,
                    globalStats[ GetStat(global_text, type) ], 
                    v => {
                        int idx = globalStats.IndexOf(v);
                        if (idx < 0)
                        {
                            Log($"[Error][illegal value] {UIKey}: {v}");
                            return;
                        }
                        SetStat(global_text, type, idx);
                    }
                );
            }

            ModSettingAPI.AddDropdownList(
                $"Global {configType.Quality}",
                description[configType.Quality](),
                GlobalQualityList,
                GlobalQualityList[GetStat(global_text, configType.Quality)],
                v => {
                    int idx = GlobalQualityList.IndexOf(v);
                    if (idx < 0)
                    {
                        Log($"[Error][illegal value] Global {configType.Quality}: {v}");
                        return;
                    }
                    SetStat(global_text, configType.Quality, idx);
                }
            );

            ModSettingAPI.AddGroup("Global Group", LocalizationConfigs.Global_Desc, Enum.GetNames(typeof(configType)).Select(type => $"Global {type}").ToList(), .9f);

            ModSettingAPI.AddDropdownList(
                "character",
                LocalizationConfigs.Character_Name_Desc,
                allStats.Keys.Where( id => id != global_text && id != version_text )
                             .Select( id => display(id) )
                             .ToList(),
                display(curCharacterID),
                characterDisplayName => {
                    curCharacterID = characterKeys[characterDisplayName];

                    foreach (configType type in (configType[])Enum.GetValues(typeof(configType))){
                        if (type == configType.Quality)
                            continue;
                        if (type == configType.ModItem)
                            continue;

                        ModSettingAPI.SetValue(
                            type.ToString(),
                            stats[GetStat(curCharacterID, type)]
                        );
                    }

                    ModSettingAPI.SetValue(
                        configType.Quality.ToString(),
                        QualityList[GetStat(curCharacterID, configType.Quality)]
                    );
                }
            );

            foreach (configType type in (configType[])Enum.GetValues(typeof(configType))){
                if (type == configType.Quality)
                    continue;
                if (type == configType.ModItem)
                    continue;

                ModSettingAPI.AddDropdownList(
                    type.ToString(),
                    description[type](),
                    stats,
                    stats[ GetStat(curCharacterID, type) ],
                    v => {
                        int idx = stats.IndexOf(v);
                        if (idx < 0)
                        {
                            Log($"[Error][illegal value] {type}: {v}");
                            return;
                        }
                        SetStat(curCharacterID, type, idx);
                    }
                );
            }

            ModSettingAPI.AddDropdownList(
                configType.Quality.ToString(),
                description[configType.Quality](),
                QualityList,
                QualityList[GetStat(curCharacterID, configType.Quality)],
                v => {
                    int idx = QualityList.IndexOf(v);
                    if (idx < 0)
                    {
                        Log($"[Error][illegal value] {configType.Quality}: {v}");
                        return;
                    }
                    SetStat(curCharacterID, configType.Quality, idx);
                }
            );

            var Group = new List<string> { "character" };
            Group.AddRange(Enum.GetNames(typeof(configType)));
            Group.Remove("ModItem");

            ModSettingAPI.AddGroup("Group", LocalizationConfigs.Character_Desc, Group, .5f);

            Log("設定ModSetting UI");
        }

        internal void OnLanguageChanged(SystemLanguage language)
        {
            if (!inited)
                return;

            globalStats[0] = text_enable;
            globalStats[1] = text_disable;

            stats[0] = text_enable;
            stats[1] = text_disable;
            stats[2] = text_use_global;

            QualityList[0] = text_use_global;

            RemoveUI();
            AddUI();
        }
    }
}
using Duckov.Modding;
using Duckov.Scenes;
using HarmonyLib;
using Newtonsoft.Json;
using SodaCraft.Localizations;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FullyArmed
{
    public class ModBehaviour : Duckov.Modding.ModBehaviour
    {
        public static ModBehaviour Instance;
        public const string _name = "FullyArmed";

        private Harmony _harmony;

        internal Setting setting;
        void Awake()
        {
        }
        void OnDestroy()
        {
        }
        void OnEnable()
        {
            Instance = this;
            setting = new Setting();

            Log($"up", true);

            _harmony = new Harmony(_name);
            _harmony.PatchAll();

            ModManager.OnModActivated += ModManager_OnModActivated;
            MultiSceneCore.OnSubSceneLoaded += OnSubSceneLoaded;
            LocalizationManager.OnSetLanguage += setting.OnLanguageChanged;

            LoadExternalConfigs();
        }

        void OnDisable()
        {
            Log($"down");

            ModManager.OnModActivated -= ModManager_OnModActivated;
            MultiSceneCore.OnSubSceneLoaded -= OnSubSceneLoaded;
            LocalizationManager.OnSetLanguage -= setting.OnLanguageChanged;

            _harmony.UnpatchAll(_harmony.Id);
        }

        void Start()
        {
            //InteractableLootbox.CreateFromItem()
            //CharacterRandomPreset.CreateCharacterAsync()
        }
        private void Update()
        {
            if (Patch_Character.logTrigger.Check()){
                Log(Patch_Character.CalcCount());
                //NotificationText.Push(_log);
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
        private static string _dirPath = "";
        public void Log(string _log, bool is_reset = false)
        {
            string logFilePath = Path.Combine(dirPath, $"{_name}_log.txt");

            if (is_reset)
            {
                try
                {
                    File.WriteAllText(logFilePath, "");
                }
                catch (Exception ex)
                {
                    Debug.Log($"[{_name}][{DateTime.Now:HH:mm:ss.fff}]清空 log 失敗: " + ex.Message);
                }
            }

            string log = $"[{_name}][{DateTime.Now:HH:mm:ss.fff}] {_log}";
            Debug.Log(log);
            try
            {
                File.AppendAllText(logFilePath, log + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Debug.Log($"[{_name}][{DateTime.Now:HH:mm:ss.fff}]寫入 log 失敗: " + ex.Message);
            }
        }
        private void ModManager_OnModActivated(ModInfo arg1, Duckov.Modding.ModBehaviour arg2)
        {
            if (arg1.name != ModSettingAPI.MOD_NAME || !ModSettingAPI.Init(info)) return;
            //(触发时机:此mod在ModSetting之前启用)检查启用的mod是否是ModSetting,是进行初始化
            //先从ModSetting中读取配置
            setting.Init();
            setting.AddUI();
        }
        protected override void OnAfterSetup()
        {
            //(触发时机:ModSetting在此mod之前启用)此mod，Setup后,尝试进行初始化
            if (!ModSettingAPI.Init(info)) return;
            //先从ModSetting中读取配置
            setting.Init();
            setting.AddUI();
        }

        private static HashSet<string> visitedSubScenes = new HashSet<string>();
        private void OnSubSceneLoaded(MultiSceneCore core, Scene scene)
        {

            string subSceneID = LevelManager.GetCurrentLevelInfo().activeSubSceneID;
            if (string.IsNullOrEmpty(subSceneID))
                return;

            if (visitedSubScenes.Contains(subSceneID) )
                return;

            try{
                foreach (CharacterRandomPreset preset in Resources.FindObjectsOfTypeAll<CharacterRandomPreset>() )
                {
                    if (!string.IsNullOrEmpty(preset.nameKey))
                        setting.insertID(preset.nameKey);
                }

                visitedSubScenes.Add(subSceneID);
            }
            catch (Exception ex){
                Log($"獲取CharacterRandomPreset失敗 {ex.Message}");
            }
        }

        public static void LoadExternalConfigs()
        {
            // 定義對應關係：檔案名稱 -> 要更新的欄位
            UpdateProperty(Path.Combine(dirPath, $"{nameof(Patch_Character.prop_arm)}.json"), ref Patch_Character.prop_arm);
            UpdateProperty(Path.Combine(dirPath, $"{nameof(Patch_Character.prop_head)}.json"), ref Patch_Character.prop_head);
            UpdateProperty(Path.Combine(dirPath, $"{nameof(Patch_Character.prop_other)}.json"), ref Patch_Character.prop_other);
        }

        private static void UpdateProperty(string filePath, ref double[] targetArray)
        {
            try
            {
                if (File.Exists(filePath)){
                    string json = File.ReadAllText(filePath);
                    List<double> list = JsonConvert.DeserializeObject<List<double>>(json);

                    if( list == null )
                        return;

                    int countToUpdate = Math.Min(list.Count, targetArray.Length - 1);

                    for (int i = 0; i < countToUpdate; i++)
                        targetArray[i + 1] = list[i];

                    Instance.Log($"[Config] {Path.GetFileName(filePath)} 已更新，共載入 {countToUpdate} 個權重。");
                }
                else{
                    File.WriteAllText(filePath, JsonConvert.SerializeObject(targetArray.Skip(1)));
                    Instance.Log($"[Config] 為{Path.GetFileName(filePath)} 創建默認值。");
                }

                string _log = $"{Path.GetFileName(filePath)}的掉落機率為";
                for( int i = 1; i < targetArray.Length; i++ )
                    _log += $"\n品質{i}: {targetArray[i]}";

                Instance.Log(_log);
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError($"解析 {filePath} 失敗: {e.Message}");
            }
        }
    }
}

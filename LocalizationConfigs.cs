using SodaCraft.Localizations;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static FullyArmed.Setting;

namespace FullyArmed
{
    internal class LocalizationConfigs
    {
        internal static string Global_Desc => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "預設設定",
            SystemLanguage.ChineseSimplified => "默认设置",
            SystemLanguage.ChineseTraditional => "預設設定",
            SystemLanguage.Japanese => "グローバル既定設定",
            SystemLanguage.Korean => "전역 기본 설정",
            SystemLanguage.Russian => "Глобальные настройки по умолчанию",
            _ => "Global default settings"
        };
        internal static string Character_Desc => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "角色設定",
            SystemLanguage.ChineseSimplified => "角色设定",
            SystemLanguage.ChineseTraditional => "角色設定",
            SystemLanguage.Japanese => "キャラクター設定",
            SystemLanguage.Korean => "캐릭터 설정",
            SystemLanguage.Russian => "Настройка персонажа",
            _ => "Character setting"
        };
        internal static string Character_Name_Desc => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "角色",
            SystemLanguage.ChineseSimplified => "角色",
            SystemLanguage.ChineseTraditional => "角色",
            SystemLanguage.Japanese => "キャラクター",
            SystemLanguage.Korean => "캐릭터",
            SystemLanguage.Russian => "персонаж",
            _ => "character"
        };
        internal static string Weapon_Desc => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "防彈衣、頭盔、背包",
            SystemLanguage.ChineseSimplified => "防弹衣、头盔、背包",
            SystemLanguage.ChineseTraditional => "防彈衣、頭盔、背包",
            SystemLanguage.Japanese => "防弾服、ヘルメット、バックパック",
            SystemLanguage.Korean => "방탄복, 헬멧, 배낭",
            SystemLanguage.Russian => "бронежилет, шлем, рюкзак",
            _ => "Armor, Helmet & Backpack"
        };

        internal static string Face_Desc => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "面罩、耳機",
            SystemLanguage.ChineseSimplified => "面罩、耳机",
            SystemLanguage.ChineseTraditional => "面罩、耳機",
            SystemLanguage.Japanese => "マスク、ヘッドセット",
            SystemLanguage.Korean => "마스크, 헤드셋",
            SystemLanguage.Russian => "Маска, наушники",
            _ => "Face mask& headset"
        };

        internal static string Special_Desc => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "應用「特殊」詞條裝備",
            SystemLanguage.ChineseSimplified => "应用“特殊”词条装备",
            SystemLanguage.ChineseTraditional => "應用「特殊」詞條裝備",
            SystemLanguage.Japanese => "「特殊」タグ武器を有効にする",
            SystemLanguage.Korean => "\"특수\" 태그 무기 활성화",
            SystemLanguage.Russian => "Включить оружие с меткой «Специальное»",
            _ => "Enable \"Special\" tag weapon"
        };

        internal static string Totem_Desc => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "圖騰",
            SystemLanguage.ChineseSimplified => "图腾",
            SystemLanguage.ChineseTraditional => "圖騰",
            SystemLanguage.Japanese => "トーテム",
            SystemLanguage.Korean => "토템",
            SystemLanguage.Russian => "тотем",
            _ => "Totem"
        };

        internal static string Others_Desc => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "MOD 額外槽位",
            SystemLanguage.ChineseSimplified => "MOD 额外槽位",
            SystemLanguage.ChineseTraditional => "MOD 額外槽位",
            SystemLanguage.Japanese => "MOD 追加スロット",
            SystemLanguage.Korean => "MOD 추가 슬롯",
            SystemLanguage.Russian => "MOD дополнительные слоты",
            _ => "MOD extra slots"
        };

        internal static string Accessory_Desc => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "武器配件",
            SystemLanguage.ChineseSimplified => "武器配件",
            SystemLanguage.ChineseTraditional => "武器配件",
            SystemLanguage.Japanese => "武器アクセサリー",
            SystemLanguage.Korean => "무기 액세서리",
            SystemLanguage.Russian => "Аксессуары для оружия",
            _ => "Weapon Accessory"
        };

        internal static string Gem_Desc => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "近戰寶石",
            SystemLanguage.ChineseSimplified => "近战宝石",
            SystemLanguage.ChineseTraditional => "近戰寶石",
            SystemLanguage.Japanese => "近接ジェム",
            SystemLanguage.Korean => "근접 보석",
            SystemLanguage.Russian => "Камень ближнего боя",
            _ => "Melee Gem"
        };

        internal static string Quality_Desc => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "裝備品質上限",
            SystemLanguage.ChineseSimplified => "装备品质上限",
            SystemLanguage.ChineseTraditional => "裝備品質上限",
            SystemLanguage.Japanese => "装備の品質上限",
            SystemLanguage.Korean => "장비 품질 상한",
            SystemLanguage.Russian => "Предел качества оружия",
            _ => "Weapon quality limit"
        };

        internal static string ModItem_Desc => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "應用其他模組的物品",
            SystemLanguage.ChineseSimplified => "应用其他模组的物品",
            SystemLanguage.ChineseTraditional => "應用其他模組的物品",
            SystemLanguage.Japanese => "他のModのアイテムを適用する",
            SystemLanguage.Korean => "다른 모드의 아이템 적용",
            SystemLanguage.Russian => "Применить предметы других модов",
            _ => "Apply items from other mods"
        };

        internal static string Text_Use_Global => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "使用預設",
            SystemLanguage.ChineseSimplified => "使用默认",
            SystemLanguage.ChineseTraditional => "使用預設",
            SystemLanguage.Japanese => "デフォルトを使用",
            SystemLanguage.Korean => "기본값 사용",
            SystemLanguage.Russian => "Использовать по умолчанию",
            _ => "Use default"
        };

        internal static string Text_Enable => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "應用",
            SystemLanguage.ChineseSimplified => "启用",
            SystemLanguage.ChineseTraditional => "應用",
            SystemLanguage.Japanese => "有効にする",
            SystemLanguage.Korean => "사용 설정",
            SystemLanguage.Russian => "Включить",
            _ => "Enable"
        };

        internal static string Text_Disable => LocalizationManager.CurrentLanguage switch
        {
            SystemLanguage.Chinese => "停用",
            SystemLanguage.ChineseSimplified => "禁用",
            SystemLanguage.ChineseTraditional => "停用",
            SystemLanguage.Japanese => "無効にする",
            SystemLanguage.Korean => "비활성화",
            SystemLanguage.Russian => "Отключить",
            _ => "Disable"
        };
    }
}

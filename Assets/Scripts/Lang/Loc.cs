using System.Collections.Generic;
using UnityEngine;

// all game texts in 3 languages: kz, ru, en
public static class Loc
{
    public static string lang = "en";
    public static System.Action OnChanged; // texts on screen update when language changes

    // key -> { kz, ru, en }
    static Dictionary<string, string[]> table = new Dictionary<string, string[]>()
    {
        { "title",     new[] { "МЫСЫҚ КУРЬЕР", "КОТ-КУРЬЕР", "CAT COURIER" } },
        { "subtitle",  new[] { "шатырлардағы түнгі жеткізу", "ночная доставка по крышам", "night delivery on the rooftops" } },
        { "play",      new[] { "ОЙНАУ", "ИГРАТЬ", "PLAY" } },
        { "settings",  new[] { "БАПТАУЛАР", "НАСТРОЙКИ", "SETTINGS" } },
        { "quit",      new[] { "ШЫҒУ", "ВЫХОД", "QUIT" } },
        { "back",      new[] { "АРТҚА", "НАЗАД", "BACK" } },
        { "choose",    new[] { "ДЕҢГЕЙДІ ТАҢДА", "ВЫБОР УРОВНЯ", "CHOOSE LEVEL" } },
        { "music",     new[] { "МУЗЫКА", "МУЗЫКА", "MUSIC" } },
        { "sfx",       new[] { "ДЫБЫСТАР", "ЗВУКИ", "SOUND EFFECTS" } },
        { "language",  new[] { "ТІЛ", "ЯЗЫК", "LANGUAGE" } },
        { "reset",     new[] { "ПРОГРЕСТІ ӨШІРУ", "СБРОС ПРОГРЕССА", "RESET PROGRESS" } },
        { "sure",      new[] { "СЕНІМДІСІҢ БЕ?", "ТЫ УВЕРЕНА?", "ARE YOU SURE?" } },
        { "resetinfo", new[] { "Барлық деңгейлер мен\nрекордтар өшіріледі.", "Все уровни и рекорды\nбудут удалены.", "All levels and best scores\nwill be deleted." } },
        { "cancel",    new[] { "БОЛДЫРМАУ", "ОТМЕНА", "CANCEL" } },
        { "delete",    new[] { "ӨШІРУ", "УДАЛИТЬ", "DELETE" } },
        { "best",      new[] { "РЕКОРД: {0} БАЛЫҚ", "РЕКОРД: {0} РЫБ", "BEST: {0} FISH" } },
        { "locked",    new[] { "ЖАБЫҚ", "ЗАКРЫТО", "LOCKED" } },
        { "level1",    new[] { "ШАТЫРЛАР", "КРЫШИ", "ROOFTOPS" } },
        { "level2",    new[] { "БАЗАР", "РЫНОК", "MARKET" } },
        { "level3",    new[] { "ҚҰРЫЛЫС", "СТРОЙКА", "CONSTRUCTION" } },
        { "level",     new[] { "{0}-ДЕҢГЕЙ", "УРОВЕНЬ {0}", "LEVEL {0}" } },
        { "try",       new[] { "{0}-ӘРЕКЕТ", "ПОПЫТКА {0}", "TRY {0}" } },
        { "paused",    new[] { "ҮЗІЛІС", "ПАУЗА", "PAUSED" } },
        { "resume",    new[] { "ЖАЛҒАСТЫРУ", "ПРОДОЛЖИТЬ", "RESUME" } },
        { "restart",   new[] { "ҚАЙТА БАСТАУ", "ЗАНОВО", "RESTART" } },
        { "menu",      new[] { "МӘЗІР", "МЕНЮ", "MENU" } },
        { "jump",      new[] { "СЕКІР", "ПРЫЖОК", "JUMP" } },
        { "reward",    new[] { "+1 ЖҮРЕК (ЖАРНАМА)", "+1 ЖИЗНЬ (РЕКЛАМА)", "+1 HEART (WATCH AD)" } },
        { "delivered", new[] { "ЖЕТКІЗІЛДІ!\n{0}-ӘРЕКЕТ", "ДОСТАВЛЕНО!\nПОПЫТОК: {0}", "DELIVERED!\nTRIES: {0}" } },
    };

    static int Index()
    {
        if (lang == "kz") return 0;
        if (lang == "ru") return 1;
        return 2;
    }

    public static string Get(string key)
    {
        if (!table.ContainsKey(key)) return key; // show the key so I see what is missing
        return table[key][Index()];
    }

    public static string Get(string key, object value)
    {
        return string.Format(Get(key), value);
    }

    // first start: take the phone language
    public static string FromSystem()
    {
        if (Application.systemLanguage == SystemLanguage.Russian) return "ru";
        // Unity has no Kazakh in SystemLanguage, so other languages get English
        return "en";
    }

    public static void SetLanguage(string newLang)
    {
        lang = newLang;
        SaveSystem.Get().language = newLang;
        SaveSystem.Save();
        if (OnChanged != null) OnChanged();
    }
}

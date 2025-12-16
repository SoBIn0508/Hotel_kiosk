using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_kiosk
{
    internal class LanguageManager
    {
        public static string CurrentLanguage { get; private set; } = "ko";

        public static event Action<string> LanguageChanged;

        public static void SetLanguage(string lang)
        {
            CurrentLanguage = lang;
            LanguageChanged?.Invoke(lang);  // 모든 화면에게 알림
        }
    }
}

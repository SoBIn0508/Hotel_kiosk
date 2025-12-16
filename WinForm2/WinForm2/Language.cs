using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_kiosk
{
    internal class Language
    {
        public static string CurrentLanguage { get; private set; } = "ko"; // 기본값: 한국어

        public static event Action<string> LanguageChanged;

        public static void SetLanguage(string lang)
        {
            CurrentLanguage = lang;
            LanguageChanged?.Invoke(lang); // 모든 연결된 화면에 언어 변경 알림
        }

        public static string GetText(string key)
        {
            string lang = LanguageManager.CurrentLanguage; // 여기 변경
            if (dict.TryGetValue(key, out var translations))
            {
                if (translations.TryGetValue(lang, out var result))
                {
                    return result;
                }
            }
            return key;
            //string lang = LanguageManager.CurrentLanguage;
            //if (!_translations.ContainsKey(CurrentLanguage)) return key;

            //var dict = _translations.ContainsKey(CurrentLanguage) ? _translations[CurrentLanguage] : _translations["ko"];
            //return dict.ContainsKey(key) ? dict[key] : key;
        }

        //private static readonly Dictionary<string, Dictionary<string, string>> _translations = new() { };

            public static Dictionary<string, Dictionary<string, string>> dict = new Dictionary<string, Dictionary<string, string>>
            {
                ["Reservation"] = new Dictionary<string, string>
                {
                    ["ko"] = "예약하기",
                    ["en"] = "Reservation",
                    ["zh"] = "预订",
                    ["ja"] = "予約"
                },
                ["Name"] = new Dictionary<string, string>
                {
                    ["ko"] = "이름",
                    ["en"] = "Name",
                    ["zh"] = "姓名",
                    ["ja"] = "名前"
                },
                ["PhoneNumber"] = new Dictionary<string, string>
                {
                    ["ko"] = "전화번호",
                    ["en"] = "Phone Number",
                    ["zh"] = "电话号码",
                    ["ja"] = "電話番号"
                },
                ["RoomType"] = new Dictionary<string, string>
                {
                    ["ko"] = "객실 타입",
                    ["en"] = "Room Type",
                    ["zh"] = "房间类型",
                    ["ja"] = "部屋タイプ"
                },
                // 🔻 나머지도 똑같이 채워줘야 함
            };

        public static Dictionary<string, Dictionary<string, string>> Translations = new()
        {
            ["Submit"] = new() { ["ko"] = "확인", ["en"] = "Submit" },
            ["RoomType"] = new() { ["ko"] = "객실 유형", ["en"] = "Room Type"},
          
};
        //["Submit"] = new() { ["ko"] = "확인", ["en"] = "Submit", ["zh"] = "提交", ["ja"] = "確認" },
        //["Cancel"] = new() { ["ko"] = "취소", ["en"] = "Cancel", ["zh"] = "取消", ["ja"] = "キャンセル" },

    };


    }


            //    "ko", new Dictionary<string, string>
            //    {
            //        { "Reserve", "예약하기" },
            //        { "CheckIn", "체크인" },
            //        { "CallStaff", "직원 호출" },
            //        { "Submit", "확인" },
            //        { "Cancel", "취소" },
            //        { "Name", "이름" },
            //        { "PhoneNumber", "전화번호" },
            //        { "TotalGuests", "총 인원" },
            //        { "RoomType", "객실 유형" },
            //        { "View", "객실 뷰" }
            //    }
            //},
            //{
            //    "en", new Dictionary<string, string>
            //    {
            //        { "Reserve", "Reserve" },
            //        { "CheckIn", "Check-In" },
            //        { "CallStaff", "Call Staff" },
            //        { "Submit", "Submit" },
            //        { "Cancel", "Cancel" },
            //        { "Name", "Name" },
            //        { "PhoneNumber", "Phone Number" },
            //        { "TotalGuests", "Total Guests" },
            //        { "RoomType", "Room Type" },
            //        { "View", "View" }
            //    }
            //},
            //{
            //    "zh", new Dictionary<string, string>
            //    {
            //        { "Reserve", "预订" },
            //        { "CheckIn", "入住" },
            //        { "CallStaff", "呼叫工作人员" },
            //        { "Submit", "确认" },
            //        { "Cancel", "取消" },
            //        { "Name", "姓名" },
            //        { "PhoneNumber", "电话号码" },
            //        { "TotalGuests", "总人数" },
            //        { "RoomType", "房型" },
            //        { "View", "景观" }
            //    }
            //},
            //{
            //    "ja", new Dictionary<string, string>
            //    {
            //        { "Reserve", "予約" },
            //        { "CheckIn", "チェックイン" },
            //        { "CallStaff", "スタッフ呼出" },
            //        { "Submit", "確認" },
            //        { "Cancel", "キャンセル" },
            //        { "Name", "名前" },
            //        { "PhoneNumber", "電話番号" },
            //        { "TotalGuests", "合計人数" },
            //        { "RoomType", "部屋タイプ" },
            //        { "View", "ビュー" }
            //    }


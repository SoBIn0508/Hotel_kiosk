using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_kiosk
{
    public class Reservation
    {
        public string RoomType { get; set; }
        public int AdultCount { get; set; }
        public int ChildCount { get; set; }
        public bool NonSmoking { get; set; }
        public string View { get; set; }
        public string GuestName { get; set; }         // ✅ 이름 추가
        public string PhoneNumber { get; set; }       // ✅ 전화번호 추가
        public DateTime ReservedAt { get; set; } = DateTime.Now;
        public bool IsCheckedIn { get; set; } = false;

        public string ReservationId { get; set; }

        public string RoomNumber { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int StayNights => (CheckOutDate - CheckInDate).Days;

        public int CalculateTotalPrice()
        {
            int basePrice = GetBasePrice(RoomType);
            int extraAdult = Math.Max(AdultCount - 1, 0); // 기본 성인 1명 포함
            int extraAdultPrice = extraAdult * 20000;
            int childPrice = ChildCount * 10000;
            int viewPrice = View == "오션뷰" ? 30000 : 0;

            int oneNightTotal = basePrice + extraAdultPrice + childPrice + viewPrice;

            return oneNightTotal * StayNights;
        }

        private int GetBasePrice(string roomType)
        {
            return roomType switch
            {
                "싱글(Single)" => 80000,
                "더블(Double)" => 100000,
                "트윈(Twin)" => 110000,
                "디럭스(Deluxe)" => 140000,
                "스위트(Suite)" => 200000,
                "패밀리(Family)" => 160000,
                _ => 0
            };
        }
 
        public override string ToString()
        {
            return $"예약번호: {ReservationId}\n" +
                   $"이름: {GuestName}, 전화번호: {PhoneNumber}\n" +

                   $"객실: {RoomType}, 성인: {AdultCount}, 아동: {ChildCount}, 뷰: {View}, 금연: {(NonSmoking ? "예" : "아니오")}\n" +
                   $"총 요금: {CalculateTotalPrice():N0}원" +
                   $"객실번호: {RoomNumber}";
        }

    }
}

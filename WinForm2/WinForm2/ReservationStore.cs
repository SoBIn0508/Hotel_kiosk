using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_kiosk
{
    internal class ReservationStore
    {
        private static List<Reservation> _reservations = new List<Reservation>();

        public static IEnumerable<Reservation> All => _reservations;
        public static void Add(Reservation reservation)
        {
            _reservations.Add(reservation);

            string today = DateTime.Now.ToString("yyyyMMdd");
            int countToday = _reservations.Count(r => r.ReservationId.StartsWith(today));
            string serial = countToday.ToString("D4"); // 4자리 숫자
            reservation.ReservationId = $"{today}-{serial}";

        }

        public static Reservation Find(string name, string phoneNumber)
        {
            return _reservations.FirstOrDefault(r => r.GuestName == name && r.PhoneNumber == phoneNumber);
        }
    }
}

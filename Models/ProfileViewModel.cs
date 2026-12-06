namespace MysterHotel.Models
{
    public class ProfileViewModel
    {
        public Guest Guest { get; set; } = new();
        public List<Booking> Bookings { get; set; } = new();

        public int TotalNights => Bookings.Sum(b => b.Nights);
        public int TripsCount => Bookings.Count;

        public string GuestStatus => TripsCount switch
        {
            0 => "неизвестный исследователь",
            <= 3 => "начинающий исследователь",
            _ => "исследователь необъяснимого"
        };

        // Магия для пароля: первая буква + звездочки + последняя буква
        public string MaskedPassword
        {
            get
            {
                if (string.IsNullOrEmpty(Guest.Password)) return "";
                if (Guest.Password.Length <= 2) return new string('*', Guest.Password.Length);

                // Берем первый и последний символ, остальное заменяем на *
                return $"{Guest.Password[0]}{new string('*', Guest.Password.Length - 2)}{Guest.Password[^1]}";
            }
        }
    }
}
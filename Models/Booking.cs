namespace MysterHotel.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string GuestEmail { get; set; } = ""; // Сюда пишем email гостя
        public string RoomName { get; set; } = "";
        public int RoomNumber { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int Nights { get; set; }
        public int TotalPrice { get; set; }
        public string GuestsInfo { get; set; } = ""; // "2 взрослых" и т.д.
        public string Status { get; set; } = "Предстоящее"; // Или "Ожидает оплаты"
        public string BookingCode { get; set; } = ""; // Номер дела (напр. 0618)
    }
}
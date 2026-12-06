namespace MysterHotel.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string GuestEmail { get; set; } = ""; // Привязка к гостю по почте
        public string RoomName { get; set; } = "";
        public int RoomNumber { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int Nights { get; set; }
        public int TotalPrice { get; set; }
        public string Status { get; set; } = "Предстоящее";
    }
}

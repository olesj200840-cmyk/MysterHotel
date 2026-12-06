using MysterHotel.Models;

namespace MysterHotel.Interfaces
{
    public interface IDataService
    {
        // Гости
        List<Guest> GetAllGuests();
        Guest? GetGuestByEmail(string email);
        void SaveGuest(Guest guest);

        // Бронирования
        List<Booking> GetAllBookings();
        List<Booking> GetBookingsByEmail(string email);
        void AddBooking(Booking booking);
    }
}

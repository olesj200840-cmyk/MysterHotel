using MysterHotel.Interfaces;
using MysterHotel.Models;
using System.Text.Json;

namespace MysteryMotel.Services
{
    public class JsonDataService : IDataService
    {
        private readonly string _guestsPath;
        private readonly string _bookingsPath;
        private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

        public JsonDataService(IWebHostEnvironment env)
        {
            var dataFolder = Path.Combine(env.WebRootPath, "Data");
            Directory.CreateDirectory(dataFolder);
            _guestsPath = Path.Combine(dataFolder, "guests.json");
            _bookingsPath = Path.Combine(dataFolder, "bookings.json");

            if (!File.Exists(_guestsPath)) File.WriteAllText(_guestsPath, "[]");
            if (!File.Exists(_bookingsPath)) File.WriteAllText(_bookingsPath, "[]");
        }

        public List<Guest> GetAllGuests()
        {
            var json = File.ReadAllText(_guestsPath);
            return JsonSerializer.Deserialize<List<Guest>>(json) ?? new List<Guest>();
        }

        public Guest? GetGuestByEmail(string email) => GetAllGuests().FirstOrDefault(g => g.Email == email);

        public void SaveGuest(Guest guest)
        {
            var guests = GetAllGuests();
            var existing = guests.FirstOrDefault(g => g.Email == guest.Email);
            if (existing != null)
            {
                existing.FullName = guest.FullName;
                existing.Phone = guest.Phone;
                existing.Password = guest.Password;
            }
            else
            {
                guest.Id = guests.Count > 0 ? guests.Max(g => g.Id) + 1 : 1;
                guests.Add(guest);
            }
            File.WriteAllText(_guestsPath, JsonSerializer.Serialize(guests, _options));
        }

        public List<Booking> GetAllBookings()
        {
            var json = File.ReadAllText(_bookingsPath);
            return JsonSerializer.Deserialize<List<Booking>>(json) ?? new List<Booking>();
        }

        public List<Booking> GetBookingsByEmail(string email) => GetAllBookings().Where(b => b.GuestEmail == email).ToList();

        public void AddBooking(Booking booking)
        {
            var bookings = GetAllBookings();
            booking.Id = bookings.Count > 0 ? bookings.Max(b => b.Id) + 1 : 1;
            bookings.Add(booking);
            File.WriteAllText(_bookingsPath, JsonSerializer.Serialize(bookings, _options));
        }
    }
}

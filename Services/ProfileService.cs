using MysterHotel.Models;
using MysterHotel.Interfaces;

namespace MysterHotel.Services
{
    public class ProfileService
    {
        private readonly IDataService _dataService;

        public ProfileService(IDataService dataService)
        {
            _dataService = dataService;
        }

        public ProfileViewModel GetProfileData(string email)
        {
            var guest = _dataService.GetGuestByEmail(email);

            // Если гостя нет, создаем тестового (для первого запуска)
            if (guest == null)
            {
                guest = new Guest
                {
                    FullName = "Алексей Сосновский",
                    Phone = "+7 (999) 123-45-67",
                    Email = email,
                    Password = "pine_seeker_42"
                };
                _dataService.SaveGuest(guest);
            }

            return new ProfileViewModel
            {
                Guest = guest,
                Bookings = _dataService.GetBookingsByEmail(email)
            };
        }

        public void SaveChanges(ProfileViewModel vm)
        {
            _dataService.SaveGuest(vm.Guest);
        }
    }
}
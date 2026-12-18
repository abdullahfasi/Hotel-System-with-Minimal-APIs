using HMSApi.app.models.Entities;
using HMSApi.app.models.Requests;
using HMSApi.app.models.Responses;
using HMSApi.app.services.Interfaces;
using HMSApi.repositories.Infrastructure;

namespace HMSApi.app.services
{
    public class GuestService(UnitOfWork unitofwork) :  IGuestService
    {
        public async Task<List<GuestResponse>> GetAllAsync()
        {
            var guests = await unitofwork.Guests.GetAllAsync();
            return guests.Select(MapToResponse).ToList();
        }
        public async Task<GuestResponse?> GetByIdAsync(int id)
        {
            var guest = await unitofwork.Guests.GetByIdAsync(id);
            return guest == null ? null : MapToResponse(guest);
        }
        public async Task<GuestResponse> CreateAsync(CreateGuestRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FullName))
                throw new ArgumentException("Full name is required.");

            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
                throw new ArgumentException("Phone number is required.");

            if (string.IsNullOrWhiteSpace(request.IdentificationNumber))
                throw new ArgumentException("Identification number is required.");

            var existingEmail = await unitofwork.Guests.GetByEmailAsync(request.Email);

            if (existingEmail != null)
                throw new ArgumentException("Email already exists.");


            var existingIdentification = await unitofwork.Guests.GetByIdentificationNumberAsync(request.IdentificationNumber);

            if (existingIdentification != null)
                throw new ArgumentException("Identification number already exists.");

            var guest = new Guest
            {
                FullName = request.FullName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Address = request.Address,
                IdentificationNumber = request.IdentificationNumber,
                CreatedDate = DateTime.UtcNow
            };

            await unitofwork.Guests.AddAsync(guest);
            await unitofwork.SaveChangesAsync();

            return MapToResponse(guest);
        }
        public async Task<GuestResponse?> UpdateAsync(int id, UpdateGuestRequest request)
        {
            var guest = await unitofwork.Guests.GetByIdAsync(id);

            if (guest == null)
                return null;

            if (string.IsNullOrWhiteSpace(request.FullName))
                throw new ArgumentException("Full name is required.");

            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
                throw new ArgumentException("Phone number is required.");

            if (string.IsNullOrWhiteSpace(request.IdentificationNumber))
                throw new ArgumentException("Identification number is required.");

            var existingEmail = await unitofwork.Guests.GetByEmailAsync(request.Email);

            if (existingEmail != null && existingEmail.Id != id)
                throw new ArgumentException("Email already exists.");

            var existingIdentification = await unitofwork.Guests.GetByIdentificationNumberAsync(request.IdentificationNumber);

            if (existingIdentification != null && existingIdentification.Id != id)
            {
                throw new ArgumentException("Identification number already exists.");
            }

            guest.FullName = request.FullName;
            guest.Email = request.Email;
            guest.PhoneNumber = request.PhoneNumber;
            guest.Address = request.Address;
            guest.IdentificationNumber = request.IdentificationNumber;

            unitofwork.Guests.Update(guest);
            await unitofwork.SaveChangesAsync();

            return MapToResponse(guest);
        }

        public async Task<List<ReservationResponse>> GetReservationHistoryAsync(int guestId)
        {
            var guest = await unitofwork.Guests.GetByIdAsync(guestId);

            if (guest == null)
                throw new ArgumentException("Guest not found.");

            var reservations = await unitofwork.Guests.GetReservationHistoryAsync(guestId);

            return reservations.Select(MapReservationToResponse).ToList();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var guest = await unitofwork.Guests.GetByIdAsync(id);

            if (guest == null)
                return false;

            var reservations = await unitofwork.Guests.GetReservationHistoryAsync(id);

            if (reservations.Count > 0)
                throw new ArgumentException("Guest cannot be deleted because reservation records exist.");

            unitofwork.Guests.Delete(guest);
            await unitofwork.SaveChangesAsync();

            return true;
        }
        private static GuestResponse MapToResponse(Guest guest)
        {
            return new GuestResponse
            {
                Id = guest.Id,
                FullName = guest.FullName,
                Email = guest.Email,
                PhoneNumber = guest.PhoneNumber,
                Address = guest.Address,
                IdentificationNumber = guest.IdentificationNumber,
                CreatedDate = guest.CreatedDate
            };
        }
        private static ReservationResponse MapReservationToResponse(Reservation reservation)
        {
            return new ReservationResponse
            {
                Id = reservation.Id,
                GuestId = reservation.GuestId,
                RoomId = reservation.RoomId,
                CheckInDate = reservation.CheckInDate,
                CheckOutDate = reservation.CheckOutDate,
                NumberOfGuests = reservation.NumberOfGuests,
                TotalAmount = reservation.TotalAmount,
                Status = reservation.Status
            };
        }
    }
}

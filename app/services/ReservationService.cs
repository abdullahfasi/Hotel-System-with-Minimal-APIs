using HMSApi.app.models.Entities;
using HMSApi.app.models.Requests;
using HMSApi.app.models.Responses;
using HMSApi.repositories.Infrastructure;
using HMSApi.app.services.Interfaces;

namespace HMSApi.app.services;

public class ReservationService(UnitOfWork unitOfWork) : IReservationService
{
    public async Task<List<ReservationResponse>> GetAllAsync()
    {
        var reservations = await unitOfWork.Reservations.GetAllAsync();

        return reservations.Select(MapToResponse).ToList();
    }

    public async Task<ReservationResponse?> GetByIdAsync(int id)
    {
        var reservation = await unitOfWork.Reservations.GetByIdAsync(id);

        return reservation == null ? null : MapToResponse(reservation);
    }

    public async Task<ReservationResponse> CreateAsync(CreateReservationRequest request)
    {
        if (request.CheckOutDate <= request.CheckInDate)
            throw new ArgumentException("Check-out date must be later than check-in date.");

        if (request.NumberOfGuests <= 0)
            throw new ArgumentException("Number of guests must be greater than zero.");

        var guest = await unitOfWork.Guests.GetByIdAsync(request.GuestId);

        if (guest == null)
            throw new ArgumentException("Guest not found.");

        var room = await unitOfWork.Rooms.GetByIdAsync(request.RoomId);

        if (room == null)
            throw new ArgumentException("Room not found.");

        if (room.RoomStatus == RoomStatus.Maintenance)
            throw new ArgumentException("This room is under maintenance.");

        if (request.NumberOfGuests > room.Capacity)
            throw new ArgumentException("Number of guests exceeds room capacity.");

        var hasOverlap = await unitOfWork.Reservations.HasOverlappingReservationAsync(request.RoomId,request.CheckInDate,request.CheckOutDate);

        if (hasOverlap)
            throw new ArgumentException("Room is already reserved for these dates.");

        var numberOfNights = (request.CheckOutDate.Date - request.CheckInDate.Date).Days;

        var totalAmount = numberOfNights * room.PricePerNight;

        var reservation = new Reservation
        {
            GuestId = request.GuestId,
            RoomId = request.RoomId,
            CheckInDate = request.CheckInDate,
            CheckOutDate = request.CheckOutDate,
            NumberOfGuests = request.NumberOfGuests,
            TotalAmount = totalAmount,
            Status = ReservationStatus.Confirmed
        };

        await unitOfWork.Reservations.AddAsync(reservation);

        await unitOfWork.SaveChangesAsync();

        return MapToResponse(reservation);
    }

    public async Task<ReservationResponse?> UpdateAsync(int id,UpdateReservationRequest request)
    {
        var reservation = await unitOfWork.Reservations.GetByIdAsync(id);

        if (reservation == null)
            return null;

        if (reservation.Status == ReservationStatus.Cancelled || reservation.Status == ReservationStatus.CheckedOut)
        {
            throw new ArgumentException("This reservation cannot be updated.");
        }

        if (request.CheckOutDate <= request.CheckInDate)
            throw new ArgumentException("Check-out date must be later than check-in date.");

        if (request.NumberOfGuests <= 0)
            throw new ArgumentException("Number of guests must be greater than zero.");

        var guest = await unitOfWork.Guests.GetByIdAsync(request.GuestId);

        if (guest == null)
            throw new ArgumentException("Guest not found.");

        var room = await unitOfWork.Rooms.GetByIdAsync(request.RoomId);

        if (room == null)
            throw new ArgumentException("Room not found.");

        if (room.RoomStatus == RoomStatus.Maintenance)
            throw new ArgumentException("This room is under maintenance.");

        if (request.NumberOfGuests > room.Capacity)
            throw new ArgumentException("Number of guests exceeds room capacity.");

        var hasOverlap = await unitOfWork.Reservations.HasOverlappingReservationAsync(
                request.RoomId,
                request.CheckInDate,
                request.CheckOutDate,
                id);

        if (hasOverlap)
            throw new ArgumentException("Room is already reserved for these dates.");

        var nights = (request.CheckOutDate.Date - request.CheckInDate.Date).Days;

        reservation.GuestId = request.GuestId;
        reservation.RoomId = request.RoomId;
        reservation.CheckInDate = request.CheckInDate;
        reservation.CheckOutDate = request.CheckOutDate;
        reservation.NumberOfGuests = request.NumberOfGuests;
        reservation.TotalAmount = nights * room.PricePerNight;


        await unitOfWork.SaveChangesAsync();

        return MapToResponse(reservation);
    }

    public async Task<bool> CancelAsync(int id)
    {
        var reservation =
            await unitOfWork.Reservations.GetByIdAsync(id);

        if (reservation == null)
            return false;

        if (reservation.Status == ReservationStatus.CheckedIn || reservation.Status == ReservationStatus.CheckedOut)
        {
            throw new ArgumentException("This reservation cannot be cancelled.");
        }

        if (reservation.Status == ReservationStatus.Cancelled)
            return true;

        reservation.Status = ReservationStatus.Cancelled;

        await unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<ReservationResponse?> CheckInAsync(int reservationId)
    {
        var reservation = await unitOfWork.Reservations.GetByIdAsync(reservationId);
        if (reservation == null) return null;

        if (reservation.Status != ReservationStatus.Confirmed)
            throw new ArgumentException("Only confirmed reservations can be checked in.");

        var room = await unitOfWork.Rooms.GetByIdAsync(reservation.RoomId);
        if (room == null) throw new ArgumentException("Room not found.");

        if (room.RoomStatus != RoomStatus.Available)
            throw new ArgumentException("Room is not available for check-in.");

        reservation.Status = ReservationStatus.CheckedIn;
        reservation.ActualCheckInDate = DateTime.UtcNow;

        room.RoomStatus = RoomStatus.Occupied;

        await unitOfWork.SaveChangesAsync();
        return MapToResponse(reservation);
    }


    public async Task<CheckOutResponse?> CheckOutAsync(int reservationId)
    {
        var reservation = await unitOfWork.Reservations.GetByIdAsync(reservationId);
        if (reservation == null)return null;

        if (reservation.Status != ReservationStatus.CheckedIn)
            throw new ArgumentException("Guest must be checked in before check-out.");

        var room = await unitOfWork.Rooms.GetByIdAsync(reservation.RoomId);

        if (room == null)throw new ArgumentException("Room not found.");

        var actualCheckOutDate = DateTime.UtcNow;
        reservation.ActualCheckOutDate = actualCheckOutDate;

        var outstandingAmount = reservation.TotalAmount;
        reservation.Status = ReservationStatus.CheckedOut;

        if (room.RoomStatus != RoomStatus.Maintenance)
        {
            room.RoomStatus = RoomStatus.Available;
        }

        await unitOfWork.SaveChangesAsync();
        return new CheckOutResponse
        {
            ReservationId = reservation.Id,
            ActualCheckOutDate = actualCheckOutDate,
            TotalAmount = reservation.TotalAmount,
            OutstandingAmount = outstandingAmount,
            Message = "Guest checked out successfully."
        };
    }
    public async Task<bool> IsRoomAvailableAsync( int roomId, DateTime checkIn,DateTime checkOut)
    {
        if (checkOut <= checkIn)
            throw new ArgumentException("Check-out date must be later than check-in date.");

        var room = await unitOfWork.Rooms.GetByIdAsync(roomId);

        if (room == null)
            throw new ArgumentException("Room not found.");

        if (room.RoomStatus == RoomStatus.Maintenance)
            return false;

        var hasOverlap = await unitOfWork.Reservations.HasOverlappingReservationAsync(roomId, checkIn, checkOut);

        return !hasOverlap;
    }


    private static ReservationResponse MapToResponse(
        Reservation reservation)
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
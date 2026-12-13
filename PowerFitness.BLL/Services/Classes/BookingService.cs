using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PowerFitness.BLL.Common;
using PowerFitness.BLL.Services.Interfaces;
using PowerFitness.BLL.ViewModels.BookingViewModels;
using PowerFitness.BLL.ViewModels.MembershipViewModels;
using PowerFitness.BLL.ViewModels.SessionViewModels;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Repositories.Interfaces;

namespace PowerFitness.BLL.Services.Classes
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BookingService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result> CancelBookingAsync(int memberId, int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            if (session is null) return Result.NotFound("Session not found.");

            if (session.StartDate <= DateTime.Now)
                return Result.Fail("Cannot cancel a booking for a session that has already started.");

            var booking = await _unitOfWork.BookingRepository.FirstOrDefaultAsync(b => b.SessionId == sessionId && b.MemberId == memberId, tracking: true, ct: ct);
            if (booking is null) return Result.NotFound("Booking not found.");

            _unitOfWork.BookingRepository.Delete(booking);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Booking Cancel Failed");
        }
        public async Task<Result> MarkAttendedAsync(int memberId, int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            if (session is null) return Result.NotFound("Session not found.");

            var now = DateTime.Now;
            if (session.StartDate > now || session.EndDate < now)
                return Result.Fail("Attendance can only be marked while the session is ongoing.");

            var booking = await _unitOfWork.BookingRepository.FirstOrDefaultAsync(b => b.MemberId == memberId && b.SessionId == sessionId, tracking: true, ct: ct);
            if (booking is null) return Result.NotFound("Booking not found.");

            booking.IsAttended = true;
            booking.UpdatedAt = DateTime.Now;
            _unitOfWork.BookingRepository.Update(booking);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to Mark As Attended");
        }
        public async Task<Result> CreateNewBookingAsync(CreateBookingViewModel model, CancellationToken ct = default)
        {
            await using var transaction = await _unitOfWork.BeginSerializableTransactionAsync(ct);
            try
            {
                var session = await _unitOfWork.SessionRepository.GetByIdAsync(model.SessionId, ct);
                if (session is null) return Result.NotFound("Session not found.");

                var now = DateTime.Now;
                if (session.StartDate <= now)
                    return Result.Fail("Cannot book a session that has already started.");

                var hasActiveMembership = await _unitOfWork.MembershipRepository
                    .AnyAsync(m => m.MemberId == model.MemberId && m.CreatedAt <= now && m.EndDate > now, ct);
                if (!hasActiveMembership)
                    return Result.Fail("Member does not have an active membership.");

                // Prevent double-booking the same member into the same session.
                var alreadyBooked = await _unitOfWork.BookingRepository
                    .AnyAsync(b => b.SessionId == model.SessionId && b.MemberId == model.MemberId, ct);
                if (alreadyBooked)
                    return Result.Fail("Member is already booked for this session.");

                var booked = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(model.SessionId, ct);
                if (booked >= session.Capacity)
                    return Result.Fail("Session is full.");

                _unitOfWork.BookingRepository.Add(new BookingEntity
                {
                    MemberId = model.MemberId,
                    SessionId = model.SessionId,
                    IsAttended = false,
                    CreatedAt = now,
                });

                var result = await _unitOfWork.SaveChangesAsync(ct);
                if (result <= 0)
                    return Result.Fail("Failed To Book Session");

                await transaction.CommitAsync(ct);
                return Result.Ok();
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync(ct);
                return Result.Fail("Booking could not be completed due to a concurrent update.");
            }
        }
        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = (await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategoryAsync(x => x.EndDate >= DateTime.Now, ct)).ToList();
            if (sessions.Count == 0) return Enumerable.Empty<SessionViewModel>();

            var bookedCounts = await _unitOfWork.SessionRepository
                .GetBookedSlotCountsBySessionIdsAsync(sessions.Select(s => s.Id), ct);

            var mappedSessions = _mapper.Map<List<SessionViewModel>>(sessions);
            foreach (var item in mappedSessions)
            {
                item.AvailableSlots = item.Capacity - bookedCounts.GetValueOrDefault(item.Id, 0);
            }
            return mappedSessions;
        }
        public async Task<IEnumerable<MemberForSessionViewModel>> GetMembersForUpcomingBySessionIdAsync(
         int sessionId, CancellationToken ct = default)
        {
            var bookings = await _unitOfWork.BookingRepository.GetBySessionIdAsync(sessionId, ct);
            return bookings.Select(b => new MemberForSessionViewModel
            {
                MemberId = b.MemberId,
                SessionId = sessionId,
                MemberName = b.Member.Name,
                BookingDate = b.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
            }).ToList();
        }
        public async Task<IEnumerable<MemberForSessionViewModel>> GetMembersForOngoingBySessionIdAsync(
         int sessionId, CancellationToken ct = default)
        {
            var bookings = await _unitOfWork.BookingRepository.GetBySessionIdAsync(sessionId, ct);
            return bookings.Select(b => new MemberForSessionViewModel
            {
                MemberId = b.MemberId,
                SessionId = sessionId,
                MemberName = b.Member.Name,
                BookingDate = b.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                IsAttended = b.IsAttended,
            }).ToList();
        }
        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(int sessionId, CancellationToken ct = default)
        {
            var booking = await _unitOfWork.BookingRepository
                                             .GetAllAsync(x => x.SessionId == sessionId);

            var bookedMemberIds = booking.Select(x => x.MemberId);

            var availableMembers = await _unitOfWork.GetRepository<MemberEntity>()
                                              .GetAllAsync(x => !bookedMemberIds.Contains(x.Id));

            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(availableMembers);
        }
    }
}

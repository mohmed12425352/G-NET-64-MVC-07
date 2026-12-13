using PowerFitness.BLL.Common;
using PowerFitness.BLL.Services.Interfaces;
using PowerFitness.BLL.ViewModels.SessionViewModels;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Repositories.Interfaces;

namespace PowerFitness.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SessionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = (await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategoryAsync(ct: ct)).ToList();
            if (sessions.Count == 0)
                return Enumerable.Empty<SessionViewModel>();

            var bookedCounts = await _unitOfWork.SessionRepository
                .GetBookedSlotCountsBySessionIdsAsync(sessions.Select(s => s.Id), ct);

            return sessions
                .Select(session => MapToSessionViewModel(session, bookedCounts.GetValueOrDefault(session.Id, 0)))
                .ToList();
        }

        public async Task<SessionViewModel?> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetSessionWithTrainerAndCategoryAsync(sessionId, ct);
            if (session is null)
                return null;

            var bookedCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
            return MapToSessionViewModel(session, bookedCount);
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.GetRepository<SessionEntity>().GetByIdAsync(sessionId, ct);
            if (session is null || !await IsSessionValidForUpdatingAsync(session, ct))
                return null;

            return new UpdateSessionViewModel
            {
                Description = session.Description,
                StartDate = session.StartDate,
                EndDate = session.EndDate,
                TrainerId = session.TrainerId
            };
        }

        public async Task<Result> CreateSessionAsync(CreateSessionViewModel createSession, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<TrainerEntity>().GetByIdAsync(createSession.TrainerId, ct);
            if (trainer is null)
                return Result.Fail("Selected trainer was not found.");

            var category = await _unitOfWork.GetRepository<CategoryEntity>().GetByIdAsync(createSession.CategoryId, ct);
            if (category is null)
                return Result.Fail("Selected category was not found.");

            if (createSession.StartDate >= createSession.EndDate || createSession.StartDate <= DateTime.Now)
                return Result.Fail("Start date must be in the future and before end date.");

            if (createSession.Capacity < 1 || createSession.Capacity > 25)
                return Result.Fail("Capacity must be between 1 and 25.");

            if (!string.Equals(trainer.Specialties.ToString(), category.CategoryName, StringComparison.OrdinalIgnoreCase))
                return Result.Fail("Trainer specialty must match the selected session category.");

            var session = new SessionEntity
            {
                Description = createSession.Description,
                Capacity = createSession.Capacity,
                StartDate = createSession.StartDate,
                EndDate = createSession.EndDate,
                TrainerId = createSession.TrainerId,
                CategoryId = createSession.CategoryId,
                CreatedAt = DateTime.Now
            };

            _unitOfWork.GetRepository<SessionEntity>().Add(session);
            var affectedRows = await _unitOfWork.SaveChangesAsync(ct);

            return affectedRows > 0 ? Result.Ok() : Result.Fail("Failed to create session.");
        }

        public async Task<Result> UpdateSessionAsync(int sessionId, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            var repo = _unitOfWork.GetRepository<SessionEntity>();
            var session = await repo.GetByIdAsync(sessionId, ct);
            if (session is null)
                return Result.Fail("Session not found.");

            if (!await IsSessionValidForUpdatingAsync(session, ct))
                return Result.Fail("Cannot update a session that has already started or has bookings.");

            var trainer = await _unitOfWork.GetRepository<TrainerEntity>().GetByIdAsync(updateSession.TrainerId, ct);
            if (trainer is null)
                return Result.Fail("Selected trainer was not found.");

            var category = await _unitOfWork.GetRepository<CategoryEntity>().GetByIdAsync(session.CategoryId, ct);
            if (category is null || !string.Equals(trainer.Specialties.ToString(), category.CategoryName, StringComparison.OrdinalIgnoreCase))
                return Result.Fail("Trainer specialty must match the session category.");

            if (updateSession.StartDate >= updateSession.EndDate || updateSession.StartDate <= DateTime.Now)
                return Result.Fail("Start date must be in the future and before end date.");

            session.Description = updateSession.Description;
            session.StartDate = updateSession.StartDate;
            session.EndDate = updateSession.EndDate;
            session.TrainerId = updateSession.TrainerId;
            session.UpdatedAt = DateTime.Now;

            repo.Update(session);
            var affectedRows = await _unitOfWork.SaveChangesAsync(ct);

            return affectedRows > 0 ? Result.Ok() : Result.Fail("Failed to update session.");
        }

        public async Task<Result> RemoveSessionAsync(int sessionId, CancellationToken ct = default)
        {
            var repo = _unitOfWork.GetRepository<SessionEntity>();
            var session = await repo.GetByIdAsync(sessionId, ct);
            if (session is null)
                return Result.Fail("Session not found.");

            if (session.EndDate > DateTime.Now)
                return Result.Fail("Cannot delete a session before it has ended.");

            var bookedCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(sessionId, ct);
            if (bookedCount > 0)
                return Result.Fail("Cannot delete a session that has bookings.");

            repo.Delete(session);
            var affectedRows = await _unitOfWork.SaveChangesAsync(ct);

            return affectedRows > 0 ? Result.Ok() : Result.Fail("Failed to delete session.");
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.GetRepository<TrainerEntity>().GetAllAsync(ct: ct);
            return trainers.Select(t => new TrainerSelectViewModel
            {
                Id = t.Id,
                Name = t.Name
            }).ToList();
        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetCategoriesForDropDownAsync(CancellationToken ct = default)
        {
            var categories = await _unitOfWork.GetRepository<CategoryEntity>().GetAllAsync(ct: ct);
            return categories.Select(c => new CategorySelectViewModel
            {
                Id = c.Id,
                CategoryName = c.CategoryName
            }).ToList();
        }

        private async Task<bool> IsSessionValidForUpdatingAsync(SessionEntity session, CancellationToken ct = default)
        {
            if (session.StartDate <= DateTime.Now)
                return false;

            var booked = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
            return booked == 0;
        }

        private static SessionViewModel MapToSessionViewModel(SessionEntity session, int bookedCount)
        {
            return new SessionViewModel
            {
                Id = session.Id,
                Description = session.Description,
                Capacity = session.Capacity,
                StartDate = session.StartDate,
                EndDate = session.EndDate,
                TrainerName = session.Trainer?.Name ?? string.Empty,
                CategoryName = session.Category?.CategoryName ?? string.Empty,
                AvailableSlots = session.Capacity - bookedCount
            };
        }
    }
}

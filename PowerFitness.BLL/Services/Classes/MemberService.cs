using PowerFitness.BLL.Common;
using PowerFitness.BLL.Services.AttachmentService;
using PowerFitness.BLL.Services.Interfaces;
using PowerFitness.BLL.ViewModels.MemberViewModels;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Repositories.Interfaces;

namespace PowerFitness.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IUnitOfWork unitOfWork, IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _attachmentService = attachmentService;
        }

        public async Task<Result> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var repo = _unitOfWork.GetRepository<MemberEntity>();

            if (await repo.AnyAsync(m => m.Email == model.Email, ct))
                return Result.Fail("A member with this email already exists.");
            if (await repo.AnyAsync(m => m.Phone == model.Phone, ct))
                return Result.Fail("A member with this phone number already exists.");

            var photo = await _attachmentService.UploadAsync(model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName, "MembersPictures", ct);
            if (string.IsNullOrEmpty(photo))
                return Result.Validation("Profile photo upload failed (check file type and size).");

            var member = new MemberEntity
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Photo = photo,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    City = model.City,
                    Street = model.Street
                },
                HealthRecord = new HealthRecordEntity
                {
                    Height = model.HealthRecordViewModel.Height,
                    Weight = model.HealthRecordViewModel.Weight,
                    BloodType = model.HealthRecordViewModel.BloodType,
                    Note = model.HealthRecordViewModel.Note
                }
            };

            repo.Add(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            if (result == 0)
            {
                if (!string.IsNullOrEmpty(member.Photo))
                    _attachmentService.Delete(member.Photo, "MembersPictures");
                return Result.Fail("Failed to create member.");
            }

            return Result.Ok();
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<MemberEntity>().GetAllAsync(ct: ct);
            return members.Select(MapToViewModel).ToList();
        }

        public async Task<MemberViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<MemberEntity>().GetByIdAsync(memberId, ct);
            if (member is null) return null;

            var viewModel = MapToViewModel(member);

            var now = DateTime.Now;
            var activeMembership = await _unitOfWork.GetRepository<MembershipEntity>()
                .FirstOrDefaultAsync(mp => mp.MemberId == memberId && mp.CreatedAt <= now && mp.EndDate >= now, ct: ct);

            if (activeMembership is not null)
            {
                var activePlan = await _unitOfWork.GetRepository<PlanEntity>().GetByIdAsync(activeMembership.PlanId, ct);
                viewModel.PlanName = activePlan?.Name;
                viewModel.MembershipStartDate = activeMembership.CreatedAt.ToShortDateString();
                viewModel.MembershipEndDate = activeMembership.EndDate.ToShortDateString();
            }

            return viewModel;
        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberId, CancellationToken ct = default)
        {
            var record = await _unitOfWork.GetRepository<HealthRecordEntity>().FirstOrDefaultAsync(x => x.MemberId == memberId, ct: ct);
            if (record is null) return null;

            return new HealthRecordViewModel
            {
                Height = record.Height,
                Weight = record.Weight,
                BloodType = record.BloodType,
                Note = record.Note
            };
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<MemberEntity>().GetByIdAsync(memberId, ct);
            if (member is null) return null;

            return new MemberToUpdateViewModel
            {
                Name = member.Name,
                Photo = member.Photo,
                DateOfBirth = member.DateOfBirth,
                Gender = member.Gender,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address.BuildingNumber,
                City = member.Address.City,
                Street = member.Address.Street
            };
        }

        public async Task<Result> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var memberRepo = _unitOfWork.GetRepository<MemberEntity>();
            var member = await memberRepo.GetByIdAsync(memberId, ct);
            if (member is null) return Result.NotFound("Member not found.");

            var hasFutureSessions = await _unitOfWork.BookingRepository
                .AnyAsync(b => b.MemberId == memberId && b.Session.StartDate > DateTime.Now, ct);
            if (hasFutureSessions)
                return Result.Fail("Cannot delete a member with upcoming sessions.");

            memberRepo.Delete(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);

            if (result > 0)
            {
                if (!string.IsNullOrEmpty(member.Photo))
                    _attachmentService.Delete(member.Photo, "MembersPictures");
                return Result.Ok();
            }

            return Result.Fail("Failed to delete member.");
        }

        public async Task<Result> UpdateMemberDetailsAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            var repo = _unitOfWork.GetRepository<MemberEntity>();
            var member = await repo.GetByIdAsync(id, ct);
            if (member is null) return Result.NotFound("Member not found.");

            if (await repo.AnyAsync(m => m.Email == model.Email && m.Id != id, ct))
                return Result.Fail("Another member is already using this email.");
            if (await repo.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct))
                return Result.Fail("Another member is already using this phone number.");

            if (model.PhotoFile is not null)
            {
                await using var stream = model.PhotoFile.OpenReadStream();
                var uploaded = await _attachmentService.UploadAsync(stream, model.PhotoFile.FileName, "MembersPictures", ct);
                if (string.IsNullOrEmpty(uploaded))
                    return Result.Fail("Failed to upload photo.");
                if (!string.IsNullOrEmpty(member.Photo))
                    _attachmentService.Delete(member.Photo, "MembersPictures");
                member.Photo = uploaded;
            }

            member.Name = model.Name;
            member.DateOfBirth = model.DateOfBirth;
            member.Gender = model.Gender;
            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Address.BuildingNumber = model.BuildingNumber;
            member.Address.City = model.City;
            member.Address.Street = model.Street;
            member.UpdatedAt = DateTime.Now;

            repo.Update(member);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to update member.");
        }

        public async Task<Result> UpdateHealthRecordAsync(int memberId, HealthRecordViewModel model, CancellationToken ct = default)
        {
            var repo = _unitOfWork.GetRepository<HealthRecordEntity>();
            var record = await repo.FirstOrDefaultAsync(x => x.MemberId == memberId, ct: ct);
            if (record is null) return Result.NotFound("Health record not found.");

            record.Height = model.Height;
            record.Weight = model.Weight;
            record.BloodType = model.BloodType;
            record.Note = model.Note;
            record.UpdatedAt = DateTime.Now;

            repo.Update(record);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to update health record.");
        }

        private static MemberViewModel MapToViewModel(MemberEntity member) => new()
        {
            Id = member.Id,
            Photo = member.Photo,
            Name = member.Name,
            Email = member.Email,
            Phone = member.Phone,
            Gender = member.Gender.ToString(),
            DateOfBirth = member.DateOfBirth.ToShortDateString(),
            Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"
        };
    }
}

using PowerFitness.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace PowerFitness.DAL.Data.DataSeed
{
	public static class IdentityDataSeeding
	{
		public static async Task SeedAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ILogger logger, CancellationToken ct = default)
		{
			try
			{
				bool HasUsers = userManager.Users.Any();
				bool HasRoles = roleManager.Roles.Any();

				if (HasUsers && HasRoles) return;
				if (!HasRoles)
				{
					var Roles = new List<IdentityRole>()
					{
						new IdentityRole() { Name = "SuperAdmin" },
						new IdentityRole() { Name = "Admin" }
					};

					foreach (var roleName in Roles.Select(R => R.Name))
					{
						if (!await roleManager.RoleExistsAsync(roleName!))
						{
							var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName!));
							if (!roleResult.Succeeded)
								logger.LogError("Failed to create role {Role}: {Errors}", roleName,
									string.Join("; ", roleResult.Errors.Select(e => e.Description)));
						}
					}
				}
				if (!HasUsers)
				{
					var MainAdmin = new ApplicationUser()
					{
						FirstName = "Mohmed",
						LastName = "Shalaby",
						UserName = "MohmedShalaby",
						Email = "mohmedshalaby@powerfitness.com",
						PhoneNumber = "01222752276"
					};

					var mainResult = await userManager.CreateAsync(MainAdmin, "Power@2026!");
					if (mainResult.Succeeded)
					{
						await userManager.AddToRoleAsync(MainAdmin, "SuperAdmin");
					}
					else
					{
						logger.LogError("Failed to create seed SuperAdmin: {Errors}", string.Join("; ", mainResult.Errors.Select(e => e.Description)));
					}

					var StaffAdmin = new ApplicationUser()
					{
						FirstName = "Power",
						LastName = "Staff",
						UserName = "PowerStaff",
						Email = "staff@powerfitness.com",
						PhoneNumber = "01000000000"
					};

					var createResult = await userManager.CreateAsync(StaffAdmin, "Staff@2026!");
					if (!createResult.Succeeded)
					{
						logger.LogError("Failed to create seed Admin: {Errors}", string.Join("; ", createResult.Errors.Select(e => e.Description)));
						return;
					}
					await userManager.AddToRoleAsync(StaffAdmin, "Admin");
					logger.LogInformation($"Seeded Admin {StaffAdmin.Email}");
				}
				return;
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Identity seeding failed.");
				throw;
			}
		}
	}
}

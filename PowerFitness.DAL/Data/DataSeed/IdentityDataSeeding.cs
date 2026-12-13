using PowerFitness.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace PowerFitness.DAL.Data.DataSeed
{
	public static class IdentityDataSeeding
	{
		public static async Task SeedAsync(
			RoleManager<IdentityRole> roleManager,
			UserManager<ApplicationUser> userManager,
			IConfiguration configuration,
			ILogger logger,
			CancellationToken ct = default)
		{
			try
			{
				string[] requiredRoles = ["SuperAdmin", "Admin"];
				foreach (var roleName in requiredRoles)
				{
					if (!await roleManager.RoleExistsAsync(roleName))
					{
						var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
						if (!roleResult.Succeeded)
						{
							logger.LogError("Failed to create role {Role}: {Errors}", roleName,
								string.Join("; ", roleResult.Errors.Select(e => e.Description)));
						}
					}
				}

				await EnsureUserWithRoleAsync(
					userManager,
					logger,
					email: "mohmedshalaby@powerfitness.com",
					userName: "MohmedShalaby",
					firstName: "Mohmed",
					lastName: "Shalaby",
					phoneNumber: "01222752276",
					role: "SuperAdmin",
					password: configuration["SeedUsers:SuperAdminPassword"]
						?? Environment.GetEnvironmentVariable("POWERFITNESS_SUPERADMIN_PASSWORD"));

				await EnsureUserWithRoleAsync(
					userManager,
					logger,
					email: "staff@powerfitness.com",
					userName: "PowerStaff",
					firstName: "Power",
					lastName: "Staff",
					phoneNumber: "01000000000",
					role: "Admin",
					password: configuration["SeedUsers:AdminPassword"]
						?? Environment.GetEnvironmentVariable("POWERFITNESS_ADMIN_PASSWORD"));
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "Identity seeding failed.");
				throw;
			}
		}

		private static async Task EnsureUserWithRoleAsync(
			UserManager<ApplicationUser> userManager,
			ILogger logger,
			string email,
			string userName,
			string firstName,
			string lastName,
			string phoneNumber,
			string role,
			string? password)
		{
			var user = await userManager.FindByEmailAsync(email);
			if (user is null)
			{
				if (string.IsNullOrWhiteSpace(password))
				{
					logger.LogWarning("Skipping seed user {Email}: configure password via User Secrets or environment variable.", email);
					return;
				}

				user = new ApplicationUser
				{
					FirstName = firstName,
					LastName = lastName,
					UserName = userName,
					Email = email,
					PhoneNumber = phoneNumber
				};

				var createResult = await userManager.CreateAsync(user, password);
				if (!createResult.Succeeded)
				{
					logger.LogError("Failed to create seed user {Email}: {Errors}", email,
						string.Join("; ", createResult.Errors.Select(e => e.Description)));
					return;
				}
			}

			if (!await userManager.IsInRoleAsync(user, role))
			{
				var roleResult = await userManager.AddToRoleAsync(user, role);
				if (!roleResult.Succeeded)
				{
					logger.LogError("Failed to assign role {Role} to {Email}: {Errors}", role, email,
						string.Join("; ", roleResult.Errors.Select(e => e.Description)));
				}
			}
		}
	}
}

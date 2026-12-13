using PowerFitness.BLL.ViewModels.AccountViewModels;
using PowerFitness.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace PowerFitness.PL.Controllers
{
	public class AccountController : Controller
	{
		private readonly SignInManager<ApplicationUser> _signInManager;
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly ILogger<AccountController> _logger;

		public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager, ILogger<AccountController> logger)
		{
			_signInManager = signInManager;
			_userManager = userManager;
			_logger = logger;
		}

		[HttpGet]
		public IActionResult Login()
		{
			if (User.Identity?.IsAuthenticated ?? false)
				return RedirectToAction("Index", "Home");
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct = default)
		{
			if (!ModelState.IsValid) return View(model);

			var UserFound = await _userManager.FindByEmailAsync(model.Email);
			if (UserFound is null)
			{
				ModelState.AddModelError("InvalidLogin", "Invalid Email Or Password");
				return View(model);
			}

			var Result = await _signInManager.PasswordSignInAsync(UserFound, model.Password, model.RememberMe, true);

			if (Result.IsLockedOut)
			{
				ModelState.AddModelError("InvalidLogin", "Account Locked Out Try Again Later");
				return View(model);
			}
			if (Result.IsNotAllowed)
			{
				ModelState.AddModelError("InvalidLogin", "Your Account Is Not Allowed");
				return View(model);
			}
			if (!Result.Succeeded)
			{
				ModelState.AddModelError("InvalidLogin", "Invalid Email Or Password");
				return View(model);
			}

			return RedirectToAction("Index", "Home");
		}

		[Authorize]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Logout()
		{
			await _signInManager.SignOutAsync();
			return RedirectToAction(nameof(Login));
		}

		[HttpGet]
		public IActionResult AccessDenied()
		{
			return View();
		}
	}
}

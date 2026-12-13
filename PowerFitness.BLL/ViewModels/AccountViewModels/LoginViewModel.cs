using System.ComponentModel.DataAnnotations;

namespace PowerFitness.BLL.ViewModels.AccountViewModels
{
	public class LoginViewModel
	{
		[Required(ErrorMessage = "Email is Required")]
		public string Email { get; set; } = default!;

		[Required(ErrorMessage = "Password is Required")]
		[DataType(DataType.Password)]
		public string Password { get; set; } = default!;

		public bool RememberMe { get; set; }
	}
}

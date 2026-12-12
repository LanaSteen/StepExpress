using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace StepExpress.Domain.Models.DTOs.UserDTOs
{
	public class RegisterDTO
	{
		[Required]
		[EmailAddress]
		public string Email { get; set; }
		[Required]
		public string PasswordHash { get; set; }

		[Required]
		[Compare("PasswordHash", ErrorMessage = "Passwords do not match.")]
		public string ConfirmPassword { get; set; }
	}
}

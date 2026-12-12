using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace StepExpress.Domain.Models.DTOs.UserDTOs
{
	public class LoginDTO
	{
		[Required]
		public string Email { get; set; }
		[Required]
		public string PasswordHash { get; set; }
	
	}
}

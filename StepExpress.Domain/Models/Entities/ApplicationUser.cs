using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace StepExpress.Domain.Models.Entities
{
	public class ApplicationUser : IdentityUser
	{
		public string? RefreshToken { get; set; }
		public DateTime? RefreshTokenExpireTime { get; set; }

	}
}

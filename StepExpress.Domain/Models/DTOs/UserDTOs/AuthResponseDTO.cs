using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Models.DTOs.UserDTOs
{
	public class AuthResponseDTO
	{
		public string Token { get; set; }

		public DateTime ExpiresAt { get; set; }

		public string RefreshToken { get; set; }
		public DateTime RefreshTokenExpireTime { get; set; }

		public string Message{ get; set; }
	} 
}

using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Models.DTOs.DriverDTOs
{
	public class DriverWithPhotoDTO
	{
		public int Id { get; set; }
		public string FirstName { get; set; }

		public string LastName { get; set; }

		public string Email { get; set; }

		public bool IsActive { get; set; }
		public string? PhotoUrl { get; set; }
	}
}

using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Models.DTOs.DriverDTOs
{
	public class DriverDto
	{
		public int Id { get; set; }
		public string FirstName { get; set; }

		public string LastName { get; set; }

		public string Email { get; set; }

		public bool IsActive { get; set; }
	}
}

using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Models.Entities
{
	public class Driver
	{
		public int Id { get; set; }
		/// <summary>
		/// user first name
		/// </summary>
		public string FirstName { get; set; }
		
		public string LastName { get; set; }

		public string Email { get; set; }

		public bool IsActive { get; set; }

		public string? PhotoUrl { get; set; }

		public ICollection<Route> Routes { get; set; }

		public string? ApplicationUserId { get; set; }

		public ApplicationUser? ApplicationUser { get; set; }

		///todo migration  is not done


		//public int UserId { get; set; } // fk 

		//public ApplicationUser User { get; set; }  // navigation property
		/// many truck

	}
}





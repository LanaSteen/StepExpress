using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Models.DTOs.TruckDTOs
{
	public class TruckDTO
	{
		public int Id { get; set; }
		public string Make { get; set; }
		public string Model { get; set; }
		public int Year { get; set; }
		public string SerialNumber { get; set; }
		public double GrossWaight { get; set; }
		public bool IsAvailable { get; set; }
	}
}

using AutoMapper;
using StepExpress.Domain.Models.DTOs.TruckDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Profiles
{
	public class TruckProfile : Profile
	{

		public TruckProfile()
		{
			CreateMap<TruckDTO, Truck>();
			CreateMap<Truck, TruckDTO>();
			CreateMap<UpdateTruckDTO, Truck>().ReverseMap();
			CreateMap<CreateTruckDTO, Truck>().ReverseMap();
		}	
	
	}
}

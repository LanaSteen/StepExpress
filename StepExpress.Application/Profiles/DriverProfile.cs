using AutoMapper;
using StepExpress.Domain.Models.DTOs.DriverDTOs;
using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Profiles
{
	public class DriverProfile : Profile
	{
		public DriverProfile()
		{
			CreateMap<Driver, DriverDto>().ReverseMap();
			CreateMap<Driver, DriverWithPhotoDTO>().ReverseMap();
			CreateMap<CreateDriverDTO, Driver>().ReverseMap();
			CreateMap<UpdateDriverDTO, Driver>().ReverseMap();
		}

	}
}

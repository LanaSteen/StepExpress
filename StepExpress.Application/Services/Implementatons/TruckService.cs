using AutoMapper;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Application.Services.Implementatons
{
	public class TruckService : ITruckService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly ITruckRepository _truckRepository;
		public TruckService(
			IUnitOfWork unitOfWork,
			IMapper mapper,
			ITruckRepository truckRepository)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_truckRepository = truckRepository;
		}


	}
}

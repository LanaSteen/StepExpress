using StepExpress.Domain.Interfaces;
using StepExpress.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Infrastructure
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly StepExpressDbContext _context;
		public UnitOfWork(StepExpressDbContext context)
		{
			_context = context;
		}



		public async Task SaveChangesAsync(CancellationToken ct = default)
		{
			await _context.SaveChangesAsync(ct);
		}
	}
}

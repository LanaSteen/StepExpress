using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Interfaces
{
	public interface IUnitOfWork
	{
		Task SaveChangesAsync(CancellationToken ct =default);
	}
}

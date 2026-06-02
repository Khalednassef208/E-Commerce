using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Concrats;
using Domain.Models.ProductModule;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Persistence.DbContexts;

namespace Persistence.Repositories
{
	public class UnitWork : IUnitOfWork
	{
		private readonly AppDbContext _dbContext;

		private  readonly Dictionary<string, object> _RepoDictionay= [];
		public UnitWork(AppDbContext DbContext)
		{
			_dbContext = DbContext;
		}
		public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseModel<TKey>
		{
			var NameTEntity= typeof(TEntity).Name;
			//if (_RepoDictionay.ContainsKey(NameTEntity))
			//{
			//	return _RepoDictionay[NameTEntity] as IGenericRepository<TEntity, TKey>;
			//}
			if (_RepoDictionay.TryGetValue(NameTEntity, out object? valueRepo))
			{
				return (IGenericRepository<TEntity,TKey>)valueRepo;
			}
			else
			{

				var NewRepo = new GenericRepository<TEntity, TKey>(_dbContext);
				_RepoDictionay.Add(NameTEntity, NewRepo);
				return NewRepo;

			}

		}

		public async Task<int> SaveChangeAsync()
		{
		  return  await	_dbContext.SaveChangesAsync();
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Concrats;
using Domain.Models.ProductModule;
using Microsoft.EntityFrameworkCore;
using Persistence.DbContexts;
using Presentation;


namespace Persistence.Repositories
{
	public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey>
							   where TEntity : BaseModel<TKey>
	{
		private readonly AppDbContext _dbContext;

		public GenericRepository(AppDbContext DbContext)
		{
			_dbContext = DbContext;
		}


		public void Add(TEntity entity)
		{
		  //int result =    await 	_dbContext.AddAsync(entity);
		  _dbContext.Add(entity);	
		}

		public void Delete(TEntity entity)
		{

		    	_dbContext.Remove(entity);
		}

		public async Task<IEnumerable<TEntity>> GetAllAsync()
		{
			var entities =      await   _dbContext.Set<TEntity>().ToListAsync();	
			return entities;
		}

	

		public async Task<TEntity?> GetByIdAsync(TKey id)
		{
			 var entity=await  _dbContext.Set<TEntity>().FindAsync(id);
			return entity;
		}

	

		public void Update(TEntity entity)
		{
			
			_dbContext.Update(entity);
		}


		//                    Specification 
		public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> Specification)
		{
		   return await	SpecificationEvalutor.CreateQuery(_dbContext.Set<TEntity>(), Specification).FirstOrDefaultAsync();
		}



		public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification)
		{

		   return await	SpecificationEvalutor.CreateQuery(_dbContext.Set<TEntity>(), specification).ToListAsync();
		}
	}


}

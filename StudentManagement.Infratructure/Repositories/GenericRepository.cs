using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Constract.Presistence;
using StudentManagement.Domain.Comman;
using StudentManagement.Infratructure.Comman;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace StudentManagement.Infratructure.Repositories
{
    public class GenericRepository<T> : Application.Constract.Presistence.GenericRepository<T> where T : BaseModel
    {
        protected readonly ApplicationDbContext _dbContext;
        public GenericRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Create(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
        }

        public async Task Delete(T entity)
        {
            _dbContext.Set<T>().Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbContext.Set<T>().AsNoTracking().ToListAsync();
        }

        public async Task<T> GetByIdAsync(Guid id)
        { 
            return await _dbContext.Set<T>().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        }


    }
}

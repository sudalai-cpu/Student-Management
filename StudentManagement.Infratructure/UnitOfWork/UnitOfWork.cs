using Microsoft.EntityFrameworkCore;
using StudentManagement.Application.Constract.Presistence;
using StudentManagement.Domain.Models;
using StudentManagement.Infratructure.Comman;
using StudentManagement.Infratructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;


namespace StudentManagement.Infratructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        protected readonly ApplicationDbContext _dbContext;

        

        public UnitOfWork(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;

            Department = new DepartmentRepository(dbContext);
        }



        public IDepartmentRepository Department { get; }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        public async Task SaveAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}

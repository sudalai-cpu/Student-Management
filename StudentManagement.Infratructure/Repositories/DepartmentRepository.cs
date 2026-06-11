using StudentManagement.Application.Constract.Presistence;
using StudentManagement.Domain.Models;
using StudentManagement.Infratructure.Comman;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace StudentManagement.Infratructure.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            
        }

        public async Task Update(Department department)
        {
            var objFromDb = await _dbContext.Department.FirstOrDefaultAsync(x=> x.Id == department.Id);

            if(objFromDb != null)
            {
               objFromDb.Name = department.Name;

                if(department.Logo != null)
                {
                    objFromDb.Logo = department.Logo; 
                }

                _dbContext.Department.Update(objFromDb);
            }
        }
    }
}

using StudentManagement.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagement.Application.Constract.Presistence
{
    public interface IDepartmentRepository : GenericRepository<Department>
    {
        Task Update(Department department);
    }
}

using StudentManagement.Domain.Comman;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagement.Application.Constract.Presistence
{
    public interface GenericRepository<T> where T : BaseModel
    {
        Task Create(T entity);

        Task Delete(T entity);

        Task<List<T>> GetAllAsync();

        Task<T> GetByIdAsync(Guid Id);

    }
}

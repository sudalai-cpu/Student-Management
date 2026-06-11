using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace StudentManagement.Application.Constract.Presistence
{
    public interface IUnitOfWork : IDisposable
    {
        public IDepartmentRepository Department { get; }


        Task SaveAsync();
    }
}

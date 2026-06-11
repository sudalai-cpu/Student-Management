using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace StudentManagement.Domain.Comman
{
    public class BaseModel
    {
        [Key]
        public Guid Id { get; set; }

 
    }
}

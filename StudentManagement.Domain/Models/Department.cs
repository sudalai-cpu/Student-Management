using StudentManagement.Domain.Comman;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace StudentManagement.Domain.Models
{
    public class Department : BaseModel
    {
        

        [Required]
        public string Name { get; set; }


        [Display(Name = "Department Logo")]
        public string? Logo { get; set; }

    }
}

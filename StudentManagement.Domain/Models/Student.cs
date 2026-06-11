using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagement.Domain.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int Age { get; set; }

        public string Department { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }


    }
}

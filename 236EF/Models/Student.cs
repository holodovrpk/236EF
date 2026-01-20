using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _236EF.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FIO { get; set; }
        [MaxLength(20)]
        public string Phone { get; set; }
        [MaxLength(100)]
        public string Email { get; set; }
        public int YearOfB { get; set; }
        public int GroupId { get; set; }
        public Group Group { get; set; }
    }
}

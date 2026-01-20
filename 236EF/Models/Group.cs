using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _236EF.Models
{
    public class Group
    {
        public int GroupId { get; set; }
        [Required, MaxLength(50)]
        public string Name { get; set; }
        [MaxLength(50)]
        public string? Curator { get; set; }
        [Range(1,4)]
        public int Curse { get; set; }

        public ICollection<Student> Students { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cleaners.Models
{
    public class EmployerCleanTask
    {
        public int Id { get; set; }
        public Employer employer { get; set; }
        public CleanTask cleanTask { get; set; }
    }
}

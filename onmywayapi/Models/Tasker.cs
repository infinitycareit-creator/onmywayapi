using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace onmywayapi.Models
{
    public class Tasker
    {
        public int TaskerId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string ServiceCategory { get; set; }
        public decimal HourlyRate { get; set; }
        public string Bio { get; set; }
        public string PhotoPath { get; set; }


    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Domain.Model
{
    public class enrollment:Base
    {
        public int userid { get; set; }
        public int courseid { get; set; }
        public DateTime  startdate { get; set; }
        public DateTime enddate { get; set; }
        public decimal  price { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace School.Domain.Model
{
    public class Base
    {
        public int id { get; set; }
        public DateTime createdat { get; set; }

        public DateTime  modifiedat { get; set; }
    }
}

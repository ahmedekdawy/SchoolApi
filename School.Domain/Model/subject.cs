using System;
using System.Collections.Generic;
using System.Text;

namespace School.Domain.Model
{
    public class subject:Base
    {
        public string  name { get; set; }
        public string description { get; set; }
        public bool direction { get; set; }
        public int gradeid { get; set; }
        public grade grade { get; set; }
    }
}

using School.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Domain.Model
{
    public class question:Base
    {
        public string title { get; set; }
        public string content { get; set; }
        public string filepath { get; set; }
        public questiontype type { get; set; }

    }
}

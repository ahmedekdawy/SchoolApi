using System;
using System.Collections.Generic;
using System.Text;

namespace School.Domain.Model
{
    public class exam:Base
    {
        public string  title { get; set; }
        public int courseid { get; set; }
        public int teacherid { get; set; }
        public DateTime examstartdate { get; set; }
        public DateTime examenddate { get; set; }    

    }
}

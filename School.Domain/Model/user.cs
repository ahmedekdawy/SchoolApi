using School.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Domain.Model
{
    public class user: Base
    {
        public string fullname { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public UserType type { get; set; }
        public int parentid { get; set; }
        public string  mobile { get; set; }

    }
}

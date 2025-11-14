using School.Domain.Enum;

namespace School.Domain.Model
{
    public class course:Base
    {
        public string name { get; set; }

        public string description { get; set; }
        public int subjectid { get; set; }
        public TermEnum TermId { get; set; }
    }
}

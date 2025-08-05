using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CHECKER_MAKER_APP.DAL
{
    [Table("Maker")]
    public class Maker
    {

        [Key]
        public int EmpId { get; set; }
        public string? EmpCode { get; set; }
        public string? EmpName { get; set; }
        public string? PhoneNo { get; set; }
        public string? Email { get; set; }
        public string? Dob { get; set; }
        public string? deptname { get; set; }
        public string? status { get; set; }
        public string? reason { get; set; }
    }
}

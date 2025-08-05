using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CHECKER_MAKER_APP.DAL
{
    [Table("department")]
    public class department
    {
        [Key]
        public string? deptname { get; set; }

    }
}

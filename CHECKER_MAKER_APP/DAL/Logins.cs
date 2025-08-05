using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CHECKER_MAKER_APP.DAL
{
    [Table("Logins")]
    public class Logins
    {
        [Key]
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string role { get; set; }

    }
}

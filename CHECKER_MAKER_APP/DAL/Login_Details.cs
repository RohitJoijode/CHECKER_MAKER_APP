using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CHECKER_MAKER_APP.DAL
{
    [Table("Login_Details")]
    public class Login_Details
    {
        [Key]
        public string Id { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string Roles { get; set; }
    }
}

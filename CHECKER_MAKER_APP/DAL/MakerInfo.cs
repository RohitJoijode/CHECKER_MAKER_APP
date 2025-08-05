using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CHECKER_MAKER_APP.DAL
{
    #region MakerInfo

    [Table("MakerInfo")]
    public class MakerInfo
    {
        [Key]
        public int id { get; set; }
        public string? Name { get; set; }
        public string? Dept { get; set; }
        public DateTime? Dob { get; set; }
        public DateTime? Doj { get; set; }
        public string? Designation { get; set; }
        public long? MobNo { get; set; }
        public string? Status { get; set; }
        public string? Reason { get; set; }
    }
    #endregion
}

using System.ComponentModel.DataAnnotations;

namespace CHECKER_MAKER_APP.BRIDGE
{
    public class MakerInfo
    {
        public int? id { get; set; }
        public string? Name { get; set; }
        public string? Dept { get; set; }
        public DateTime? Dob { get; set; }
        public DateTime? Doj { get; set; }
        public string? Designation { get; set; }
        public long? MobNo { get; set; }
        public string? Status { get; set; }
        public string? Reason { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace CHECKER_MAKER_APP.BRIDGE
{
    public class LogInModel
    {
            public int Id { get; set; }
            public string UserName { get; set; }
            public string Password { get; set; }
            public string role { get; set; }
            public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }
}

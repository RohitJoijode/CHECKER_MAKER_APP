namespace CHECKER_MAKER_APP.BRIDGE
{
    public class ResponseList<T>
    {
        public List<T>? DataList { get; set; }

        public string? Message { get; set; }

        public bool IsSuccess { get; set; }
    }
}

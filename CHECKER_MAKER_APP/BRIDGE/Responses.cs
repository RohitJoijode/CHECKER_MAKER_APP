namespace CHECKER_MAKER_APP.BRIDGE
{
    public class Responses<T>
    {
        public T? DataList { get; set; }

        public string? Message { get; set; }

        public bool IsSuccess { get; set; }
    }
}

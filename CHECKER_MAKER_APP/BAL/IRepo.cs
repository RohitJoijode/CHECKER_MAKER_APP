using CHECKER_MAKER_APP.BRIDGE;

namespace CHECKER_MAKER_APP.BAL
{
    public interface IRepo
    {
        public Response SaveMakersData(MakerInfo MakerInfoObj);
        public Response EditMakersData(MakerInfo MakerInfoObj);

        public Response DeleteMakersData(string Id);
        public Response CheckerApproved(string Id);
    }
}

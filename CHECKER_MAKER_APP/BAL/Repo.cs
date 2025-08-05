using CHECKER_MAKER_APP.BRIDGE;
using CHECKER_MAKER_APP.DAL;
using CHECKER_MAKER_APP.DbEngine;
using Microsoft.EntityFrameworkCore;
using MakerInfo = CHECKER_MAKER_APP.BRIDGE.MakerInfo;

namespace CHECKER_MAKER_APP.BAL
{
    public class Repo : IRepo 
    {
        private readonly DBEngine dbEngine;
        public Repo(DBEngine DbEngine)
        {
            dbEngine = DbEngine;
        }

        public Response SaveMakersData(CHECKER_MAKER_APP.BRIDGE.MakerInfo MakerInfoObj)
        {
            Response ResponseObj = new Response();
            CHECKER_MAKER_APP.DAL.MakerInfo Obj = new CHECKER_MAKER_APP.DAL.MakerInfo();
            Obj.Name = MakerInfoObj.Name;
            Obj.Dept = MakerInfoObj.Dept;
            Obj.Designation = MakerInfoObj.Designation;
            Obj.Dob = MakerInfoObj.Dob;
            Obj.Doj = MakerInfoObj.Doj;
            Obj.Status = "Pending for Approval";
            Obj.MobNo = MakerInfoObj.MobNo;
            Obj.Reason = MakerInfoObj.Reason;
            dbEngine.MakerInfo.Add(Obj);
            dbEngine.SaveChanges();
            ResponseObj.IsSuccess = true;
            ResponseObj.Message = "Data Save Succefully !!!";
            return ResponseObj;
        }


        public Response EditMakersData(MakerInfo MakerInfoObj)
        {
            Response ResponseObj = new Response();
            CHECKER_MAKER_APP.DAL.MakerInfo Obj = new CHECKER_MAKER_APP.DAL.MakerInfo();
            Obj.id = Convert.ToInt32(MakerInfoObj.id);
            Obj.Name = MakerInfoObj.Name;
            Obj.Dept = MakerInfoObj.Dept;
            Obj.Designation = MakerInfoObj.Designation;
            Obj.Dob = MakerInfoObj.Dob;
            Obj.Doj = MakerInfoObj.Doj;
            Obj.Status = "Pending for Approval";
            Obj.MobNo = MakerInfoObj.MobNo;
            Obj.Reason = MakerInfoObj.Reason;
            
            dbEngine.Entry(Obj).State = EntityState.Modified;
            dbEngine.SaveChanges();
            
            ResponseObj.IsSuccess = true;
            ResponseObj.Message = "update Save Succefully !!!";
            return ResponseObj;
        }

        public Response DeleteMakersData(string Id)
        {
            Response ResponseObj = new Response();
            // Find the existing record
            var existingObj = dbEngine.MakerInfo.FirstOrDefault(x => x.id == Convert.ToInt64(Id));

            if (existingObj == null)
            {
                ResponseObj.IsSuccess = false;
                ResponseObj.Message = "Record not found!";
                return ResponseObj;
            }
            dbEngine.MakerInfo.Remove(existingObj);
            dbEngine.SaveChanges();
            ResponseObj.IsSuccess = true;
            ResponseObj.Message = "update Save Succefully !!!";
            return ResponseObj;
        }


        public Response CheckerApproved(string Id)
        {

            Response ResponseObj = new Response();
            // Find the existing record
            var MakerInfoObj = dbEngine.MakerInfo.AsNoTracking().FirstOrDefault(x => x.id == Convert.ToInt64(Id));

            CHECKER_MAKER_APP.DAL.MakerInfo Obj = new CHECKER_MAKER_APP.DAL.MakerInfo();
            Obj.id = Convert.ToInt32(Id);
            Obj.Name = MakerInfoObj?.Name;
            Obj.Dept = MakerInfoObj?.Dept;
            Obj.Designation = MakerInfoObj?.Designation;
            Obj.Dob = MakerInfoObj?.Dob;
            Obj.Doj = MakerInfoObj?.Doj;
            Obj.MobNo = MakerInfoObj?.MobNo;
            Obj.Reason = MakerInfoObj?.Reason;
            // Update only the necessary fields
            Obj.Status = "Approved";

            // Mark as modified and save changes
            dbEngine.Entry(Obj).State = EntityState.Modified;
            dbEngine.SaveChanges();

            ResponseObj.IsSuccess = true;
            ResponseObj.Message = "Status updated to Approved successfully!";
            return ResponseObj;
        }
    }
}

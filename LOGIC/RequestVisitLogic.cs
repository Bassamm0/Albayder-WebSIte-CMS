using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces;
using DAL;
using Entity;
using DAL.Functions;

namespace LOGIC
{
    public class RequestVisitLogic
    {
        DRequestVisit dRequestVisit = new DRequestVisit();
        public async Task<List<ERequestVisit>> getAllRequestVisit(EUser logeduser)
        {

            List<ERequestVisit> RequestVisit = new List<ERequestVisit>();
            if (logeduser.CompanyTypeId == 1 && (logeduser.UserRole.ToLower() == "administrator" || logeduser.UserRole.ToLower() == "manager" || logeduser.UserRole.ToLower() == "technicion"))
            {
                RequestVisit = dRequestVisit.getAllRequestVisit();
            }
            else if (logeduser.CompanyTypeId != 1 && logeduser.UserRole.ToLower() == "client manager")
            {
                RequestVisit = dRequestVisit.getAllOpenUserRequestVisit(logeduser.UserId);
            }


            return RequestVisit;
        }
       
        public async Task<List<ERequestVisit>> getAllOpenUserRequestVisit(int userId)
        {

            List<ERequestVisit> RequestVisit = dRequestVisit.getAllOpenUserRequestVisit(userId);

            return RequestVisit;
        }
        public async Task<List<ERequestVisit>> getAllClosedUserRequestVisit(int userId)
        {

            List<ERequestVisit> RequestVisit = dRequestVisit.getAllClosedUserRequestVisit(userId);

            return RequestVisit;
        }
        public async Task<ERequestVisit> getRequestVisitById(int id)
        {

            ERequestVisit RequestVisit = dRequestVisit.getSingleRequestVisit(id);

            return RequestVisit;
        }
        public async Task<Boolean> addRequestVisit(ERequestVisit newRequestVisit)
        {

            var resul = await dRequestVisit.addRequestVisit(newRequestVisit);

            if (resul.requestVisitId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updateRequestVisit(ERequestVisit RequestVisit)
        {


         
            var resul = await dRequestVisit.updateRequestVisit(RequestVisit);

            if (resul != null && resul.requestVisitId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deleteRequestVisit(int Id)
        {

            var resul = await dRequestVisit.deleteRequestVisit(Id);
            if (resul != null && resul.requestVisitId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removeRequestVisit(int id)
        {

            var resul = await dRequestVisit.removeRequestVisit(id);
            if (resul != null && resul.requestVisitId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> changeStatus(int requestVisitId, int statusId)
        {

            var resul = await dRequestVisit.changeStatus(requestVisitId, statusId);
            if (resul != null && resul.requestVisitId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

    }
}

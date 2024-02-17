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
    public class offerServiceLogic
    {
        DofferService dofferService = new DofferService();
        public async Task<List<EofferService>> getAllofferService()
        {

            List<EofferService> offerService = new List<EofferService>();

            offerService = dofferService.getAllofferService();



            return offerService;
        }
        public async Task<List<EofferService>> getofferServiceByCategory(int serviceCategoryId)
        {

            List<EofferService> offerService = new List<EofferService>();

            offerService = dofferService.getofferServiceByCategory(serviceCategoryId);



            return offerService;
        }


        public async Task<List<EserviceCategory>> getAllSeviceCategory()
        {

            DserviceCategory category = new DserviceCategory();
            List<EserviceCategory> serviceCategory = new List<EserviceCategory>();

            serviceCategory = category.getAllserviceCategory();



            return serviceCategory;
        }
        public async Task<EofferService> getofferServiceById(int id)
        {

            EofferService offerService = dofferService.getSingleofferService(id);

            return offerService;
        }
        public async Task<Boolean> addofferService(EofferService newofferService)
        {

            var resul = await dofferService.addofferService(newofferService);
            if (resul.offerServiceId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updateofferService(EofferService offerService)
        {

            var resul = await dofferService.updateofferService(offerService);
            if (resul != null && resul.offerServiceId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deleteofferService(int Id)
        {

            var resul = await dofferService.deleteofferService(Id);
            if (resul != null && resul.offerServiceId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removeofferService(int id)
        {

            var resul = await dofferService.removeofferService(id);
            if (resul != null && resul.offerServiceId > 0)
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

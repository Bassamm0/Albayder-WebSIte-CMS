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
    public class serviceCategoryLogic
    {
        DserviceCategory dserviceCategory = new DserviceCategory();
         


        public async Task<List<EserviceCategory>> getAllSeviceCategory()
        {

            DserviceCategory category = new DserviceCategory();
            List<EserviceCategory> serviceCategory = new List<EserviceCategory>();

            serviceCategory = category.getAllserviceCategory();



            return serviceCategory;
        }
        public async Task<EserviceCategory> getserviceCategoryById(int id)
        {

            EserviceCategory serviceCategory = dserviceCategory.getSingleserviceCategory(id);

            return serviceCategory;
        }
        public async Task<Boolean> addserviceCategory(EserviceCategory newserviceCategory)
        {

            var resul = await dserviceCategory.addserviceCategory(newserviceCategory);
            if (resul.serviceCategoryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updateserviceCategory(EserviceCategory serviceCategory)
        {

            var resul = await dserviceCategory.updateserviceCategory(serviceCategory);
            if (resul != null && resul.serviceCategoryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deleteserviceCategory(int Id)
        {

            var resul = await dserviceCategory.deleteserviceCategory(Id);
            if (resul != null && resul.serviceCategoryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removeserviceCategory(int id)
        {

            var resul = await dserviceCategory.removeserviceCategory(id);
            if (resul != null && resul.serviceCategoryId > 0)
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

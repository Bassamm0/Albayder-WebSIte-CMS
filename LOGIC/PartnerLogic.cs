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
    public class PartnerLogic
    {
        DPartner dPartner = new DPartner();



        public async Task<List<EPartner>> getAllSeviceCategory()
        {

            DPartner category = new DPartner();
            List<EPartner> Partner = new List<EPartner>();

            Partner = category.getAllPartner();



            return Partner;
        }
        public async Task<EPartner> getPartnerById(int id)
        {

            EPartner Partner = dPartner.getSinglePartner(id);

            return Partner;
        }
        public async Task<Boolean> addPartner(EPartner newPartner)
        {

            var resul = await dPartner.addPartner(newPartner);
            if (resul.PartnerId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updatePartner(EPartner Partner)
        {

            var resul = await dPartner.updatePartner(Partner);
            if (resul != null && resul.PartnerId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deletePartner(int Id)
        {

            var resul = await dPartner.deletePartner(Id);
            if (resul != null && resul.PartnerId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removePartner(int id)
        {

            var resul = await dPartner.removePartner(id);
            if (resul != null && resul.PartnerId > 0)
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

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
    public class supplierLogic
    {
        Dsupplier dsupplier = new Dsupplier();
        public async Task<List<Esupplier>> getAllsupplier(EUser logeduser)
        {

            List<Esupplier> supplier = new List<Esupplier>();

            supplier = dsupplier.getAllsupplier();



            return supplier;
        }

        public async Task<Esupplier> getsupplierById(int id)
        {

            Esupplier supplier = dsupplier.getSinglesupplier(id);

            return supplier;
        }
        public async Task<Boolean> addsupplier(Esupplier newsupplier)
        {

            var resul = await dsupplier.addsupplier(newsupplier);
            if (resul.supplierId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updatesupplier(Esupplier supplier)
        {

            var resul = await dsupplier.updatesupplier(supplier);
            if (resul != null && resul.supplierId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deletesupplier(int Id)
        {

            var resul = await dsupplier.deletesupplier(Id);
            if (resul != null && resul.supplierId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removesupplier(int id)
        {

            var resul = await dsupplier.removesupplier(id);
            if (resul != null && resul.supplierId > 0)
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

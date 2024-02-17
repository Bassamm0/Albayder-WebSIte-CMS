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
    public class newProductLogic
    {
        DnewProduct dnewProduct = new DnewProduct();
        public async Task<List<EnewProduct>> getAllnewProduct(EUser logeduser)
        {

            List<EnewProduct> newProduct = new List<EnewProduct>();

            newProduct = dnewProduct.getAllnewProduct();



            return newProduct;
        }

        public async Task<EnewProduct> getnewProductById(int id)
        {

            EnewProduct newProduct = dnewProduct.getSinglenewProduct(id);

            return newProduct;
        }
        public async Task<Boolean> addnewProduct(EnewProduct newnewProduct)
        {

            var resul = await dnewProduct.addnewProduct(newnewProduct);
            if (resul.newProductId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updatenewProduct(EnewProduct newProduct)
        {

            var resul = await dnewProduct.updatenewProduct(newProduct);
            if (resul != null && resul.newProductId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deletenewProduct(int Id)
        {

            var resul = await dnewProduct.deletenewProduct(Id);
            if (resul != null && resul.newProductId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removenewProduct(int id)
        {

            var resul = await dnewProduct.removenewProduct(id);
            if (resul != null && resul.newProductId > 0)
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

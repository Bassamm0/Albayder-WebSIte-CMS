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
    public class productMediaLogic
    {
        DproductMedia dproductMedia = new DproductMedia();
        public async Task<List<EproductMedia>> getAllproductMedia(EUser logeduser)
        {

            List<EproductMedia> productMedia = new List<EproductMedia>();

            productMedia = dproductMedia.getAllproductMedia();



            return productMedia;
        }
        public async Task<List<EproductMedia>> getProductMedia(int id)
        {

            List<EproductMedia> productMedia = new List<EproductMedia>();

            productMedia = dproductMedia.getProductMedia(id);



            return productMedia;
        }

        public async Task<EproductMedia> getproductMediaById(int id)
        {

            EproductMedia productMedia = dproductMedia.getSingleproductMedia(id);

            return productMedia;
        }
        public async Task<Boolean> addproductMedia(EproductMedia newproductMedia)
        {

            var resul = await dproductMedia.addproductMedia(newproductMedia);
            if (resul.productMediaId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updateproductMedia(EproductMedia productMedia)
        {

            var resul = await dproductMedia.updateproductMedia(productMedia);
           
            if (resul != null && resul.productMediaId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deleteproductMedia(int Id)
        {

            var resul = await dproductMedia.deleteproductMedia(Id);
            if (resul != null && resul.productMediaId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<EproductMedia> removeproductMedia(int id)
        {

            EproductMedia productMedia = await dproductMedia.removeproductMedia(id);

            return productMedia;



        }
    }
}

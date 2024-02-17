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
    public class ProductLogic
    {
        DProducts dProduct = new DProducts();
        public async Task<List<EProducts>> getAllProduct()
        {

            List<EProducts> Product = new List<EProducts>();
           
                Product = dProduct.getAllProducts();
             


            return Product;
        }
       
        public async Task<EProducts> getProductById(int id)
        {

            EProducts Product = dProduct.getSingleProduct(id);

            return Product;
        }
        public async Task<Boolean> addProduct(EProducts newProduct)
        {

            var resul = await dProduct.addProducts(newProduct);
            if (resul.productId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updateProduct(EProducts Product)
        {

            var resul = await dProduct.updateProduct(Product);
            if (resul != null && resul.productId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deleteProduct(int Id)
        {

            var resul = await dProduct.deleteProduct(Id);
            if (resul != null && resul.productId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removeProducts(int id)
        {

            var resul = await dProduct.removeProduct(id);
            if (resul != null && resul.productId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

		public async Task<List<ESearchRes>> search(string keyword)
		{

			List<ESearchRes> Product = dProduct.search(keyword);

			return Product;
		}
	}
}

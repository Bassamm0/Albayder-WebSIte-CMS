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
    public class ProductSubcategoryLogic
    {
        DProductSubcategory dProductSubcategory = new DProductSubcategory();
        public async Task<List<EProductSubcategory>> getAllProductSubcategory()
        {

            List<EProductSubcategory> ProductSubcategory = new List<EProductSubcategory>();

            ProductSubcategory = dProductSubcategory.getAllProductSubcategory();



            return ProductSubcategory;
        }
        public async Task<List<EProductSubcategory>> getProductBySubcategory(int categoryId)
        {

            List<EProductSubcategory> ProductSubcategory = new List<EProductSubcategory>();

            ProductSubcategory = dProductSubcategory.getProductBySubcategory(categoryId);



            return ProductSubcategory;
        }
        public async Task<List<EProductSubcategory>> getActiveSubcategory(int categoryId)
        {

            List<EProductSubcategory> ProductSubcategory = new List<EProductSubcategory>();

            ProductSubcategory = dProductSubcategory.getActiveSubcategory(categoryId);



            return ProductSubcategory;
        }
        public async Task<List<EProductSubcategory>> getProductForSubcategory(int ProductSubcategoryId)
        {

            List<EProductSubcategory> ProductSubcategory = new List<EProductSubcategory>();

            ProductSubcategory = dProductSubcategory.getProductForSubcategory(ProductSubcategoryId);



            return ProductSubcategory;
        }
        public async Task<List<EProductSubcategory>> getAllCategoryProductSubcategory(int productCategoryId)
        {

            List<EProductSubcategory> ProductSubcategory = dProductSubcategory.getAllCategoryProductSubcategory(productCategoryId);

            return ProductSubcategory;
        }
        public async Task<EProductSubcategory> getProductSubcategoryById(int id)
        {

            EProductSubcategory ProductSubcategory = dProductSubcategory.getSingleProductSubcategory(id);

            return ProductSubcategory;
        }
        public async Task<Boolean> addProductSubcategory(EProductSubcategory newProductSubcategory)
        {

            var resul = await dProductSubcategory.addProductSubcategory(newProductSubcategory);
            if (resul.ProductSubcategoryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updateProductSubcategory(EProductSubcategory ProductSubcategory)
        {

            var resul = await dProductSubcategory.updateProductSubcategory(ProductSubcategory);
            if (resul != null && resul.ProductSubcategoryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deleteProductSubcategory(int Id)
        {

            var resul = await dProductSubcategory.deleteProductSubcategory(Id);
            if (resul != null && resul.ProductSubcategoryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removeProductSubcategory(int id)
        {

            var resul = await dProductSubcategory.removeProductSubcategory(id);
            if (resul != null && resul.ProductSubcategoryId > 0)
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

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
    public class ProductCategoryLogic
    {
        DProductCategory dProductCategory = new DProductCategory();
        public async Task<List<EProductCategory>> getAllProductCategory()
        {

            List<EProductCategory> ProductCategory = new List<EProductCategory>();
       
                ProductCategory = dProductCategory.getAllProductCategory();
            


            return ProductCategory;
        }
        public async Task<List<EProductCategory>> getALlProductsByCategory(int categoryId)
        {

            List<EProductCategory> ProductCategory = new List<EProductCategory>();

            ProductCategory = dProductCategory.getALlProductsByCategory(categoryId);



            return ProductCategory;
        }
        public async Task<List<EProductCategory>> getAllCompanyProductCategory(int companyid)
        {

            List<EProductCategory> ProductCategory = dProductCategory.getAllCompanyProductCategory(companyid);

            return ProductCategory;
        }
        public async Task<EProductCategory> getProductCategoryById(int id)
        {

            EProductCategory ProductCategory = dProductCategory.getSingleProductCategory(id);

            return ProductCategory;
        }
        public async Task<Boolean> addProductCategory(EProductCategory newProductCategory)
        {

            var resul = await dProductCategory.addProductCategory(newProductCategory);
            if (resul.productCategoryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updateProductCategory(EProductCategory ProductCategory)
        {

            var resul = await dProductCategory.updateProductCategory(ProductCategory);
            if (resul != null && resul.productCategoryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deleteProductCategory(int Id)
        {

            var resul = await dProductCategory.deleteProductCategory(Id);
            if (resul != null && resul.productCategoryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removeProductCategory(int id)
        {

            var resul = await dProductCategory.removeProductCategory(id);
            if (resul != null && resul.productCategoryId > 0)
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

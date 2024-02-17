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
    public class SpareparteCategoryLogic
    {
        DSpareparteCategory dSpareparteCategory = new DSpareparteCategory();
        public async Task<List<ESpareparteCategory>> getSpareparteCategory()
        {

            List<ESpareparteCategory> SpareparteCategory = dSpareparteCategory.getSpareparteCategory();

            return SpareparteCategory;
        }
        public async Task<List<ESpareparteCategory>> getAllCompanySpareparteCategory(int companyid)
        {

            List<ESpareparteCategory> SpareparteCategory = dSpareparteCategory.getAllCompanySpareparteCategory(companyid);

            return SpareparteCategory;
        }
        public async Task<ESpareparteCategory> getSpareparteCategoryById(int id)
        {

            ESpareparteCategory SpareparteCategory = dSpareparteCategory.getSingleSpareparteCategory(id);

            return SpareparteCategory;
        }
        public async Task<ESpareparteCategory> addSpareparteCategory(ESpareparteCategory newSpareparteCategory)
        {

            var resul = await dSpareparteCategory.addSpareparteCategory(newSpareparteCategory);
            if (resul.SpareparteCategoryId > 0)
            {
                return resul;
            }
            else
            {
                return resul;
            }

        }
        public async Task<Boolean> updateSpareparteCategory(ESpareparteCategory SpareparteCategory)
        {

            var resul = await dSpareparteCategory.updateSpareparteCategory(SpareparteCategory);
            if (resul != null && resul.SpareparteCategoryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deleteSpareparteCategory(int Id)
        {

            var resul = await dSpareparteCategory.deleteSpareparteCategory(Id);
            if (resul != null && resul.SpareparteCategoryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removeSpareparteCategory(int id)
        {

            var resul = await dSpareparteCategory.removeSpareparteCategory(id);
            if (resul != null && resul.SpareparteCategoryId > 0)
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

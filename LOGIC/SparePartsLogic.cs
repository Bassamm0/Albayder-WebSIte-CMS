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
    public class SparePartsLogic
    {
        DSpareParts dSpareParts = new DSpareParts();
        public async Task<List<ESpareParts>> getAllSpareParts()
        {

            List<ESpareParts> SpareParts = new List<ESpareParts>();

            SpareParts = dSpareParts.getAllSpareParts();



            return SpareParts;
        }
		public async Task<List<ESpareParts>> getsparepartbycategory(int id)
		{

			List<ESpareParts> SpareParts = new List<ESpareParts>();

			SpareParts = dSpareParts.getsparepartbycategory(id);



			return SpareParts;
		}

		public async Task<ESpareParts> getSparePartsById(int id)
        {

            ESpareParts SpareParts = dSpareParts.getSinglesparepart(id);

            return SpareParts;
        }
        public async Task<Boolean> addSpareParts(ESpareParts newSpareParts)
        {

            var resul = await dSpareParts.addSpareParts(newSpareParts);
            if (resul.sparepartId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updateSpareParts(ESpareParts SpareParts)
        {

            var resul = await dSpareParts.updatesparepart(SpareParts);
            if (resul != null && resul.sparepartId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deleteSpareParts(int Id)
        {

            var resul = await dSpareParts.deletesparepart(Id);
            if (resul != null && resul.sparepartId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removeSpareParts(int id)
        {

            var resul = await dSpareParts.removesparepart(id);
            if (resul != null && resul.sparepartId > 0)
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

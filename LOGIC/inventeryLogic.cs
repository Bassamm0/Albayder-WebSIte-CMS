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
    public class inventeryLogic
    {
        Dinventery dinventery = new Dinventery();
        public async Task<List<Einventery>> getAllinventery(EUser logeduser)
        {

            List<Einventery> inventery = new List<Einventery>();

            inventery = dinventery.getAllinventery();



            return inventery;
        }

        public async Task<Einventery> getinventeryById(int id)
        {

            Einventery inventery = dinventery.getSingleinventery(id);

            return inventery;
        }
        public async Task<Boolean> addinventery(Einventery newinventery)
        {

            var resul = await dinventery.addinventery(newinventery);
            if (resul.inventeryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updateinventery(Einventery inventery)
        {

            var resul = await dinventery.updateinventery(inventery);
            if (resul != null && resul.inventeryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deleteinventery(int Id)
        {

            var resul = await dinventery.deleteinventery(Id);
            if (resul != null && resul.inventeryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removeinventery(int id)
        {

            var resul = await dinventery.removeinventery(id);
            if (resul != null && resul.inventeryId > 0)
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

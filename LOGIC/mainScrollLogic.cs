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
    public class mainScrollLogic
    {
        DmainScroll dmainScroll = new DmainScroll();
        public async Task<List<EmainScroll>> getAllmainScroll(EUser logeduser)
        {

            List<EmainScroll> mainScroll = new List<EmainScroll>();

            mainScroll = dmainScroll.getAllmainScroll();



            return mainScroll;
        }

        public async Task<EmainScroll> getmainScrollById(int id)
        {

            EmainScroll mainScroll = dmainScroll.getSinglemainScroll(id);

            return mainScroll;
        }
        public async Task<Boolean> addmainScroll(EmainScroll newmainScroll)
        {

            var resul = await dmainScroll.addmainScroll(newmainScroll);
            if (resul.mainScrollId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updatemainScroll(EmainScroll mainScroll)
        {

            var resul = await dmainScroll.updatemainScroll(mainScroll);
            if (resul != null && resul.mainScrollId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deletemainScroll(int Id)
        {

            var resul = await dmainScroll.deletemainScroll(Id);
            if (resul != null && resul.mainScrollId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removemainScroll(int id)
        {

            var resul = await dmainScroll.removemainScroll(id);
            if (resul != null && resul.mainScrollId > 0)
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

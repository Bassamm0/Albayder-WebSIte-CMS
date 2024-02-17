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
    public class PagesLogic
    {
        DPages dPages = new DPages();
        public async Task<List<EPages>> getAllPages(EUser logeduser)
        {

            List<EPages> Pages = new List<EPages>();

            Pages = dPages.getAllPages();



            return Pages;
        }

        public async Task<EPages> getPagesById(int id)
        {

            EPages Pages = dPages.getSinglePages(id);

            return Pages;
        }
        public async Task<Boolean> addPages(EPages newPages)
        {

            var resul = await dPages.addPages(newPages);
            if (resul.pageId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updatePages(EPages Pages)
        {

            var resul = await dPages.updatePages(Pages);
            if (resul != null && resul.pageId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deletePages(int Id)
        {

            var resul = await dPages.deletePages(Id);
            if (resul != null && resul.pageId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removePages(int id)
        {

            var resul = await dPages.removePages(id);
            if (resul != null && resul.pageId > 0)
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

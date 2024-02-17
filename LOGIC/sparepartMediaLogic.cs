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
    public class sparepartMediaLogic
    {
        DsparepartMedia dsparepartMedia = new DsparepartMedia();
        public async Task<List<EsparepartMedia>> getAllsparepartMedia(EUser logeduser)
        {

            List<EsparepartMedia> sparepartMedia = new List<EsparepartMedia>();

            sparepartMedia = dsparepartMedia.getAllsparepartMedia();



            return sparepartMedia;
        }

        public async Task<List<EsparepartMedia>> getSparePartMedia(int sparePartId)
        {

            List<EsparepartMedia> sparepartMedia = new List<EsparepartMedia>();

            sparepartMedia = dsparepartMedia.getSparePartMedia(sparePartId);



            return sparepartMedia;
        }

        public async Task<EsparepartMedia> getsparepartMediaById(int id)
        {

            EsparepartMedia sparepartMedia = dsparepartMedia.getSinglesparepartMedia(id);

            return sparepartMedia;
        }
        public async Task<Boolean> addsparepartMedia(EsparepartMedia newsparepartMedia)
        {

            var resul = await dsparepartMedia.addsparepartMedia(newsparepartMedia);
            if (resul.sparepartMediaId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updatesparepartMedia(EsparepartMedia sparepartMedia)
        {

            var resul = await dsparepartMedia.updatesparepartMedia(sparepartMedia);
            if (resul != null && resul.sparepartMediaId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deletesparepartMedia(int Id)
        {

            var resul = await dsparepartMedia.deletesparepartMedia(Id);
            if (resul != null && resul.sparepartMediaId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<EsparepartMedia> removesparepartMedia(int id)
        {

            EsparepartMedia resul = await dsparepartMedia.removesparepartMedia(id);
            if (resul != null && resul.sparepartMediaId > 0)
            {
                return resul;
            }
            else
            {
                return null;
            }

        }
    }
}

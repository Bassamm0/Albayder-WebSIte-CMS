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
    public class webSettingsLogic
    {
        DwebSettings dwebSettings = new DwebSettings();
        public async Task<List<EwebSettings>> getAllwebSettings(EUser logeduser)
        {

            List<EwebSettings> webSettings = new List<EwebSettings>();

            webSettings = dwebSettings.getAllwebSettings();



            return webSettings;
        }

        public async Task<EwebSettings> getwebSettingsById(int id)
        {

            EwebSettings webSettings = dwebSettings.getSinglewebSettings(id);

            return webSettings;
        }
        public async Task<Boolean> addwebSettings(EwebSettings newwebSettings)
        {

            var resul = await dwebSettings.addwebSettings(newwebSettings);
            if (resul.webSettingId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updatewebSettings(EwebSettings webSettings)
        {

            var resul = await dwebSettings.updatewebSettings(webSettings);
            if (resul != null && resul.webSettingId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deletewebSettings(int Id)
        {

            var resul = await dwebSettings.deletewebSettings(Id);
            if (resul != null && resul.webSettingId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removewebSettings(int id)
        {

            var resul = await dwebSettings.removewebSettings(id);
            if (resul != null && resul.webSettingId > 0)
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces;
using DAL;
using Entity;
using DAL.Functions;
using Net.Codecrete.QrCodeGenerator;
using System.Drawing;

namespace LOGIC
{
    public class qrcodeLogic
    {
        Dqrcode dqrcode = new Dqrcode();
        public async Task<List<EEquipmentqrcode>> getAllEquipmentqrcode(EUser logeduser)
        {

            List<EEquipmentqrcode> qrcode = new List<EEquipmentqrcode>();

            qrcode = dqrcode.getAllEquipmentqrcode();



            return qrcode;
        }

        public async Task<EEquipmentqrcode> getEquipmentqrcodeById(int id)
        {

            EEquipmentqrcode qrcode = dqrcode.getSingleEquipmentqrcode(id);

            return qrcode;
        }
        public async Task<Boolean> addEquipmentqrcode(EEquipmentqrcode newqrcode)
        {
            // check if the serial number used for the same equipment

            
            var resul = await dqrcode.addEquipmentqrcode(newqrcode);
            if (resul.EquipmentqrcodeId > 0)
            {

                string filename = await generateqr(resul.EquipmentId, resul.SerialNo);
                newqrcode.fileName = filename;
                var res= await dqrcode.updateFileEquipmentqrcode(newqrcode);
                if (res != null && res.EquipmentqrcodeId > 0)
                {


                    return true;
                }
                else
                {
                    return false;
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updatEquipmentqrcode(EEquipmentqrcode qrcode)
        {

            // check if the serial number used for the same equipment
            string filename = await generateqr(qrcode.EquipmentId, qrcode.SerialNo);
            qrcode.fileName=filename;
              var resul = await dqrcode.updateEquipmentqrcode(qrcode);

            if (resul != null && resul.EquipmentqrcodeId > 0)
            {
              

                return true;
            }
            else
            {
                return false;
            }

        }
       
        public async Task<Boolean> removEquipmentqrcode(int id)
        {

            var resul = await dqrcode.removeEquipmentqrcode(id);
            if (resul != null && resul.EquipmentqrcodeId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }


        public async Task<string> generateqr(int EquipmentId, string SerialNo)
        {
            string code = string.Format("qrid:{0},serial:{1}", EquipmentId, SerialNo);

            var qrCode = QrCode.EncodeText(code, QrCode.Ecc.Medium);

            // Create a bitmap from the QR code data
            var qrCodeBitmap = qrCode.ToBitmap(5, 10);

            //using (Graphics graphics = Graphics.FromImage(qrCodeBitmap))
            //{

            //    using (Font font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold))
            //    {
            //        graphics.DrawString("Al Bayader", font, Brushes.Black, new PointF(20, 10));
            //    }
            //}

            var logoImage = Image.FromFile("uploads/logo-albyader.png");

            logoImage = ResizeImage(logoImage, 150, 30);
            // Calculate the position to center the logo on the QR code
            float x = (qrCodeBitmap.Width - logoImage.Width) / 2f;
            float y =5;

            // Draw the logo on the bitmap
            using (Graphics graphics = Graphics.FromImage(qrCodeBitmap))
            {
                graphics.DrawImage(logoImage, x, y);
            }

            string imgName = string.Format("{0}{1}qr.png", EquipmentId, SerialNo);

            // Save the bitmap to a file
            qrCodeBitmap.Save("Uploads/"+imgName);

            return imgName;
        }
        private Image ResizeImage(Image image, int width, int height)
        {
            var resizedImage = new Bitmap(width, height);
            using (var graphics = Graphics.FromImage(resizedImage))
            {
                graphics.DrawImage(image, 0, 0, width, height);
            }
            return resizedImage;
        }
        public async Task<EEquipmentqrcode> getEquipmentqrcodeBysr(int EquipmentId,string SerialNo)
        {

            EEquipmentqrcode qrcode = dqrcode.getEquipmentqrcodeBysr(EquipmentId, SerialNo);

            return qrcode;
        }
    }
}

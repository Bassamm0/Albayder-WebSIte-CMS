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
using System.Drawing.Imaging;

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

                string filename = await GenerateQrCode(resul.EquipmentId, resul.SerialNo,resul.Model);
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
            string filename = await GenerateQrCode(qrcode.EquipmentId, qrcode.SerialNo,qrcode.Model);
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
        public async Task<string> GenerateQrCode(int equipmentId, string serialNo, string model)
        {
            try
            {
                // Create the QR code content
                string code = $"qrid:{equipmentId},serial:{serialNo},model:{model}";

                // Generate QR code
                var qrCode = QrCode.EncodeText(code, QrCode.Ecc.Medium);

                // Create the base QR code bitmap
                var qrCodeBitmap = qrCode.ToBitmap(5, 3);

                // Load logo image if exists
                var logoImagePath = Path.Combine("images", "b.png");
                if (File.Exists(logoImagePath))
                {
                    using (var logoImage = Image.FromFile(logoImagePath))
                    {
                        // Calculate the position to center the logo on the QR code
                        float x = (qrCodeBitmap.Width - logoImage.Width) / 2f;
                        float y = (qrCodeBitmap.Height - logoImage.Height) / 2f;

                        // Draw the logo on the QR code
                        using (Graphics graphics = Graphics.FromImage(qrCodeBitmap))
                        {
                            graphics.DrawImage(logoImage, x, y);
                        }
                    }
                }

                // Create a new bitmap with white background for the text
                using (Graphics graphics = Graphics.FromImage(qrCodeBitmap))
                {
                    // Measure text size
                    using (Font font = new Font("Arial", 12, FontStyle.Bold, GraphicsUnit.Pixel))
                    {
                        SizeF textSize = graphics.MeasureString(model, font);

                        // Create rectangle for text background
                        RectangleF textBgRect = new RectangleF(
                            (qrCodeBitmap.Width - textSize.Width) / 2 - 5, // Padding
                            5, // Top margin
                            textSize.Width + 10, // Width with padding
                            textSize.Height + 5); // Height with padding

                        // Draw white background for text
                        graphics.FillRectangle(Brushes.White, textBgRect);

                        // Draw text
                        graphics.DrawString(
                            model,
                            font,
                            Brushes.Black,
                            (qrCodeBitmap.Width - textSize.Width) / 2,
                            10); // Adjusted top position
                    }
                }

                // Create uploads directory if it doesn't exist
                var uploadsDir = "Uploads";
                if (!Directory.Exists(uploadsDir))
                {
                    Directory.CreateDirectory(uploadsDir);
                }

                // Generate unique filename
                string imgName = $"{equipmentId}{serialNo}qr.png";
                string filePath = Path.Combine(uploadsDir, imgName);

                // Save the bitmap to a file
                qrCodeBitmap.Save(filePath, ImageFormat.Png);

                return imgName;
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Error generating QR code: {ex.Message}");
                throw;
            }
        }

        //public async Task<string> GenerateQrCode(int EquipmentId, string SerialNo,string Model)
        //{
        //    string code = string.Format("qrid:{0},serial:{1}", EquipmentId, SerialNo);

        //    var qrCode = QrCode.EncodeText(code, QrCode.Ecc.Medium);

        //    // Create a bitmap from the QR code data
        //    var qrCodeBitmap = qrCode.ToBitmap(5, 3);

        //    //using (Graphics graphics = Graphics.FromImage(qrCodeBitmap))
        //    //{

        //    //    using (Font font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold))
        //    //    {
        //    //        graphics.DrawString("Al Bayader", font, Brushes.Black, new PointF(20, 10));
        //    //    }
        //    //}

        //    var logoImage = Image.FromFile("images/b.png");

        //    //logoImage = ResizeImage(logoImage, 150, 30);
        //    // Calculate the position to center the logo on the QR code
        //    //logo at top
        //    //float x = (qrCodeBitmap.Width - logoImage.Width) / 2f;
        //    //float y =5;

        //    float x = (qrCodeBitmap.Width - logoImage.Width) / 2f;
        //    float y = (qrCodeBitmap.Height - logoImage.Height) / 2f;
        //    // Draw the logo on the bitmap
        //    using (Graphics graphics = Graphics.FromImage(qrCodeBitmap))
        //    {
        //        graphics.DrawImage(logoImage, x, y);
        //    }

        //    string imgName = string.Format("{0}{1}qr.png", EquipmentId, SerialNo);

        //    // Save the bitmap to a file
        //    qrCodeBitmap.Save("Uploads/"+imgName);

        //    return imgName;
        //}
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

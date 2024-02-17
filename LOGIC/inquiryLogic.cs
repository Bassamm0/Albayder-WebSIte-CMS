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
    public class inquiryLogic
    {
        UtilityHelper utilityHelper = new UtilityHelper();

        private static string Header = @"<div style=""background-color:rgb(236, 236, 236); margin: 0px; font-family: 'Courier New', Courier, monospace; "">  
<div style=""width: 800px; margin-left: auto; margin-right: auto; background-color: rgb(247 247 247); padding: 30px; text-align: center; "">
<img src=""http://albayader-me.com/wp-content/uploads/2021/11/logo-albyader.png"" />
</div>
<div style=""width: 800px; margin-left: auto; margin-right: auto; background-color: white; padding: 30px;border: 1px solid rgb(217, 217, 217); "">";

        private static string Footer = @"</div>
<div style=""width: 800px;margin-left: auto; margin-right: auto; background-color: rgb(247 247 247); padding: 30px;font-size: 12px "">
<div>
<div>Regards </div>
<div>Al Bayader Team</div>
<div>DELIVERING BEYOND EXPECTATIONS, MAINTAINING WITH PRECISIONS!</div>
</div>
</div>

</div>";
        Dinquiry dinquiry = new Dinquiry();
        public async Task<List<Einquiry>> getinquiry()
        {

            List<Einquiry> inquiry = dinquiry.getinquiry();

            return inquiry;
        }
     
        public async Task<Einquiry> getinquiryById(int id)
        {

            Einquiry inquiry = dinquiry.getSingleinquiry(id);

            return inquiry;
        }
        public async Task<Einquiry> addinquiry(Einquiry newinquiry)
        {

            var resul = await dinquiry.addinquiry(newinquiry);
            if (resul.inquiryId > 0)
            {
                DUser dUser = new DUser();
                List<EUser> ousers = new List<EUser>();
                ousers = dUser.getAllAdminAndManagerAndSupport();

                //if type get pro details

                if (resul.type == 1)
                {
                    DProducts dProducts = new DProducts();
                   resul.product= dProducts.getSingleProduct(resul.productId);

                }else if (resul.type == 2)
                {
                    DSpareParts dSpareParts = new DSpareParts();
                    resul.part=dSpareParts.getSinglesparepart(resul.sparepartId);
                }
                string emailBody = buildEmailbody(resul);
                Thread T1 = new Thread(delegate ()
                {

                    utilityHelper.SendEmail(ousers, "New inquiry from the web site", emailBody);

                });
                T1.Start();
                return resul;
            }
            else
            {
                return resul;
            }

        }
		public async Task<EContact> contact(EContact contact)
		{

				DUser dUser = new DUser();
				List<EUser> ousers = new List<EUser>();
				ousers = dUser.getAllAdminAndManagerAndSupport();

				//if type get pro details

				string emailBody = buildContactEmailbody(contact);
				Thread T1 = new Thread(delegate ()
				{

					utilityHelper.SendEmail(ousers, "New Contact from the web site", emailBody);

				});
				T1.Start();
				return contact;
			

		}
		public async Task<Boolean> updateinquiry(Einquiry inquiry)
        {

            var resul = await dinquiry.updateinquiry(inquiry);
            if (resul != null && resul.inquiryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deleteinquiry(int Id)
        {

            var resul = await dinquiry.deleteinquiry(Id);
            if (resul != null && resul.inquiryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removeinquiry(int id)
        {

            var resul = await dinquiry.removeinquiry(id);
            if (resul != null && resul.inquiryId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        private string buildEmailbody(Einquiry inquiry)
        {

            StringBuilder Clientbody = new StringBuilder();

            Clientbody.Append(Header);
            
            Clientbody.AppendFormat("<p style=\"font-weight:bold; font-size:22px; \">Al Bayader  Admin and Support </p>");
            Clientbody.AppendFormat("<div>The below is inquiry details.</div> ");

            Clientbody.Append("<ul style=\"list-style:none ;\" >");
            Clientbody.AppendFormat("<li>Requester Name :{0}</li>", inquiry.firstName);
            Clientbody.AppendFormat("<li>Email:{0}</li>", inquiry.email);
            Clientbody.AppendFormat("<li>Mobile:{0}</li>", inquiry.mobile);
            Clientbody.AppendFormat("<li>Company:{0}</li>", inquiry.company);
            if (inquiry.type == 1)
            {
                Clientbody.AppendFormat("<li>ProductId:{0}</li>", inquiry.productId);
				Clientbody.AppendFormat("<li>Product Name:{0}</li>", inquiry.product.productName);
				Clientbody.AppendFormat("<li>Product Code:{0}</li>", inquiry.product.productCode);

            }
            else
            {
                Clientbody.AppendFormat("<li>SparepartId:{0}</li>", inquiry.sparepartId);
                Clientbody.AppendFormat("<li>Sparepart Name:{0}</li>", inquiry.part.sparepartName);
				Clientbody.AppendFormat("<li>Sparepart Code:{0}</li>", inquiry.part.sparepartCode);

            }
            Clientbody.AppendFormat("<li>{0}</li>", inquiry.message);

            Clientbody.Append("</ul>");



            Clientbody.Append(Footer);



            return Clientbody.ToString();

        }
		private string buildContactEmailbody(EContact contact)
		{

			StringBuilder Clientbody = new StringBuilder();

			Clientbody.Append(Header);

			Clientbody.AppendFormat("<p style=\"font-weight:bold; font-size:22px; \">Al Bayader  Admin and Support </p>");
			Clientbody.AppendFormat("<div>The below is contact details.</div> ");

			Clientbody.Append("<ul style=\"list-style:none ;\" >");
			Clientbody.AppendFormat("<li>Requester Name :{0}</li>", contact.firstName);
			Clientbody.AppendFormat("<li>email:{0}</li>", contact.email);
			Clientbody.AppendFormat("<li>mobile:{0}</li>", contact.mobile);
			Clientbody.AppendFormat("<li>company:{0}</li>", contact.company);
			
			Clientbody.AppendFormat("<li>{0}</li>", contact.message);

			Clientbody.Append("</ul>");



			Clientbody.Append(Footer);



			return Clientbody.ToString();

		}
	}
}

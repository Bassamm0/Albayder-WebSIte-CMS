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
    public class ShippingAddressLogic
    {
        DShippingAddress dShippingAddress = new DShippingAddress();
        public async Task<List<EShippingAddress>> getAllShippingAddress(EUser logeduser)
        {

            List<EShippingAddress> ShippingAddress = new List<EShippingAddress>();
            if (logeduser.CompanyTypeId == 1 && (logeduser.UserRole.ToLower() == "administrator" || logeduser.UserRole.ToLower() == "manager" || logeduser.UserRole.ToLower() == "technicion"))
            {
                ShippingAddress = dShippingAddress.getAllShippingAddress();
            }
            else if (logeduser.CompanyTypeId != 1 && logeduser.UserRole.ToLower() == "client manager")
            {
                ShippingAddress = dShippingAddress.getAllUserShippingAddress(logeduser.UserId);
            }


            return ShippingAddress;
        }
        public async Task<List<EShippingAddress>> getAllUserShippingAddress(int userId)
        {

            List<EShippingAddress> ShippingAddress = dShippingAddress.getAllUserShippingAddress(userId);

            return ShippingAddress;
        }
        public async Task<EShippingAddress> getShippingAddressById(int id)
        {

            EShippingAddress ShippingAddress = dShippingAddress.getSingleShippingAddress(id);

            return ShippingAddress;
        }
        public async Task<Boolean> addShippingAddress(EShippingAddress newShippingAddress)
        {

           

            if (newShippingAddress.IsDefault == true)
            {
                dShippingAddress.setAllAddressNotDefualt(newShippingAddress.UserId);
            }
            List<EShippingAddress> ShippingAddress = await getAllUserShippingAddress(newShippingAddress.UserId);
            if (ShippingAddress.Count == 0)
            {
                newShippingAddress.IsDefault = true;
            }
            var resul = await dShippingAddress.addShippingAddress(newShippingAddress);

            if (resul.AddressId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> updateShippingAddress(EShippingAddress ShippingAddress)
        {


            if (ShippingAddress.IsDefault == true)
            {
                dShippingAddress.setAllAddressNotDefualt(ShippingAddress.UserId);
            }
            var resul = await dShippingAddress.updateShippingAddress(ShippingAddress);

            if (resul != null && resul.AddressId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deleteShippingAddress(int Id)
        {

            var resul = await dShippingAddress.deleteShippingAddress(Id);
            if (resul != null && resul.AddressId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removeShippingAddress(int id)
        {

            var resul = await dShippingAddress.removeShippingAddress(id);
            if (resul != null && resul.AddressId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> setAddressDefualt(int id,int UserId)
        {
            dShippingAddress.setAllAddressNotDefualt(UserId);

            var resul = await dShippingAddress.setAddressDefualt(id);
            if (resul)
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

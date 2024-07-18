using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces;
using DAL;
using Entity;
using DAL.Functions;
using System.Text.RegularExpressions;



namespace LOGIC
{
    public class deviceLogic
    {
        Ddevice ddevices = new Ddevice();
        public async Task<List<EDevice>> getdevices()
        {

            List<EDevice> devices = ddevices.getdevice();

            return devices;
        }
        public async Task<List<EDevice>> getAllCompanydevices(int userId)
        {

            List<EDevice> devices = ddevices.getUserDevices(userId);

            return devices;
        }
        public async Task<EDevice> getdeviceById(int id)
        {

            EDevice device = ddevices.getSingledevice(id);

            return device;
        }
        public async Task<EDevice> adddevice(EDevice newdevice)
        {
            //check if token and for the device is existed
            EDevice device=new EDevice();
            device = ddevices.getlatestDeviceByDeviceIdAndToken(newdevice.deviceUniqueId, newdevice.fcmToken);
            if(device != null)
            {
                return device;
            }
            else
            {
                EDevice deviceN = new EDevice();
                deviceN = ddevices.getlatestDeviceByDeviceId(newdevice.deviceUniqueId);
                if(deviceN != null )
                {
                    ddevices.updateDeviceToken(newdevice.fcmToken, newdevice.deviceUniqueId);
                    return deviceN;
                }

            }
            var resul = await ddevices.adddevice(newdevice);
            if (resul.deviceId > 0)
            {
                return resul;
            }
            else
            {
                return resul;
            }

        }

        public async Task<EUserDevices> addUserDevice(int UserId,string deviceUniqueId,string fcmToken,string deviceName)
        {
            //check if token and for the device is existed
            EUserDevices userDevice = new EUserDevices();
            EDevice device = new EDevice();
            device = ddevices.getlatestDeviceByDeviceIdAndToken(deviceUniqueId, fcmToken);
           
            if (device != null)
            {
                EUserDevices existedUserDevice = new EUserDevices();
                existedUserDevice = ddevices.getuserDeviceByUserIdandDeviceId(device.deviceId, UserId);

                if (existedUserDevice != null)
                {
                    return existedUserDevice;
                }
                else
                {
                    // exist but not for this user
                    // remove device for this user
                    ddevices.removeUserDeviceByDeviceId(device.deviceId);
                }

                try
                {
                    userDevice.deviceId = device.deviceId;
                    userDevice.userId = UserId;

                    // add user device
                    var resul = await ddevices.addUserDevice(userDevice);

                    if (resul.userDeviceId > 0)
                    {
                        return resul;
                    }
                    else
                    {

                        return resul;
                    }

                }
                catch(Exception ex)
                {

                }
               
            }
            else
            {

                // if the device exist but for another user


                try
                {
                    device.deviceUniqueId = deviceUniqueId;
                    device.fcmToken = fcmToken;
                    device.createdDate = DateTime.Now;
                    device.deviceName = deviceName;
                    await ddevices.adddevice(device);
                    var resul = await ddevices.addUserDevice(userDevice);

                    return resul;


                }
                catch (Exception ex)
                {
                 
                }
               
            }

            return null;
        }
        public async Task<Boolean> updatedevice(EDevice device)
        {

            var resul = await ddevices.updatedevice(device);
            if (resul != null && resul.deviceId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public async Task<Boolean> deletedevice(int Id)
        {
            var resul = await ddevices.deletedevice(Id);
            if (resul != null && resul.deviceId > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<Boolean> removedevice(int id)
        {

            var resul = await ddevices.removedevice(id);
            if (resul != null && resul.deviceId > 0)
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

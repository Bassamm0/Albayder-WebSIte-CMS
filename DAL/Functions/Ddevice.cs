using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.DataContext;
using Entity;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using static DAL.DALException;

namespace DAL.Functions
{
    public class Ddevice
    {
        public List<EDevice> getdevice()
        {
            List<EDevice> ldevice = new List<EDevice>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from device C ");
                    sQuery.Append(" where C.EndDate is null order by C.deviceId desc");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EDevice oEDevice = new EDevice();
                            if (dataReader["deviceId"] != DBNull.Value) { oEDevice.deviceId = (int)dataReader["deviceId"]; }
                            if (dataReader["deviceName"] != DBNull.Value) { oEDevice.deviceName = (string)dataReader["deviceName"]; }
                            if (dataReader["deviceUniqueId"] != DBNull.Value) { oEDevice.deviceUniqueId = (string)dataReader["deviceUniqueId"]; }
                            if (dataReader["fcmToken"] != DBNull.Value) { oEDevice.fcmToken = (string)dataReader["fcmToken"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEDevice.createdDate = (DateTime)dataReader["createdDate"]; }
 
                            ldevice.Add(oEDevice);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return ldevice;
        }


        public List<EDevice> getUserDevices(int userId)
        {
            List<EDevice> ldevice = new List<EDevice>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from device C ");
                    sQuery.AppendFormat(" where C.deviceId={0} and C.EndDate is null order C.deviceId desc", userId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EDevice oEDevice = new EDevice();
                            if (dataReader["deviceId"] != DBNull.Value) { oEDevice.deviceId = (int)dataReader["deviceId"]; }
                            if (dataReader["deviceName"] != DBNull.Value) { oEDevice.deviceName = (string)dataReader["deviceName"]; }
                            if (dataReader["deviceUniqueId"] != DBNull.Value) { oEDevice.deviceUniqueId = (string)dataReader["deviceUniqueId"]; }
                            if (dataReader["fcmToken"] != DBNull.Value) { oEDevice.fcmToken = (string)dataReader["fcmToken"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEDevice.createdDate = (DateTime)dataReader["createdDate"]; }


                            ldevice.Add(oEDevice);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return ldevice;
        }
        public EDevice getlatestDeviceByDeviceIdAndToken(string deviceUniqueId,string fcmToken)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EDevice oEDevice = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select top 1 * from device C ");
                    sQuery.AppendFormat(" where C.deviceUniqueId ='{0}' and C.fcmToken='{1}' and c.EndDate is null order by createddate desc", deviceUniqueId,fcmToken);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEDevice = new EDevice();
                            if (dataReader["deviceId"] != DBNull.Value) { oEDevice.deviceId = (int)dataReader["deviceId"]; }
                            if (dataReader["deviceName"] != DBNull.Value) { oEDevice.deviceName = (string)dataReader["deviceName"]; }
                            if (dataReader["deviceUniqueId"] != DBNull.Value) { oEDevice.deviceUniqueId = (string)dataReader["deviceUniqueId"]; }
                            if (dataReader["fcmToken"] != DBNull.Value) { oEDevice.fcmToken = (string)dataReader["fcmToken"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEDevice.createdDate = (DateTime)dataReader["createdDate"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEDevice;
        }

        public EDevice getlatestDeviceByDeviceId(string deviceUniqueId)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EDevice oEDevice = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select top 1 * from device C ");
                    sQuery.AppendFormat(" where C.deviceUniqueId ='{0}'  and c.EndDate is null order by createddate desc", deviceUniqueId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEDevice = new EDevice();
                            if (dataReader["deviceId"] != DBNull.Value) { oEDevice.deviceId = (int)dataReader["deviceId"]; }
                            if (dataReader["deviceName"] != DBNull.Value) { oEDevice.deviceName = (string)dataReader["deviceName"]; }
                            if (dataReader["deviceUniqueId"] != DBNull.Value) { oEDevice.deviceUniqueId = (string)dataReader["deviceUniqueId"]; }
                            if (dataReader["fcmToken"] != DBNull.Value) { oEDevice.fcmToken = (string)dataReader["fcmToken"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEDevice.createdDate = (DateTime)dataReader["createdDate"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEDevice;
        }
        public EUserDevices getuserDeviceByUserIdandDeviceId(int deviceId, int userId)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EUserDevices oEUserDevices = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select top 1 * from userDevices C ");
                    sQuery.AppendFormat(" where C.deviceId ='{0}' and C.userId='{1}' and c.EndDate is null ", deviceId, userId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEUserDevices = new EUserDevices();
                            if (dataReader["deviceId"] != DBNull.Value) { oEUserDevices.deviceId = (int)dataReader["deviceId"]; }
                            if (dataReader["userDeviceId"] != DBNull.Value) { oEUserDevices.userDeviceId = (int)dataReader["userDeviceId"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEUserDevices.userId = (int)dataReader["userId"]; }
 
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEUserDevices;
        }

        public EDevice getSingledevice(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EDevice oEDevice = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from device C ");
                    sQuery.AppendFormat(" where C.deviceId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEDevice = new EDevice();
                            if (dataReader["deviceId"] != DBNull.Value) { oEDevice.deviceId = (int)dataReader["deviceId"]; }
                            if (dataReader["deviceName"] != DBNull.Value) { oEDevice.deviceName = (string)dataReader["deviceName"]; }
                            if (dataReader["deviceUniqueId"] != DBNull.Value) { oEDevice.deviceUniqueId = (string)dataReader["deviceUniqueId"]; }
                            if (dataReader["fcmToken"] != DBNull.Value) { oEDevice.fcmToken = (string)dataReader["fcmToken"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEDevice.createdDate = (DateTime)dataReader["createdDate"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEDevice;
        }



        public bool updateDeviceToken(string fcmToken,string deviceUniqueId)
        {
            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            bool result = false;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    // sQuery.AppendFormat(" update device set endDate='{0}' where deviceUniqueId='{1}' ", DateTime.Now, deviceUniqueId);
                    sQuery.AppendFormat(" update device set fcmToken='{0}' where deviceUniqueId='{1}' ", fcmToken, deviceUniqueId);

                    command.CommandText = sQuery.ToString();
                    // for select only to retrive value ExecuteScalar()
                    return (command.ExecuteNonQuery() > 0);

                }
            }
            finally
            {
                conn.Close();
            }


            return result;
        }


        public async Task<EDevice> adddevice(EDevice newdevice)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.device.AddAsync(newdevice);
                await context.SaveChangesAsync();
            }

            return newdevice;
        }
        public async Task<EUserDevices> addUserDevice(EUserDevices newUserDevice )
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.userDevices.AddAsync(newUserDevice);
                await context.SaveChangesAsync();
            }

            return newUserDevice;
        }


        public async Task<EDevice> updatedevice(EDevice device)
        {
            EDevice edevice = new EDevice();
            edevice = getSingledevice(device.deviceId);
            if (edevice == null)
            {
                throw new DomainValidationFundException("Validation : The device is not found, make sure you are updating the correct device");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.device.Attach(device);
                context.Entry(device).Property(x => x.deviceName).IsModified = true;
                context.Entry(device).Property(x => x.deviceUniqueId).IsModified = true;
                context.Entry(device).Property(x => x.fcmToken).IsModified = true;

                await context.SaveChangesAsync();
            }

            return device;
        }
        public async Task<EDevice> deletedevice(int Id)
        {
            EDevice edevice = new EDevice();
            edevice = getSingledevice(Id);
            if (edevice == null)
            {
                throw new DomainValidationFundException("Validation : The device is not found, make sure you are deleting the correct device");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.device.Remove(edevice);
                await context.SaveChangesAsync();

            }

            return edevice;
        }


        public async Task<EDevice> removedevice(int id)
        {
            EDevice edevice = new EDevice();


            edevice = getSingledevice(id);
            edevice.EndDate = DateTime.UtcNow;

            if (edevice == null)
            {
                throw new DomainValidationFundException("Validation : The device is not found, make sure you are removing the correct device");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.device.Attach(edevice);
                context.Entry(edevice).Property(x => x.EndDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return edevice;
        }

        public EUserDevices getSingleUserdevice(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EUserDevices oEUserDevices = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from userDevices C ");
                    sQuery.AppendFormat(" where C.userDeviceId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEUserDevices = new EUserDevices();
                            if (dataReader["userDeviceId"] != DBNull.Value) { oEUserDevices.userDeviceId = (int)dataReader["userDeviceId"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEUserDevices.userId = (int)dataReader["userId"]; }
                            if (dataReader["deviceId"] != DBNull.Value) { oEUserDevices.deviceId = (int)dataReader["deviceId"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEUserDevices;
        }
        public bool removeUserDeviceByDeviceId(int deviceId )
        {
            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            bool result = false;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    // sQuery.AppendFormat(" update device set endDate='{0}' where deviceUniqueId='{1}' ", DateTime.Now, deviceUniqueId);
                    sQuery.AppendFormat(" update userDevices set endDate='{0}' where deviceId='{1}' ", DateTime.Now, deviceId);

                    command.CommandText = sQuery.ToString();
                    // for select only to retrive value ExecuteScalar()
                    return (command.ExecuteNonQuery() > 0);

                }
            }
            finally
            {
                conn.Close();
            }


            return result;
        }
        public async Task<EUserDevices> removeUserdevice(int id)
        {
            EUserDevices eUserdevice = new EUserDevices();


            eUserdevice = getSingleUserdevice(id);
            eUserdevice.EndDate = DateTime.UtcNow;

            if (eUserdevice == null)
            {
                throw new DomainValidationFundException("Validation : The device is not found, make sure you are removing the correct device");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.userDevices.Attach(eUserdevice);
                context.Entry(eUserdevice).Property(x => x.EndDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return eUserdevice;
        }
    }
}

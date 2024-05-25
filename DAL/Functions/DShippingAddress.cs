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
    public class DShippingAddress
    {
        public List<EShippingAddress> getAllShippingAddress()
        {
            List<EShippingAddress> users = new List<EShippingAddress>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from ShippingAddress C ");
                    sQuery.Append(" where C.EndDate is null order by C.RecipientName ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EShippingAddress oEShippingAddress = new EShippingAddress();
                            if (dataReader["AddressId"] != DBNull.Value) { oEShippingAddress.AddressId = (int)dataReader["AddressId"]; }
                            if (dataReader["UserId"] != DBNull.Value) { oEShippingAddress.UserId = (int)dataReader["UserId"]; }
                            if (dataReader["RecipientName"] != DBNull.Value) { oEShippingAddress.RecipientName = (string)dataReader["RecipientName"]; }
                            if (dataReader["StreetAddress"] != DBNull.Value) { oEShippingAddress.StreetAddress = (string)dataReader["StreetAddress"]; }
                            if (dataReader["City"] != DBNull.Value) { oEShippingAddress.City = (string)dataReader["City"]; }
                            if (dataReader["State"] != DBNull.Value) { oEShippingAddress.State = (string)dataReader["State"]; }
                            if (dataReader["PostalCode"] != DBNull.Value) { oEShippingAddress.PostalCode = (string)dataReader["PostalCode"]; }
                            if (dataReader["Country"] != DBNull.Value) { oEShippingAddress.Country = (int)dataReader["Country"]; }
                            if (dataReader["PhoneNumber"] != DBNull.Value) { oEShippingAddress.PhoneNumber = (string)dataReader["PhoneNumber"]; }
                            if (dataReader["IsDefault"] != DBNull.Value) { oEShippingAddress.IsDefault = (bool)dataReader["IsDefault"]; }
                            if (dataReader["CreatedAt"] != DBNull.Value) { oEShippingAddress.CreatedAt = (DateTime)dataReader["CreatedAt"]; }
                            if (dataReader["UpdatedAt"] != DBNull.Value) { oEShippingAddress.UpdatedAt = (DateTime)dataReader["UpdatedAt"]; }
                            if (dataReader["Latitude"] != DBNull.Value) { oEShippingAddress.Latitude = (decimal)dataReader["Latitude"]; }
                            if (dataReader["Longitude"] != DBNull.Value) { oEShippingAddress.Longitude = (decimal)dataReader["Longitude"]; }

                            users.Add(oEShippingAddress);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return users;
        }


        public List<EShippingAddress> getAllUserShippingAddress(int userId)
        {
            List<EShippingAddress> users = new List<EShippingAddress>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append("  Select *,C.Name CountryName from ShippingAddress S ");
                    sQuery.Append("   inner join Countries C on C.CountryId=S.Country ");
                    sQuery.AppendFormat(" where S.UserId={0} and S.EndDate is null order by IsDefault,S.CreatedAt", userId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EShippingAddress oEShippingAddress = new EShippingAddress();
                            if (dataReader["AddressId"] != DBNull.Value) { oEShippingAddress.AddressId = (int)dataReader["AddressId"]; }
                            if (dataReader["UserId"] != DBNull.Value) { oEShippingAddress.UserId = (int)dataReader["UserId"]; }
                            if (dataReader["RecipientName"] != DBNull.Value) { oEShippingAddress.RecipientName = (string)dataReader["RecipientName"]; }
                            if (dataReader["StreetAddress"] != DBNull.Value) { oEShippingAddress.StreetAddress = (string)dataReader["StreetAddress"]; }
                            if (dataReader["City"] != DBNull.Value) { oEShippingAddress.City = (string)dataReader["City"]; }
                            if (dataReader["State"] != DBNull.Value) { oEShippingAddress.State = (string)dataReader["State"]; }
                            if (dataReader["PostalCode"] != DBNull.Value) { oEShippingAddress.PostalCode = (string)dataReader["PostalCode"]; }
                            if (dataReader["Country"] != DBNull.Value) { oEShippingAddress.Country = (int)dataReader["Country"]; }
                            if (dataReader["PhoneNumber"] != DBNull.Value) { oEShippingAddress.PhoneNumber = (string)dataReader["PhoneNumber"]; }
                            if (dataReader["IsDefault"] != DBNull.Value) { oEShippingAddress.IsDefault = (bool)dataReader["IsDefault"]; }
                            if (dataReader["CreatedAt"] != DBNull.Value) { oEShippingAddress.CreatedAt = (DateTime)dataReader["CreatedAt"]; }
                            if (dataReader["UpdatedAt"] != DBNull.Value) { oEShippingAddress.UpdatedAt = (DateTime)dataReader["UpdatedAt"]; }
                            if (dataReader["Latitude"] != DBNull.Value) { oEShippingAddress.Latitude = (decimal)dataReader["Latitude"]; }
                            if (dataReader["Longitude"] != DBNull.Value) { oEShippingAddress.Longitude = (decimal)dataReader["Longitude"]; }
                            if (dataReader["CountryName"] != DBNull.Value) { oEShippingAddress.CountryName = (string)dataReader["CountryName"]; }


                            users.Add(oEShippingAddress);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return users;
        }

        public EShippingAddress getSingleShippingAddress(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EShippingAddress oEShippingAddress = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append("  Select *,C.Name CountryName from ShippingAddress S ");
                    sQuery.Append(" inner join Countries C on C.CountryId=S.Country ");
                    sQuery.AppendFormat(" where S.AddressId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEShippingAddress = new EShippingAddress();

                            if (dataReader["AddressId"] != DBNull.Value) { oEShippingAddress.AddressId = (int)dataReader["AddressId"]; }
                            if (dataReader["UserId"] != DBNull.Value) { oEShippingAddress.UserId = (int)dataReader["UserId"]; }
                            if (dataReader["RecipientName"] != DBNull.Value) { oEShippingAddress.RecipientName = (string)dataReader["RecipientName"]; }
                            if (dataReader["StreetAddress"] != DBNull.Value) { oEShippingAddress.StreetAddress = (string)dataReader["StreetAddress"]; }
                            if (dataReader["City"] != DBNull.Value) { oEShippingAddress.City = (string)dataReader["City"]; }
                            if (dataReader["State"] != DBNull.Value) { oEShippingAddress.State = (string)dataReader["State"]; }
                            if (dataReader["PostalCode"] != DBNull.Value) { oEShippingAddress.PostalCode = (string)dataReader["PostalCode"]; }
                            if (dataReader["Country"] != DBNull.Value) { oEShippingAddress.Country = (int)dataReader["Country"]; }
                            if (dataReader["PhoneNumber"] != DBNull.Value) { oEShippingAddress.PhoneNumber = (string)dataReader["PhoneNumber"]; }
                            if (dataReader["IsDefault"] != DBNull.Value) { oEShippingAddress.IsDefault = (bool)dataReader["IsDefault"]; }
                            if (dataReader["CreatedAt"] != DBNull.Value) { oEShippingAddress.CreatedAt = (DateTime)dataReader["CreatedAt"]; }
                            if (dataReader["UpdatedAt"] != DBNull.Value) { oEShippingAddress.UpdatedAt = (DateTime)dataReader["UpdatedAt"]; }
                            if (dataReader["Latitude"] != DBNull.Value) { oEShippingAddress.Latitude = (decimal)dataReader["Latitude"]; }
                            if (dataReader["Longitude"] != DBNull.Value) { oEShippingAddress.Longitude = (decimal)dataReader["Longitude"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEShippingAddress;
        }

        public async Task<EShippingAddress> addShippingAddress(EShippingAddress newShippingAddress)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.ShippingAddress.AddAsync(newShippingAddress);
                await context.SaveChangesAsync();
            }

            return newShippingAddress;
        }
        public async Task<EShippingAddress> updateShippingAddress(EShippingAddress ShippingAddress)
        {
           
            ShippingAddress.UpdatedAt = DateTime.UtcNow;
           
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.ShippingAddress.Attach(ShippingAddress);
               
                context.Entry(ShippingAddress).Property(x => x.RecipientName).IsModified = true;
                context.Entry(ShippingAddress).Property(x => x.UserId).IsModified = true;
                context.Entry(ShippingAddress).Property(x => x.StreetAddress).IsModified = true;
                context.Entry(ShippingAddress).Property(x => x.City).IsModified = true;
                context.Entry(ShippingAddress).Property(x => x.State).IsModified = true;
                context.Entry(ShippingAddress).Property(x => x.PostalCode).IsModified = true;
                context.Entry(ShippingAddress).Property(x => x.Country).IsModified = true;
                context.Entry(ShippingAddress).Property(x => x.PhoneNumber).IsModified = true;
                context.Entry(ShippingAddress).Property(x => x.IsDefault).IsModified = true;
                context.Entry(ShippingAddress).Property(x => x.UpdatedAt).IsModified = true;
                context.Entry(ShippingAddress).Property(x => x.Latitude).IsModified = true;
                context.Entry(ShippingAddress).Property(x => x.Longitude).IsModified = true;
                await context.SaveChangesAsync();
            }

            return ShippingAddress;
        }
        public async Task<EShippingAddress> deleteShippingAddress(int Id)
        {
            EShippingAddress eShippingAddress = new EShippingAddress();
            eShippingAddress = getSingleShippingAddress(Id);

            if (eShippingAddress.IsDefault)
            {
                throw new DomainValidationFundException("Defualt address can't be delete, make another address as defualt address then try to delete this address! ");

            }

            if (eShippingAddress == null)
            {
                throw new DomainValidationFundException("Validation : The ShippingAddress is not found, make sure you are deleting the correct ShippingAddress");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.ShippingAddress.Remove(eShippingAddress);
                await context.SaveChangesAsync();

            }

            return eShippingAddress;
        }


        public async Task<EShippingAddress> removeShippingAddress(int id)
        {
            EShippingAddress eShippingAddress = new EShippingAddress();


            eShippingAddress = getSingleShippingAddress(id);
            eShippingAddress.EndDate = DateTime.UtcNow;
            if (eShippingAddress.IsDefault)
            {
                throw new DomainValidationFundException("Defualt address can not be delete!");

            }
            if (eShippingAddress == null)
            {
                throw new DomainValidationFundException("Validation : The ShippingAddress is not found, make sure you are removing the correct ShippingAddress");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.ShippingAddress.Attach(eShippingAddress);
                context.Entry(eShippingAddress).Property(x => x.EndDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return eShippingAddress;
        }


        public async Task<bool> setAllAddressNotDefualt(int userId)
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
                    sQuery.AppendFormat("update  ShippingAddress set IsDefault=0 where userid={0} ", userId);
                    command.CommandText = sQuery.ToString();
                    return (command.ExecuteNonQuery() > 0);
                }
            }
            finally
            {
                conn.Close();
            }


            return result;
        }
        public async Task<bool> setAddressDefualt(int AddressId)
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
                    sQuery.AppendFormat("update  ShippingAddress set IsDefault=1 where AddressId={0} ", AddressId);
                    command.CommandText = sQuery.ToString();
                    return (command.ExecuteNonQuery() > 0);
                }
            }
            finally
            {
                conn.Close();
            }


            return result;
        }
    }
}

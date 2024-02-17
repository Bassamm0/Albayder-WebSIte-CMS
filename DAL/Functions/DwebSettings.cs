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
    public class DwebSettings
    {
        public List<EwebSettings> getAllwebSettings()
        {
            List<EwebSettings> users = new List<EwebSettings>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from webSettings C ");
                    sQuery.Append(" where C.EndDate is null order by C.parameter ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EwebSettings oEwebSettings = new EwebSettings();
                            if (dataReader["webSettingId"] != DBNull.Value) { oEwebSettings.webSettingId = (int)dataReader["webSettingId"]; }
                            if (dataReader["parameter"] != DBNull.Value) { oEwebSettings.parameter = (string)dataReader["parameter"]; }
                            if (dataReader["value"] != DBNull.Value) { oEwebSettings.value = (string)dataReader["value"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEwebSettings.userId = (int)dataReader["userId"]; }

                            users.Add(oEwebSettings);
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


        public List<EwebSettings> getAllCompanywebSettings(int companyid)
        {
            List<EwebSettings> users = new List<EwebSettings>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from webSettings C ");
                    sQuery.AppendFormat(" where C.CompnayId={0} and C.EndDate is null order by C.parameter", companyid);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EwebSettings oEwebSettings = new EwebSettings();
                            if (dataReader["webSettingId"] != DBNull.Value) { oEwebSettings.webSettingId = (int)dataReader["webSettingId"]; }
                            if (dataReader["parameter"] != DBNull.Value) { oEwebSettings.parameter = (string)dataReader["parameter"]; }
                            if (dataReader["value"] != DBNull.Value) { oEwebSettings.value = (string)dataReader["value"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEwebSettings.userId = (int)dataReader["userId"]; }

                            users.Add(oEwebSettings);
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

        public EwebSettings getSinglewebSettings(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EwebSettings oEwebSettings = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from webSettings C ");
                    sQuery.AppendFormat(" where C.webSettingId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEwebSettings = new EwebSettings();
                            if (dataReader["webSettingId"] != DBNull.Value) { oEwebSettings.webSettingId = (int)dataReader["webSettingId"]; }
                            if (dataReader["parameter"] != DBNull.Value) { oEwebSettings.parameter = (string)dataReader["parameter"]; }
                            if (dataReader["value"] != DBNull.Value) { oEwebSettings.value = (string)dataReader["value"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEwebSettings.userId = (int)dataReader["userId"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEwebSettings;
        }

        public async Task<EwebSettings> addwebSettings(EwebSettings newwebSettings)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.webSettings.AddAsync(newwebSettings);
                await context.SaveChangesAsync();
            }

            return newwebSettings;
        }
        public async Task<EwebSettings> updatewebSettings(EwebSettings webSettings)
        {
            EwebSettings ewebSettings = new EwebSettings();
            ewebSettings = getSinglewebSettings(webSettings.webSettingId);
            if (ewebSettings == null)
            {
                throw new DomainValidationFundException("Validation : The webSettings is not found, make sure you are updating the correct webSettings");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.webSettings.Attach(webSettings);
                context.Entry(webSettings).Property(x => x.parameter).IsModified = true;
                context.Entry(webSettings).Property(x => x.value).IsModified = true;




                await context.SaveChangesAsync();
            }

            return webSettings;
        }
        public async Task<EwebSettings> deletewebSettings(int Id)
        {
            EwebSettings ewebSettings = new EwebSettings();
            ewebSettings = getSinglewebSettings(Id);
            if (ewebSettings == null)
            {
                throw new DomainValidationFundException("Validation : The webSettings is not found, make sure you are deleting the correct webSettings");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.webSettings.Remove(ewebSettings);
                await context.SaveChangesAsync();

            }

            return ewebSettings;
        }


        public async Task<EwebSettings> removewebSettings(int id)
        {
            EwebSettings ewebSettings = new EwebSettings();


            ewebSettings = getSinglewebSettings(id);
            ewebSettings.endDate = DateTime.UtcNow;

            if (ewebSettings == null)
            {
                throw new DomainValidationFundException("Validation : The webSettings is not found, make sure you are removing the correct webSettings");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.webSettings.Attach(ewebSettings);
                context.Entry(ewebSettings).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return ewebSettings;
        }


        public int gettotalwebSettingsCount()
        {
            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            int result;
            conn.Open();
            try
            {
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.AppendFormat(" select count(*)as webSettingsCount from webSettings where EndDate is null ");
                    command.CommandText = sQuery.ToString();
                    result = (int)command.ExecuteScalar();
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

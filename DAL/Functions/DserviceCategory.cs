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
    public class DserviceCategory
    {
        public List<EserviceCategory> getAllserviceCategory()
        {
            List<EserviceCategory> lserviceCategory = new List<EserviceCategory>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from serviceCategory C ");
                    sQuery.Append(" where C.EndDate is null order by C.serviceCategoryId desc");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EserviceCategory oEserviceCategory = new EserviceCategory();
                            if (dataReader["serviceCategoryId"] != DBNull.Value) { oEserviceCategory.serviceCategoryId = (int)dataReader["serviceCategoryId"]; }
                            if (dataReader["serviceCategoryName"] != DBNull.Value) { oEserviceCategory.serviceCategoryName = (string)dataReader["serviceCategoryName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEserviceCategory.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["headerFile"] != DBNull.Value) { oEserviceCategory.headerFile = (string)dataReader["headerFile"]; }
                            if (dataReader["description"] != DBNull.Value) { oEserviceCategory.description = (string)dataReader["description"]; }
                           
                            lserviceCategory.Add(oEserviceCategory);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return lserviceCategory;
        }


        public List<EserviceCategory> getAllCompanyserviceCategory(int companyid)
        {
            List<EserviceCategory> lserviceCategory = new List<EserviceCategory>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from serviceCategory C ");
                    sQuery.AppendFormat(" where C.serviceCategoryId={0} and C.EndDate is null order C.serviceCategoryId ", companyid);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EserviceCategory oEserviceCategory = new EserviceCategory();
                            if (dataReader["serviceCategoryId"] != DBNull.Value) { oEserviceCategory.serviceCategoryId = (int)dataReader["serviceCategoryId"]; }
                            if (dataReader["serviceCategoryName"] != DBNull.Value) { oEserviceCategory.serviceCategoryName = (string)dataReader["serviceCategoryName"]; }
                            if (dataReader["headerFile"] != DBNull.Value) { oEserviceCategory.headerFile = (string)dataReader["headerFile"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEserviceCategory.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["description"] != DBNull.Value) { oEserviceCategory.description = (string)dataReader["description"]; }

                            lserviceCategory.Add(oEserviceCategory);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return lserviceCategory;
        }

        public EserviceCategory getSingleserviceCategory(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EserviceCategory oEserviceCategory = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from serviceCategory C ");
                    sQuery.AppendFormat(" where C.serviceCategoryId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEserviceCategory = new EserviceCategory();
                            if (dataReader["serviceCategoryId"] != DBNull.Value) { oEserviceCategory.serviceCategoryId = (int)dataReader["serviceCategoryId"]; }
                            if (dataReader["serviceCategoryName"] != DBNull.Value) { oEserviceCategory.serviceCategoryName = (string)dataReader["serviceCategoryName"]; }
                            if (dataReader["headerFile"] != DBNull.Value) { oEserviceCategory.headerFile = (string)dataReader["headerFile"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEserviceCategory.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["description"] != DBNull.Value) { oEserviceCategory.description = (string)dataReader["description"]; }


                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEserviceCategory;
        }

        public async Task<EserviceCategory> addserviceCategory(EserviceCategory newserviceCategory)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.serviceCategory.AddAsync(newserviceCategory);
                await context.SaveChangesAsync();
            }

            return newserviceCategory;
        }
        public async Task<EserviceCategory> updateserviceCategory(EserviceCategory serviceCategory)
        {
            EserviceCategory eserviceCategory = new EserviceCategory();
            eserviceCategory = getSingleserviceCategory(serviceCategory.serviceCategoryId);
            if (eserviceCategory == null)
            {
                throw new DomainValidationFundException("Validation : The serviceCategory is not found, make sure you are updating the correct serviceCategory");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.serviceCategory.Attach(serviceCategory);
                context.Entry(serviceCategory).Property(x => x.serviceCategoryName).IsModified = true;
                context.Entry(serviceCategory).Property(x => x.fileName).IsModified = true;
                context.Entry(serviceCategory).Property(x => x.headerFile).IsModified = true;
                context.Entry(serviceCategory).Property(x => x.description).IsModified = true;
 
                await context.SaveChangesAsync();
            }

            return serviceCategory;
        }
        public async Task<EserviceCategory> deleteserviceCategory(int Id)
        {
            EserviceCategory eserviceCategory = new EserviceCategory();
            eserviceCategory = getSingleserviceCategory(Id);
            if (eserviceCategory == null)
            {
                throw new DomainValidationFundException("Validation : The serviceCategory is not found, make sure you are deleting the correct serviceCategory");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.serviceCategory.Remove(eserviceCategory);
                await context.SaveChangesAsync();

            }

            return eserviceCategory;
        }


        public async Task<EserviceCategory> removeserviceCategory(int id)
        {
            EserviceCategory eserviceCategory = new EserviceCategory();


            eserviceCategory = getSingleserviceCategory(id);
            eserviceCategory.EndDate = DateTime.UtcNow;

            if (eserviceCategory == null)
            {
                throw new DomainValidationFundException("Validation : The serviceCategory is not found, make sure you are removing the correct serviceCategory");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.serviceCategory.Attach(eserviceCategory);
                context.Entry(eserviceCategory).Property(x => x.EndDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return eserviceCategory;
        }

    }
}

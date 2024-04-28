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
    public class DSpareparteCategory
    {
        public List<ESpareparteCategory> getSpareparteCategory()
        {
            List<ESpareparteCategory> lSpareparteCategory = new List<ESpareparteCategory>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from SpareparteCategory C ");
                    sQuery.Append(" where C.EndDate is null order by C.SpareparteCategoryId desc");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            ESpareparteCategory oESpareparteCategory = new ESpareparteCategory();
                            if (dataReader["SpareparteCategoryId"] != DBNull.Value) { oESpareparteCategory.SpareparteCategoryId = (int)dataReader["SpareparteCategoryId"]; }
                            if (dataReader["SpareparteCategoryName"] != DBNull.Value) { oESpareparteCategory.SpareparteCategoryName = (string)dataReader["SpareparteCategoryName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oESpareparteCategory.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["description"] != DBNull.Value) { oESpareparteCategory.description = (string)dataReader["description"]; }
                             if (dataReader["UserId"] != DBNull.Value) { oESpareparteCategory.UserId = (int)dataReader["UserId"]; }
                            if (dataReader["icon"] != DBNull.Value) { oESpareparteCategory.icon = (string)dataReader["icon"]; }

                            lSpareparteCategory.Add(oESpareparteCategory);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return lSpareparteCategory;
        }


        public List<ESpareparteCategory> getAllCompanySpareparteCategory(int companyid)
        {
            List<ESpareparteCategory> lSpareparteCategory = new List<ESpareparteCategory>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from SpareparteCategory C ");
                    sQuery.AppendFormat(" where C.SpareparteCategoryId={0} and C.EndDate is null order C.SpareparteCategoryId desc", companyid);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            ESpareparteCategory oESpareparteCategory = new ESpareparteCategory();
                            if (dataReader["SpareparteCategoryId"] != DBNull.Value) { oESpareparteCategory.SpareparteCategoryId = (int)dataReader["SpareparteCategoryId"]; }
                            if (dataReader["SpareparteCategoryName"] != DBNull.Value) { oESpareparteCategory.SpareparteCategoryName = (string)dataReader["SpareparteCategoryName"]; }
                             if (dataReader["UserId"] != DBNull.Value) { oESpareparteCategory.UserId = (int)dataReader["UserId"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oESpareparteCategory.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["description"] != DBNull.Value) { oESpareparteCategory.description = (string)dataReader["description"]; }
                            if (dataReader["icon"] != DBNull.Value) { oESpareparteCategory.icon = (string)dataReader["icon"]; }


                            lSpareparteCategory.Add(oESpareparteCategory);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return lSpareparteCategory;
        }

        public ESpareparteCategory getSingleSpareparteCategory(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            ESpareparteCategory oESpareparteCategory = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from SpareparteCategory C ");
                    sQuery.AppendFormat(" where C.SpareparteCategoryId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oESpareparteCategory = new ESpareparteCategory();

                            if (dataReader["SpareparteCategoryId"] != DBNull.Value) { oESpareparteCategory.SpareparteCategoryId = (int)dataReader["SpareparteCategoryId"]; }
                            if (dataReader["SpareparteCategoryName"] != DBNull.Value) { oESpareparteCategory.SpareparteCategoryName = (string)dataReader["SpareparteCategoryName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oESpareparteCategory.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["UserId"] != DBNull.Value) { oESpareparteCategory.UserId = (int)dataReader["UserId"]; }
                            if (dataReader["description"] != DBNull.Value) { oESpareparteCategory.description = (string)dataReader["description"]; }
                            if (dataReader["icon"] != DBNull.Value) { oESpareparteCategory.icon = (string)dataReader["icon"]; }


                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oESpareparteCategory;
        }

        public async Task<ESpareparteCategory> addSpareparteCategory(ESpareparteCategory newSpareparteCategory)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.SpareparteCategory.AddAsync(newSpareparteCategory);
                await context.SaveChangesAsync();
            }

            return newSpareparteCategory;
        }
        public async Task<ESpareparteCategory> updateSpareparteCategory(ESpareparteCategory SpareparteCategory)
        {
            ESpareparteCategory eSpareparteCategory = new ESpareparteCategory();
            eSpareparteCategory = getSingleSpareparteCategory(SpareparteCategory.SpareparteCategoryId);
            if (eSpareparteCategory == null)
            {
                throw new DomainValidationFundException("Validation : The SpareparteCategory is not found, make sure you are updating the correct SpareparteCategory");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.SpareparteCategory.Attach(SpareparteCategory);
                 context.Entry(SpareparteCategory).Property(x => x.SpareparteCategoryName).IsModified = true;
                context.Entry(SpareparteCategory).Property(x => x.UserId).IsModified = true;
                context.Entry(SpareparteCategory).Property(x => x.fileName).IsModified = true;
                context.Entry(SpareparteCategory).Property(x => x.icon).IsModified = true;
                context.Entry(SpareparteCategory).Property(x => x.description).IsModified = true;

                await context.SaveChangesAsync();
            }

            return SpareparteCategory;
        }
        public async Task<ESpareparteCategory> deleteSpareparteCategory(int Id)
        {
            ESpareparteCategory eSpareparteCategory = new ESpareparteCategory();
            eSpareparteCategory = getSingleSpareparteCategory(Id);
            if (eSpareparteCategory == null)
            {
                throw new DomainValidationFundException("Validation : The SpareparteCategory is not found, make sure you are deleting the correct SpareparteCategory");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.SpareparteCategory.Remove(eSpareparteCategory);
                await context.SaveChangesAsync();

            }

            return eSpareparteCategory;
        }


        public async Task<ESpareparteCategory> removeSpareparteCategory(int id)
        {
            ESpareparteCategory eSpareparteCategory = new ESpareparteCategory();


            eSpareparteCategory = getSingleSpareparteCategory(id);
            eSpareparteCategory.EndDate = DateTime.UtcNow;

            if (eSpareparteCategory == null)
            {
                throw new DomainValidationFundException("Validation : The SpareparteCategory is not found, make sure you are removing the correct SpareparteCategory");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.SpareparteCategory.Attach(eSpareparteCategory);
                context.Entry(eSpareparteCategory).Property(x => x.EndDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return eSpareparteCategory;
        }

    }
}

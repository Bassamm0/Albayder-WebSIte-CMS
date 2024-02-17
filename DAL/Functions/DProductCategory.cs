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
    public class DProductCategory
    {
        public List<EProductCategory> getAllProductCategory()
        {
            List<EProductCategory> users = new List<EProductCategory>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from ProductCategory C ");
                    sQuery.Append(" where C.EndDate is null order by C.productCategoryId  desc");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EProductCategory oEProductCategory = new EProductCategory();
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProductCategory.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["productCategoryName"] != DBNull.Value) { oEProductCategory.productCategoryName = (string)dataReader["productCategoryName"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEProductCategory.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEProductCategory.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["description"] != DBNull.Value) { oEProductCategory.description = (string)dataReader["description"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProductCategory.userId = (int)dataReader["userId"]; }
                        
                            users.Add(oEProductCategory);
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

        public List<EProductCategory> getALlProductsByCategory(int categoryId)
        {
            List<EProductCategory> users = new List<EProductCategory>();
            DProducts dProducts = new DProducts();
            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" select * from  ProductCategory PC ");
                     sQuery.AppendFormat(" where PC.productCategoryId={0} and PC.endDate is null order by PC.productCategoryId desc", categoryId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EProductCategory oEProductCategory = new EProductCategory();
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProductCategory.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["productCategoryName"] != DBNull.Value) { oEProductCategory.productCategoryName = (string)dataReader["productCategoryName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEProductCategory.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEProductCategory.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["description"] != DBNull.Value) { oEProductCategory.description = (string)dataReader["description"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProductCategory.userId = (int)dataReader["userId"]; }
                            oEProductCategory.lProducts = dProducts.getAllCategoryProducts(oEProductCategory.productCategoryId);
                            users.Add(oEProductCategory);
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

        public List<EProductCategory> getAllCompanyProductCategory(int companyid)
        {
            List<EProductCategory> users = new List<EProductCategory>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from ProductCategory C ");
                    sQuery.AppendFormat(" where C.CompnayId={0} and C.EndDate is null order by C.productCategoryId desc", companyid);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EProductCategory oEProductCategory = new EProductCategory();
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProductCategory.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["productCategoryName"] != DBNull.Value) { oEProductCategory.productCategoryName = (string)dataReader["productCategoryName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEProductCategory.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEProductCategory.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["description"] != DBNull.Value) { oEProductCategory.description = (string)dataReader["description"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProductCategory.userId = (int)dataReader["userId"]; }

                            users.Add(oEProductCategory);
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

        public EProductCategory getSingleProductCategory(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EProductCategory oEProductCategory = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from ProductCategory C ");
                    sQuery.AppendFormat(" where C.ProductCategoryId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEProductCategory = new EProductCategory();
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProductCategory.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["productCategoryName"] != DBNull.Value) { oEProductCategory.productCategoryName = (string)dataReader["productCategoryName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEProductCategory.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEProductCategory.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["description"] != DBNull.Value) { oEProductCategory.description = (string)dataReader["description"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProductCategory.userId = (int)dataReader["userId"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEProductCategory;
        }

        public async Task<EProductCategory> addProductCategory(EProductCategory newProductCategory)
        {
            newProductCategory.createdDate= DateTime.UtcNow;
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.productCategory.AddAsync(newProductCategory);
                await context.SaveChangesAsync();
            }

            return newProductCategory;
        }
        public async Task<EProductCategory> updateProductCategory(EProductCategory ProductCategory)
        {
            EProductCategory eProductCategory = new EProductCategory();
            eProductCategory = getSingleProductCategory(ProductCategory.productCategoryId);
            if (eProductCategory == null)
            {
                throw new DomainValidationFundException("Validation : The ProductCategory is not found, make sure you are updating the correct ProductCategory");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.productCategory.Attach(ProductCategory);
                context.Entry(ProductCategory).Property(x => x.productCategoryName).IsModified = true;
                context.Entry(ProductCategory).Property(x => x.fileName).IsModified = true;
                context.Entry(ProductCategory).Property(x => x.description).IsModified = true;
  

                await context.SaveChangesAsync();
            }

            return ProductCategory;
        }
        public async Task<EProductCategory> deleteProductCategory(int Id)
        {
            EProductCategory eProductCategory = new EProductCategory();
            eProductCategory = getSingleProductCategory(Id);
            if (eProductCategory == null)
            {
                throw new DomainValidationFundException("Validation : The ProductCategory is not found, make sure you are deleting the correct ProductCategory");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.productCategory.Remove(eProductCategory);
                await context.SaveChangesAsync();

            }

            return eProductCategory;
        }


        public async Task<EProductCategory> removeProductCategory(int id)
        {
            EProductCategory eProductCategory = new EProductCategory();


            eProductCategory = getSingleProductCategory(id);
            eProductCategory.endDate = DateTime.UtcNow;

            if (eProductCategory == null)
            {
                throw new DomainValidationFundException("Validation : The ProductCategory is not found, make sure you are removing the correct ProductCategory");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.productCategory.Attach(eProductCategory);
                context.Entry(eProductCategory).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return eProductCategory;
        }


        public int gettotalProductCategoryCount()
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
                    sQuery.AppendFormat(" select count(*)as ProductCategoryCount from ProductCategory where EndDate is null ");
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

        public int getCompanytotalProductCategoryCount(int companyId)
        {
            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            int result;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" select count(*)as ProductCategoryCount from ProductCategory br ");
                    sQuery.Append(" inner join Companies C on C.CompanyID=BR.compnayId ");
                    sQuery.AppendFormat(" where BR.EndDate is null and C.CompanyID={0} ", companyId);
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

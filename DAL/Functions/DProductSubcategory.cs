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
    public class DProductSubcategory
    {
        public List<EProductSubcategory> getAllProductSubcategory()
        {
            List<EProductSubcategory> users = new List<EProductSubcategory>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from ProductSubcategory C ");
                    sQuery.Append(" where C.EndDate is null order by C.ProductSubcategoryId desc ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EProductSubcategory oEProductSubcategory = new EProductSubcategory();
                            if (dataReader["ProductSubcategoryId"] != DBNull.Value) { oEProductSubcategory.ProductSubcategoryId = (int)dataReader["ProductSubcategoryId"]; }
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProductSubcategory.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["ProductSubcategoryName"] != DBNull.Value) { oEProductSubcategory.ProductSubcategoryName = (string)dataReader["ProductSubcategoryName"]; }
                            if (dataReader["endDate"] != DBNull.Value) { oEProductSubcategory.endDate = (DateTime)dataReader["endDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProductSubcategory.userId = (int)dataReader["userId"]; }
                            if (dataReader["subCategoryThumb"] != DBNull.Value) { oEProductSubcategory.subCategoryThumb = (string)dataReader["subCategoryThumb"]; }
                            if (dataReader["subDescription"] != DBNull.Value) { oEProductSubcategory.subDescription = (string)dataReader["subDescription"]; }

                            users.Add(oEProductSubcategory);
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


        public List<EProductSubcategory> getProductBySubcategory(int categoryId)
        {
            List<EProductSubcategory> users = new List<EProductSubcategory>();
            DProducts products = new DProducts();
            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from ProductSubcategory C ");
                    sQuery.Append(" inner join ProductCategory PC on PC.productCategoryId=C.productCategoryId ");

                    sQuery.AppendFormat(" where C.productCategoryId={0} and C.EndDate is null order by C.ProductSubcategoryId  ", categoryId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EProductSubcategory oEProductSubcategory = new EProductSubcategory();
                            if (dataReader["ProductSubcategoryId"] != DBNull.Value) { oEProductSubcategory.ProductSubcategoryId = (int)dataReader["ProductSubcategoryId"]; }
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProductSubcategory.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["ProductSubcategoryName"] != DBNull.Value) { oEProductSubcategory.ProductSubcategoryName = (string)dataReader["ProductSubcategoryName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEProductSubcategory.fileName = (string)dataReader["fileName"]; }
							if (dataReader["description"] != DBNull.Value) { oEProductSubcategory.description = (string)dataReader["description"]; }
                            if (dataReader["endDate"] != DBNull.Value) { oEProductSubcategory.endDate = (DateTime)dataReader["endDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProductSubcategory.userId = (int)dataReader["userId"]; }
                            if (dataReader["subCategoryThumb"] != DBNull.Value) { oEProductSubcategory.subCategoryThumb = (string)dataReader["subCategoryThumb"]; }
                            if (dataReader["subDescription"] != DBNull.Value) { oEProductSubcategory.subDescription = (string)dataReader["subDescription"]; }

                            oEProductSubcategory.lProducts = products.getAllSubCategoryProducts(oEProductSubcategory.ProductSubcategoryId);
                            users.Add(oEProductSubcategory);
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
        public List<EProductSubcategory> getActiveSubcategory(int categoryId)
        {
            List<EProductSubcategory> users = new List<EProductSubcategory>();
            DProducts products = new DProducts();
            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append("  select distinct PC.*,SUB.* from ProductSubcategory SUB  ");
                    sQuery.Append("  inner join ProductCategory PC on PC.productCategoryId=SUB.productCategoryId  ");
                    sQuery.Append("   inner join Products P on P.ProductSubcategoryId=sub.ProductSubcategoryId ");
                    sQuery.AppendFormat("  where p.endDate is null  and SUB.EndDate is null and SUb.productCategoryId={0}  ", categoryId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EProductSubcategory oEProductSubcategory = new EProductSubcategory();
                            if (dataReader["ProductSubcategoryId"] != DBNull.Value) { oEProductSubcategory.ProductSubcategoryId = (int)dataReader["ProductSubcategoryId"]; }
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProductSubcategory.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["ProductSubcategoryName"] != DBNull.Value) { oEProductSubcategory.ProductSubcategoryName = (string)dataReader["ProductSubcategoryName"]; }
							if (dataReader["description"] != DBNull.Value) { oEProductSubcategory.description = (string)dataReader["description"]; }
                            if (dataReader["endDate"] != DBNull.Value) { oEProductSubcategory.endDate = (DateTime)dataReader["endDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProductSubcategory.userId = (int)dataReader["userId"]; }

                            if (dataReader["subCategoryThumb"] != DBNull.Value) { oEProductSubcategory.subCategoryThumb = (string)dataReader["subCategoryThumb"]; }
                            if (dataReader["subDescription"] != DBNull.Value) { oEProductSubcategory.subDescription = (string)dataReader["subDescription"]; }
                            oEProductSubcategory.lProducts = products.getAllSubCategoryProducts(oEProductSubcategory.ProductSubcategoryId);
                            users.Add(oEProductSubcategory);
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

        public List<EProductSubcategory> getProductForSubcategory(int ProductSubcategoryId)
        {
            List<EProductSubcategory> users = new List<EProductSubcategory>();
            DProducts products = new DProducts();
            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from ProductSubcategory C ");
                    sQuery.AppendFormat(" where C.ProductSubcategoryId={0} and C.EndDate is null order by C.ProductSubcategoryId s ", ProductSubcategoryId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EProductSubcategory oEProductSubcategory = new EProductSubcategory();
                            if (dataReader["ProductSubcategoryId"] != DBNull.Value) { oEProductSubcategory.ProductSubcategoryId = (int)dataReader["ProductSubcategoryId"]; }
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProductSubcategory.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["ProductSubcategoryName"] != DBNull.Value) { oEProductSubcategory.ProductSubcategoryName = (string)dataReader["ProductSubcategoryName"]; }
                            if (dataReader["endDate"] != DBNull.Value) { oEProductSubcategory.endDate = (DateTime)dataReader["endDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProductSubcategory.userId = (int)dataReader["userId"]; }
                            if (dataReader["subCategoryThumb"] != DBNull.Value) { oEProductSubcategory.subCategoryThumb = (string)dataReader["subCategoryThumb"]; }
                            if (dataReader["subDescription"] != DBNull.Value) { oEProductSubcategory.subDescription = (string)dataReader["subDescription"]; }

                            oEProductSubcategory.lProducts = products.getAllSubCategoryProducts(oEProductSubcategory.ProductSubcategoryId);
                            users.Add(oEProductSubcategory);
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



        public List<EProductSubcategory> getAllCategoryProductSubcategory(int productCategoryId)
        {
            List<EProductSubcategory> users = new List<EProductSubcategory>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" select * from ProductSubcategory PSC ");
                    sQuery.Append(" inner join ProductCategory PC on PC.productCategoryId=PSC.productCategoryId ");
                    sQuery.AppendFormat(" where PSC.productCategoryId={0} and PSC.EndDate is null order by PSC.ProductSubcategoryId  ", productCategoryId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EProductSubcategory oEProductSubcategory = new EProductSubcategory();
                            if (dataReader["ProductSubcategoryId"] != DBNull.Value) { oEProductSubcategory.ProductSubcategoryId = (int)dataReader["ProductSubcategoryId"]; }
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProductSubcategory.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["ProductSubcategoryName"] != DBNull.Value) { oEProductSubcategory.ProductSubcategoryName = (string)dataReader["ProductSubcategoryName"]; }
                            if (dataReader["endDate"] != DBNull.Value) { oEProductSubcategory.endDate = (DateTime)dataReader["endDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProductSubcategory.userId = (int)dataReader["userId"]; }
                            if (dataReader["subCategoryThumb"] != DBNull.Value) { oEProductSubcategory.subCategoryThumb = (string)dataReader["subCategoryThumb"]; }
                            if (dataReader["subDescription"] != DBNull.Value) { oEProductSubcategory.subDescription = (string)dataReader["subDescription"]; }

                            users.Add(oEProductSubcategory);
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

        public EProductSubcategory getSingleProductSubcategory(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EProductSubcategory oEProductSubcategory = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from ProductSubcategory C ");
                    sQuery.AppendFormat(" where C.ProductSubcategoryId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEProductSubcategory = new EProductSubcategory();
                            if (dataReader["ProductSubcategoryId"] != DBNull.Value) { oEProductSubcategory.ProductSubcategoryId = (int)dataReader["ProductSubcategoryId"]; }
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProductSubcategory.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["ProductSubcategoryName"] != DBNull.Value) { oEProductSubcategory.ProductSubcategoryName = (string)dataReader["ProductSubcategoryName"]; }
                            if (dataReader["endDate"] != DBNull.Value) { oEProductSubcategory.endDate = (DateTime)dataReader["endDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProductSubcategory.userId = (int)dataReader["userId"]; }
                            if (dataReader["subCategoryThumb"] != DBNull.Value) { oEProductSubcategory.subCategoryThumb = (string)dataReader["subCategoryThumb"]; }
                            if (dataReader["subDescription"] != DBNull.Value) { oEProductSubcategory.subDescription = (string)dataReader["subDescription"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEProductSubcategory;
        }

        public async Task<EProductSubcategory> addProductSubcategory(EProductSubcategory newProductSubcategory)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.ProductSubcategory.AddAsync(newProductSubcategory);
                await context.SaveChangesAsync();
            }

            return newProductSubcategory;
        }
        public async Task<EProductSubcategory> updateProductSubcategory(EProductSubcategory ProductSubcategory)
        {
            EProductSubcategory eProductSubcategory = new EProductSubcategory();
            eProductSubcategory = getSingleProductSubcategory(ProductSubcategory.ProductSubcategoryId);
            if (eProductSubcategory == null)
            {
                throw new DomainValidationFundException("Validation : The ProductSubcategory is not found, make sure you are updating the correct ProductSubcategory");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.ProductSubcategory.Attach(ProductSubcategory);
                context.Entry(ProductSubcategory).Property(x => x.ProductSubcategoryName).IsModified = true;


                await context.SaveChangesAsync();
            }

            return ProductSubcategory;
        }
        public async Task<EProductSubcategory> deleteProductSubcategory(int Id)
        {
            EProductSubcategory eProductSubcategory = new EProductSubcategory();
            eProductSubcategory = getSingleProductSubcategory(Id);
            if (eProductSubcategory == null)
            {
                throw new DomainValidationFundException("Validation : The ProductSubcategory is not found, make sure you are deleting the correct ProductSubcategory");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.ProductSubcategory.Remove(eProductSubcategory);
                await context.SaveChangesAsync();

            }

            return eProductSubcategory;
        }


        public async Task<EProductSubcategory> removeProductSubcategory(int id)
        {
            EProductSubcategory eProductSubcategory = new EProductSubcategory();


            eProductSubcategory = getSingleProductSubcategory(id);
            eProductSubcategory.endDate = DateTime.UtcNow;

            if (eProductSubcategory == null)
            {
                throw new DomainValidationFundException("Validation : The ProductSubcategory is not found, make sure you are removing the correct ProductSubcategory");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.ProductSubcategory.Attach(eProductSubcategory);
                context.Entry(eProductSubcategory).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return eProductSubcategory;
        }


        public int gettotalProductSubcategoryCount()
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
                    sQuery.AppendFormat(" select count(*)as ProductSubcategoryCount from ProductSubcategory where EndDate is null ");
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

        public int getCompanytotalProductSubcategoryCount(int companyId)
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
                    sQuery.Append(" select count(*)as ProductSubcategoryCount from ProductSubcategory br ");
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

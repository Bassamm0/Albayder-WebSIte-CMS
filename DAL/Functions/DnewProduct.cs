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
    public class DnewProduct
    {
        DProducts dProducts = new DProducts();
        public List<EnewProduct> getAllnewProduct()
        {
           
            List<EnewProduct> users = new List<EnewProduct>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from newProduct C ");
                    sQuery.Append(" where C.EndDate is null order by C.productId desc");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EnewProduct oEnewProduct = new EnewProduct();
                            if (dataReader["newProductId"] != DBNull.Value) { oEnewProduct.newProductId = (int)dataReader["newProductId"]; }
                            if (dataReader["productId"] != DBNull.Value) { oEnewProduct.productId = (int)dataReader["productId"]; }
                             if (dataReader["userId"] != DBNull.Value) { oEnewProduct.userId = (int)dataReader["userId"]; }
                            oEnewProduct.oEProducts = dProducts.getSingleProduct(oEnewProduct.productId);
                            users.Add(oEnewProduct);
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


        public List<EnewProduct> getAllCompanynewProduct(int companyid)
        {
            List<EnewProduct> users = new List<EnewProduct>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from newProduct C ");
                    sQuery.AppendFormat(" where C.CompnayId={0} and C.EndDate is null order by C.productId desc", companyid);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EnewProduct oEnewProduct = new EnewProduct();
                            if (dataReader["newProductId"] != DBNull.Value) { oEnewProduct.newProductId = (int)dataReader["newProductId"]; }
                            if (dataReader["productId"] != DBNull.Value) { oEnewProduct.productId = (int)dataReader["productId"]; }
                             if (dataReader["userId"] != DBNull.Value) { oEnewProduct.userId = (int)dataReader["userId"]; }
                            oEnewProduct.oEProducts = dProducts.getSingleProduct(oEnewProduct.productId);
                            users.Add(oEnewProduct);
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

        public EnewProduct getSinglenewProduct(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EnewProduct oEnewProduct = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from newProduct C ");
                    sQuery.AppendFormat(" where C.newProductId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEnewProduct = new EnewProduct();
                            if (dataReader["newProductId"] != DBNull.Value) { oEnewProduct.newProductId = (int)dataReader["newProductId"]; }
                            if (dataReader["productId"] != DBNull.Value) { oEnewProduct.productId = (int)dataReader["productId"]; }
                             if (dataReader["userId"] != DBNull.Value) { oEnewProduct.userId = (int)dataReader["userId"]; }
                            oEnewProduct.oEProducts = dProducts.getSingleProduct(oEnewProduct.productId);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEnewProduct;
        }

        public async Task<EnewProduct> addnewProduct(EnewProduct newnewProduct)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.newProduct.AddAsync(newnewProduct);
                await context.SaveChangesAsync();
            }

            return newnewProduct;
        }
        public async Task<EnewProduct> updatenewProduct(EnewProduct newProduct)
        {
            EnewProduct enewProduct = new EnewProduct();
            enewProduct = getSinglenewProduct(newProduct.newProductId);
            if (enewProduct == null)
            {
                throw new DomainValidationFundException("Validation : The newProduct is not found, make sure you are updating the correct newProduct");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.newProduct.Attach(newProduct);
                context.Entry(newProduct).Property(x => x.productId).IsModified = true;
 



                await context.SaveChangesAsync();
            }

            return newProduct;
        }
        public async Task<EnewProduct> deletenewProduct(int Id)
        {
            EnewProduct enewProduct = new EnewProduct();
            enewProduct = getSinglenewProduct(Id);
            if (enewProduct == null)
            {
                throw new DomainValidationFundException("Validation : The newProduct is not found, make sure you are deleting the correct newProduct");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.newProduct.Remove(enewProduct);
                await context.SaveChangesAsync();

            }

            return enewProduct;
        }


        public async Task<EnewProduct> removenewProduct(int id)
        {
            EnewProduct enewProduct = new EnewProduct();


            enewProduct = getSinglenewProduct(id);
            enewProduct.endDate = DateTime.UtcNow;

            if (enewProduct == null)
            {
                throw new DomainValidationFundException("Validation : The newProduct is not found, make sure you are removing the correct newProduct");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.newProduct.Attach(enewProduct);
                context.Entry(enewProduct).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return enewProduct;
        }


        public int gettotalnewProductCount()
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
                    sQuery.AppendFormat(" select count(*)as newProductCount from newProduct where EndDate is null ");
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

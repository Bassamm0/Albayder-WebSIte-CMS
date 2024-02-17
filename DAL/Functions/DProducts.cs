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
    public class DProducts
    {
        DproductMedia dproductMedia = new DproductMedia();
        public List<EProducts> getAllProducts()
        {
            List<EProducts> users = new List<EProducts>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select distinct *,PC.productCategoryName,PSC.ProductSubcategoryName  from Products P ");
                    sQuery.Append(" inner join ProductCategory PC on PC.productCategoryId=P.productCategoryId ");
                    sQuery.Append(" left Join ProductSubcategory PSC on PSC.ProductSubcategoryId=P.ProductSubcategoryId ");
                    sQuery.Append(" where p.endDate is null order by P.productId desc ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EProducts oEProducts = new EProducts();
                            if (dataReader["productId"] != DBNull.Value) { oEProducts.productId = (int)dataReader["productId"]; }
                            if (dataReader["productName"] != DBNull.Value) { oEProducts.productName = (string)dataReader["productName"]; }
                            if (dataReader["productCategoryName"] != DBNull.Value) { oEProducts.productCategoryName = (string)dataReader["productCategoryName"]; }
                            if (dataReader["ProductSubcategoryName"] != DBNull.Value) { oEProducts.ProductSubcategoryName = (string)dataReader["ProductSubcategoryName"]; }
                            if (dataReader["productCode"] != DBNull.Value) { oEProducts.productCode = (string)dataReader["productCode"]; }
                            if (dataReader["brief"] != DBNull.Value) { oEProducts.brief = (string)dataReader["brief"]; }
                            if (dataReader["productDescription"] != DBNull.Value) { oEProducts.productDescription = (string)dataReader["productDescription"]; }
                            if (dataReader["supplierId"] != DBNull.Value) { oEProducts.supplierId = (int)dataReader["supplierId"]; }
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProducts.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["inventeryId"] != DBNull.Value) { oEProducts.inventeryId = (int)dataReader["inventeryId"]; }
                            if (dataReader["Price"] != DBNull.Value) { oEProducts.Price = (decimal)dataReader["Price"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEProducts.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProducts.userId = (int)dataReader["userId"]; }
                            if (dataReader["ProductSubcategoryId"] != DBNull.Value) { oEProducts.ProductSubcategoryId = (int)dataReader["ProductSubcategoryId"]; }
                            oEProducts.lProductMedia = dproductMedia.getAllProductProductMedia(oEProducts.productId);
                            users.Add(oEProducts);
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


        public List<EProducts> getAllCategoryProducts(int categoryId)
        {
            List<EProducts> users = new List<EProducts>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select distinct *,PC.productCategoryName,PSC.ProductSubcategoryName from Products P ");
                    sQuery.Append(" inner join ProductCategory PC on PC.productCategoryId=P.productCategoryId ");
                    sQuery.Append(" left Join ProductSubcategory PSC on PSC.ProductSubcategoryId=P.ProductSubcategoryId ");
                    sQuery.AppendFormat(" where p.endDate is null and PC.productCategoryId={0} order by PSC.ProductSubcategoryName,P.productId desc", categoryId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EProducts oEProducts = new EProducts();
                            if (dataReader["productId"] != DBNull.Value) { oEProducts.productId = (int)dataReader["productId"]; }
                            if (dataReader["productName"] != DBNull.Value) { oEProducts.productName = (string)dataReader["productName"]; }
                            if (dataReader["ProductSubcategoryName"] != DBNull.Value) { oEProducts.ProductSubcategoryName = (string)dataReader["ProductSubcategoryName"]; }
                            if (dataReader["productCategoryName"] != DBNull.Value) { oEProducts.productCategoryName = (string)dataReader["productCategoryName"]; }
                            if (dataReader["productDescription"] != DBNull.Value) { oEProducts.productDescription = (string)dataReader["productDescription"]; }
                            if (dataReader["supplierId"] != DBNull.Value) { oEProducts.supplierId = (int)dataReader["supplierId"]; }
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProducts.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["inventeryId"] != DBNull.Value) { oEProducts.inventeryId = (int)dataReader["inventeryId"]; }
                            if (dataReader["Price"] != DBNull.Value) { oEProducts.Price = (decimal)dataReader["Price"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEProducts.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProducts.userId = (int)dataReader["userId"]; }
                            if (dataReader["productCode"] != DBNull.Value) { oEProducts.productCode = (string)dataReader["productCode"]; }
                            if (dataReader["brief"] != DBNull.Value) { oEProducts.brief = (string)dataReader["brief"]; }
                            if (dataReader["ProductSubcategoryId"] != DBNull.Value) { oEProducts.ProductSubcategoryId = (int)dataReader["ProductSubcategoryId"]; }
                            oEProducts.lProductMedia = dproductMedia.getAllProductProductMedia(oEProducts.productId);

                            users.Add(oEProducts);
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
        public List<EProducts> getAllProductsbyCategoryAndSub(int categoryId,int subCategoryId)
        {
            List<EProducts> users = new List<EProducts>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select distinct *,PC.productCategoryName,PSC.ProductSubcategoryName  from Products P ");
                    sQuery.Append(" inner join ProductCategory PC on PC.productCategoryId=P.productCategoryId ");
                    sQuery.Append(" left Join ProductSubcategory PSC on PSC.ProductSubcategoryId=P.ProductSubcategoryId ");
                    sQuery.AppendFormat(" where P.productCategoryId={0} and p.endDate is null and PSC.ProductSubcategoryId={1} order by PSC.ProductSubcategoryName,P.productId desc",categoryId ,subCategoryId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EProducts oEProducts = new EProducts();
                            if (dataReader["productId"] != DBNull.Value) { oEProducts.productId = (int)dataReader["productId"]; }
                            if (dataReader["productName"] != DBNull.Value) { oEProducts.productName = (string)dataReader["productName"]; }
                            if (dataReader["ProductSubcategoryName"] != DBNull.Value) { oEProducts.ProductSubcategoryName = (string)dataReader["ProductSubcategoryName"]; }
                            if (dataReader["productCategoryName"] != DBNull.Value) { oEProducts.productCategoryName = (string)dataReader["productCategoryName"]; }
                            if (dataReader["productDescription"] != DBNull.Value) { oEProducts.productDescription = (string)dataReader["productDescription"]; }
                            if (dataReader["supplierId"] != DBNull.Value) { oEProducts.supplierId = (int)dataReader["supplierId"]; }
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProducts.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["inventeryId"] != DBNull.Value) { oEProducts.inventeryId = (int)dataReader["inventeryId"]; }
                            if (dataReader["Price"] != DBNull.Value) { oEProducts.Price = (decimal)dataReader["Price"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEProducts.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProducts.userId = (int)dataReader["userId"]; }
                            if (dataReader["productCode"] != DBNull.Value) { oEProducts.productCode = (string)dataReader["productCode"]; }
                            if (dataReader["brief"] != DBNull.Value) { oEProducts.brief = (string)dataReader["brief"]; }
                            if (dataReader["ProductSubcategoryId"] != DBNull.Value) { oEProducts.ProductSubcategoryId = (int)dataReader["ProductSubcategoryId"]; }
                            oEProducts.lProductMedia = dproductMedia.getAllProductProductMedia(oEProducts.productId);

                            users.Add(oEProducts);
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

        public List<EProducts> getAllSubCategoryProducts(int subCategoryId)
        {
            List<EProducts> users = new List<EProducts>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select distinct *,PC.productCategoryName,PSC.ProductSubcategoryName  from Products P ");
                    sQuery.Append(" inner join ProductCategory PC on PC.productCategoryId=P.productCategoryId ");
                    sQuery.Append(" left Join ProductSubcategory PSC on PSC.ProductSubcategoryId=P.ProductSubcategoryId ");
                    sQuery.AppendFormat(" where p.endDate is null and PSC.ProductSubcategoryId={0} order by PSC.ProductSubcategoryName,P.productId desc", subCategoryId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EProducts oEProducts = new EProducts();
                            if (dataReader["productId"] != DBNull.Value) { oEProducts.productId = (int)dataReader["productId"]; }
                            if (dataReader["productName"] != DBNull.Value) { oEProducts.productName = (string)dataReader["productName"]; }
                            if (dataReader["ProductSubcategoryName"] != DBNull.Value) { oEProducts.ProductSubcategoryName = (string)dataReader["ProductSubcategoryName"]; }
                            if (dataReader["productCategoryName"] != DBNull.Value) { oEProducts.productCategoryName = (string)dataReader["productCategoryName"]; }
                            if (dataReader["productDescription"] != DBNull.Value) { oEProducts.productDescription = (string)dataReader["productDescription"]; }
                            if (dataReader["supplierId"] != DBNull.Value) { oEProducts.supplierId = (int)dataReader["supplierId"]; }
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProducts.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["inventeryId"] != DBNull.Value) { oEProducts.inventeryId = (int)dataReader["inventeryId"]; }
                            if (dataReader["Price"] != DBNull.Value) { oEProducts.Price = (decimal)dataReader["Price"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEProducts.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProducts.userId = (int)dataReader["userId"]; }
                            if (dataReader["productCode"] != DBNull.Value) { oEProducts.productCode = (string)dataReader["productCode"]; }
                            if (dataReader["brief"] != DBNull.Value) { oEProducts.brief = (string)dataReader["brief"]; }
                            if (dataReader["ProductSubcategoryId"] != DBNull.Value) { oEProducts.ProductSubcategoryId = (int)dataReader["ProductSubcategoryId"]; }
                            oEProducts.lProductMedia = dproductMedia.getAllProductProductMedia(oEProducts.productId);

                            users.Add(oEProducts);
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

        public EProducts getSingleProduct(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EProducts oEProducts = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select *,PC.productCategoryName,PSC.ProductSubcategoryName   from Products P ");
                    sQuery.Append(" inner join ProductCategory PC on PC.productCategoryId=P.productCategoryId ");
                    sQuery.Append(" left Join ProductSubcategory PSC on PSC.ProductSubcategoryId=P.ProductSubcategoryId ");
                    sQuery.AppendFormat(" where P.ProductId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEProducts = new EProducts();
                            if (dataReader["productId"] != DBNull.Value) { oEProducts.productId = (int)dataReader["productId"]; }
                            if (dataReader["productCategoryName"] != DBNull.Value) { oEProducts.productCategoryName = (string)dataReader["productCategoryName"]; }
                            if (dataReader["ProductSubcategoryName"] != DBNull.Value) { oEProducts.ProductSubcategoryName = (string)dataReader["ProductSubcategoryName"]; }
                            if (dataReader["productName"] != DBNull.Value) { oEProducts.productName = (string)dataReader["productName"]; }
                            if (dataReader["productDescription"] != DBNull.Value) { oEProducts.productDescription = (string)dataReader["productDescription"]; }
                            if (dataReader["supplierId"] != DBNull.Value) { oEProducts.supplierId = (int)dataReader["supplierId"]; }
                            if (dataReader["productCategoryId"] != DBNull.Value) { oEProducts.productCategoryId = (int)dataReader["productCategoryId"]; }
                            if (dataReader["ProductSubcategoryId"] != DBNull.Value) { oEProducts.ProductSubcategoryId = (int)dataReader["ProductSubcategoryId"]; }
                            if (dataReader["inventeryId"] != DBNull.Value) { oEProducts.inventeryId = (int)dataReader["inventeryId"]; }
                            if (dataReader["Price"] != DBNull.Value) { oEProducts.Price = (decimal)dataReader["Price"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEProducts.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEProducts.userId = (int)dataReader["userId"]; }
                            if (dataReader["brief"] != DBNull.Value) { oEProducts.brief = (string)dataReader["brief"]; }
                            if (dataReader["productCode"] != DBNull.Value) { oEProducts.productCode = (string)dataReader["productCode"]; }
                            oEProducts.lProductMedia = dproductMedia.getAllProductProductMedia(oEProducts.productId);

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEProducts;
        }

        public async Task<EProducts> addProducts(EProducts newProducts)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.Products.AddAsync(newProducts);
                await context.SaveChangesAsync();
            }

            return newProducts;
        }
        public async Task<EProducts> updateProduct(EProducts Products)
        {
            EProducts eProducts = new EProducts();
            eProducts = getSingleProduct(Products.productId);
            if (eProducts == null)
            {
                throw new DomainValidationFundException("Validation : The Products is not found, make sure you are updating the correct Products");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Products.Attach(Products);
                context.Entry(Products).Property(x => x.productName).IsModified = true;
                context.Entry(Products).Property(x => x.productDescription).IsModified = true;
                context.Entry(Products).Property(x => x.supplierId).IsModified = true;
                context.Entry(Products).Property(x => x.productCategoryId).IsModified = true;
                context.Entry(Products).Property(x => x.inventeryId).IsModified = true;
                context.Entry(Products).Property(x => x.Price).IsModified = true;
                context.Entry(Products).Property(x => x.productCode).IsModified = true;
                context.Entry(Products).Property(x => x.ProductSubcategoryId).IsModified = true;
                context.Entry(Products).Property(x => x.brief).IsModified = true;
             


                await context.SaveChangesAsync();
            }

            return Products;
        }
        public async Task<EProducts> deleteProduct(int Id)
        {
            EProducts eProducts = new EProducts();
            eProducts = getSingleProduct(Id);
            if (eProducts == null)
            {
                throw new DomainValidationFundException("Validation : The Products is not found, make sure you are deleting the correct Products");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Products.Remove(eProducts);
                await context.SaveChangesAsync();

            }

            return eProducts;
        }


        public async Task<EProducts> removeProduct(int id)
        {
            EProducts eProducts = new EProducts();


            eProducts = getSingleProduct(id);
            eProducts.endDate = DateTime.UtcNow;

            if (eProducts == null)
            {
                throw new DomainValidationFundException("Validation : The Products is not found, make sure you are removing the correct Products");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Products.Attach(eProducts);
                context.Entry(eProducts).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return eProducts;
        }


        public int gettotalProductsCount()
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
                    sQuery.AppendFormat(" select count(*)as ProductsCount from Products where EndDate is null ");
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


		public List<ESearchRes> search(string keyword)
		{
			List<ESearchRes> users = new List<ESearchRes>();

			var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
			var conn = context.Database.GetDbConnection();
			try
			{
				conn.Open();
				using (var command = conn.CreateCommand())
				{

					StringBuilder sQuery = new StringBuilder();
					sQuery.Append(" select p.productId id,P.productName name,p.productDescription description, PC.productCategoryName category,PM.fileName,'product' type ");
					sQuery.Append(" from products p  ");
					sQuery.Append(" left join productMedia PM on PM.productId=P.productId ");
					sQuery.Append(" inner join ProductCategory PC on PC.productCategoryId=P.productCategoryId ");
					sQuery.AppendFormat(" where PM.endDate is null and p.endDate is null and p.productName like'%{0}%' or  p.productDescription like'%{0}%' or  p.productCode like'%{0}%' ",keyword);
					sQuery.Append(" union ");
					sQuery.Append(" select s.sparepartId id,s.sparepartName,s.sparepartDescription description, SC.SpareparteCategoryName category,SM.fileName,'sparepart' type ");
					sQuery.Append(" from Spareparts s  ");
					sQuery.Append(" left join sparepartMedia SM on SM.sparepartId=s.sparepartId ");
					sQuery.Append(" inner join SpareparteCategory SC on SC.SpareparteCategoryId=S.SpareparteCategoryId ");
					sQuery.AppendFormat(" where SM.endDate is null  and s.endDate is null  and s.sparepartName like'%{0}%' or s.sparepartDescription like'%{0}%' or s.sparepartCode like'%{0}%' ",keyword);
					sQuery.AppendFormat(" order by id desc ");

					command.CommandText = sQuery.ToString();
					DbDataReader dataReader = command.ExecuteReader();

					if (dataReader.HasRows)
					{
						while (dataReader.Read())
						{
							ESearchRes oEProducts = new ESearchRes();
                            if (dataReader["id"] != DBNull.Value) { oEProducts.id = (int)dataReader["id"]; }
                            if (dataReader["name"] != DBNull.Value) { oEProducts.name = (string)dataReader["name"]; }
                            if (dataReader["description"] != DBNull.Value) { oEProducts.description = (string)dataReader["description"]; }
                            if (dataReader["category"] != DBNull.Value) { oEProducts.category = (string)dataReader["category"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEProducts.fileName = (string)dataReader["fileName"]; }
							if (dataReader["type"] != DBNull.Value) { oEProducts.type = (string)dataReader["type"]; }
                           

                            users.Add(oEProducts);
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


	}
}

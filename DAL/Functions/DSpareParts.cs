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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace DAL.Functions
{
    public class DSpareParts
    {
     DsparepartMedia dsparepartMedia = new DsparepartMedia();


      
       public List<ESpareParts> getAllSpareParts()
        {
            List<ESpareParts> users = new List<ESpareParts>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" select distinct *  from Spareparts SP ");
                    sQuery.Append(" left join SpareparteCategory SPC on SPC.SpareparteCategoryId=SP.SpareparteCategoryId ");
                    sQuery.Append(" left join supplier S on S.supplierId=SP.supplierId ");
                    sQuery.AppendFormat(" left join inventery inv on inv.inventeryId=SP.inventeryId where  SP.endDate is null " );

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            ESpareParts oESpareParts = new ESpareParts();
                            if (dataReader["sparepartId"] != DBNull.Value) { oESpareParts.sparepartId = (int)dataReader["sparepartId"]; }
                            if (dataReader["description"] != DBNull.Value) { oESpareParts.description = (string)dataReader["description"]; }
                            if (dataReader["supplierName"] != DBNull.Value) { oESpareParts.supplierName = (string)dataReader["supplierName"]; }
                            if (dataReader["sparepartName"] != DBNull.Value) { oESpareParts.sparepartName = (string)dataReader["sparepartName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oESpareParts.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["quantity"] != DBNull.Value) { oESpareParts.quantity = (int)dataReader["quantity"]; }
                            if (dataReader["sparepartDescription"] != DBNull.Value) { oESpareParts.sparepartDescription = (string)dataReader["sparepartDescription"]; }
                            if (dataReader["supplierId"] != DBNull.Value) { oESpareParts.supplierId = (int)dataReader["supplierId"]; }
                            if (dataReader["sparepartCode"] != DBNull.Value) { oESpareParts.sparepartCode = (string)dataReader["sparepartCode"]; }
                            if (dataReader["inventeryId"] != DBNull.Value) { oESpareParts.inventeryId = (int)dataReader["inventeryId"]; }
                            if (dataReader["Price"] != DBNull.Value) { oESpareParts.Price = (decimal)dataReader["Price"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oESpareParts.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oESpareParts.userId = (int)dataReader["userId"]; }
                            if (dataReader["SpareparteCategoryId"] != DBNull.Value) { oESpareParts.SpareparteCategoryId = (int)dataReader["SpareparteCategoryId"]; }
                            if (dataReader["SpareparteCategoryName"] != DBNull.Value) { oESpareParts.SpareparteCategoryName = (string)dataReader["SpareparteCategoryName"]; }
                            if (dataReader["brief"] != DBNull.Value) { oESpareParts.brief = (string)dataReader["brief"]; }
                            oESpareParts.lSpareMedia = dsparepartMedia.getSparePartMedia(oESpareParts.sparepartId);
                            users.Add(oESpareParts);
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

        public List<ESpareParts> getsparepartbycategory(int id)
		{
			List<ESpareParts> users = new List<ESpareParts>();

			var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
			var conn = context.Database.GetDbConnection();
			try
			{
				conn.Open();
				using (var command = conn.CreateCommand())
				{

					StringBuilder sQuery = new StringBuilder();
					sQuery.Append(" select distinct *  from Spareparts SP ");
					sQuery.Append(" left join SpareparteCategory SPC on SPC.SpareparteCategoryId=SP.SpareparteCategoryId ");
					sQuery.Append(" left join supplier S on S.supplierId=SP.supplierId ");
 					sQuery.AppendFormat(" left join inventery inv on inv.inventeryId=SP.inventeryId where SP.SpareparteCategoryId={0} and SP.endDate is null ",id);

					command.CommandText = sQuery.ToString();
					DbDataReader dataReader = command.ExecuteReader();

					if (dataReader.HasRows)
					{
						while (dataReader.Read())
						{
							ESpareParts oESpareParts = new ESpareParts();
							if (dataReader["sparepartId"] != DBNull.Value) { oESpareParts.sparepartId = (int)dataReader["sparepartId"]; }
							if (dataReader["description"] != DBNull.Value) { oESpareParts.description = (string)dataReader["description"]; }
							if (dataReader["supplierName"] != DBNull.Value) { oESpareParts.supplierName = (string)dataReader["supplierName"]; }
							if (dataReader["sparepartName"] != DBNull.Value) { oESpareParts.sparepartName = (string)dataReader["sparepartName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oESpareParts.fileName = (string)dataReader["fileName"]; }
							if (dataReader["quantity"] != DBNull.Value) { oESpareParts.quantity = (int)dataReader["quantity"]; }
							if (dataReader["sparepartDescription"] != DBNull.Value) { oESpareParts.sparepartDescription = (string)dataReader["sparepartDescription"]; }
							if (dataReader["supplierId"] != DBNull.Value) { oESpareParts.supplierId = (int)dataReader["supplierId"]; }
							if (dataReader["sparepartCode"] != DBNull.Value) { oESpareParts.sparepartCode = (string)dataReader["sparepartCode"]; }
							if (dataReader["inventeryId"] != DBNull.Value) { oESpareParts.inventeryId = (int)dataReader["inventeryId"]; }
							if (dataReader["Price"] != DBNull.Value) { oESpareParts.Price = (decimal)dataReader["Price"]; }
							if (dataReader["createdDate"] != DBNull.Value) { oESpareParts.createdDate = (DateTime)dataReader["createdDate"]; }
							if (dataReader["userId"] != DBNull.Value) { oESpareParts.userId = (int)dataReader["userId"]; }
							if (dataReader["SpareparteCategoryId"] != DBNull.Value) { oESpareParts.SpareparteCategoryId = (int)dataReader["SpareparteCategoryId"]; }
							if (dataReader["SpareparteCategoryName"] != DBNull.Value) { oESpareParts.SpareparteCategoryName = (string)dataReader["SpareparteCategoryName"]; }
							if (dataReader["brief"] != DBNull.Value) { oESpareParts.brief = (string)dataReader["brief"]; }
							oESpareParts.lSpareMedia = dsparepartMedia.getSparePartMedia(oESpareParts.sparepartId);
							users.Add(oESpareParts);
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

		public List<ESpareParts> getAllCompanySpareParts(int companyid)
        {
            List<ESpareParts> users = new List<ESpareParts>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" select distinct *,SPM.fileName,SPM.mediaTypeId,SPM.thumbFileName from Spareparts SP ");
                    sQuery.Append(" left join SpareparteCategory SPC on SPC.SpareparteCategoryId=SP.SpareparteCategoryId ");
                    sQuery.Append(" left join supplier S on S.supplierId=SP.supplierId ");
                    sQuery.Append(" left join sparepartMedia SPM on SPM.sparepartId=SP.sparepartId ");
                    sQuery.Append(" left join inventery inv on inv.inventeryId=SP.inventeryId where  SP.endDate is null order by SP.sparepartId desc ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            ESpareParts oESpareParts = new ESpareParts();
                            if (dataReader["sparepartId"] != DBNull.Value) { oESpareParts.sparepartId = (int)dataReader["sparepartId"]; }
                            if (dataReader["supplierName"] != DBNull.Value) { oESpareParts.supplierName = (string)dataReader["supplierName"]; }
                            if (dataReader["sparepartName"] != DBNull.Value) { oESpareParts.sparepartName = (string)dataReader["sparepartName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oESpareParts.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["quantity"] != DBNull.Value) { oESpareParts.quantity = (int)dataReader["quantity"]; }
                            if (dataReader["sparepartDescription"] != DBNull.Value) { oESpareParts.sparepartDescription = (string)dataReader["sparepartDescription"]; }
                            if (dataReader["supplierId"] != DBNull.Value) { oESpareParts.supplierId = (int)dataReader["supplierId"]; }
                            if (dataReader["sparepartCode"] != DBNull.Value) { oESpareParts.sparepartCode = (string)dataReader["sparepartCode"]; }
                            if (dataReader["inventeryId"] != DBNull.Value) { oESpareParts.inventeryId = (int)dataReader["inventeryId"]; }
                            if (dataReader["Price"] != DBNull.Value) { oESpareParts.Price = (decimal)dataReader["Price"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oESpareParts.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oESpareParts.userId = (int)dataReader["userId"]; }
                            if (dataReader["SpareparteCategoryId"] != DBNull.Value) { oESpareParts.SpareparteCategoryId = (int)dataReader["SpareparteCategoryId"]; }
                            if (dataReader["SpareparteCategoryName"] != DBNull.Value) { oESpareParts.SpareparteCategoryName = (string)dataReader["SpareparteCategoryName"]; }
							if (dataReader["brief"] != DBNull.Value) { oESpareParts.brief = (string)dataReader["brief"]; }
							oESpareParts.lSpareMedia = dsparepartMedia.getSparePartMedia(oESpareParts.sparepartId);
                            users.Add(oESpareParts);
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

        public ESpareParts getSinglesparepart(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            ESpareParts oESpareParts = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" select * from Spareparts SP ");
                    sQuery.Append(" left join SpareparteCategory SPC on SPC.SpareparteCategoryId=SP.SpareparteCategoryId ");
                    sQuery.Append(" left join supplier S on S.supplierId=SP.supplierId ");
                    sQuery.Append(" left join inventery inv on inv.inventeryId=SP.inventeryId ");
                    sQuery.AppendFormat(" where SP.SparePartId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();
                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oESpareParts = new ESpareParts();
                            if (dataReader["sparepartId"] != DBNull.Value) { oESpareParts.sparepartId = (int)dataReader["sparepartId"]; }
                            if (dataReader["supplierName"] != DBNull.Value) { oESpareParts.supplierName = (string)dataReader["supplierName"]; }
                            if (dataReader["sparepartName"] != DBNull.Value) { oESpareParts.sparepartName = (string)dataReader["sparepartName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oESpareParts.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["quantity"] != DBNull.Value) { oESpareParts.quantity = (int)dataReader["quantity"]; }
                            if (dataReader["sparepartDescription"] != DBNull.Value) { oESpareParts.sparepartDescription = (string)dataReader["sparepartDescription"]; }
                            if (dataReader["supplierId"] != DBNull.Value) { oESpareParts.supplierId = (int)dataReader["supplierId"]; }
                            if (dataReader["sparepartCode"] != DBNull.Value) { oESpareParts.sparepartCode = (string)dataReader["sparepartCode"]; }
                            if (dataReader["inventeryId"] != DBNull.Value) { oESpareParts.inventeryId = (int)dataReader["inventeryId"]; }
                            if (dataReader["Price"] != DBNull.Value) { oESpareParts.Price = (decimal)dataReader["Price"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oESpareParts.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oESpareParts.userId = (int)dataReader["userId"]; }
                            if (dataReader["SpareparteCategoryId"] != DBNull.Value) { oESpareParts.SpareparteCategoryId = (int)dataReader["SpareparteCategoryId"]; }
                            if (dataReader["SpareparteCategoryName"] != DBNull.Value) { oESpareParts.SpareparteCategoryName = (string)dataReader["SpareparteCategoryName"]; }
							if (dataReader["brief"] != DBNull.Value) { oESpareParts.brief = (string)dataReader["brief"]; }
							oESpareParts.lSpareMedia = dsparepartMedia.getSparePartMedia(oESpareParts.sparepartId);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oESpareParts;
        }

        public async Task<ESpareParts> addSpareParts(ESpareParts newSpareParts)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.SpareParts.AddAsync(newSpareParts);
                await context.SaveChangesAsync();
            }

            return newSpareParts;
        }
        public async Task<ESpareParts> updatesparepart(ESpareParts SpareParts)
        {
            ESpareParts eSpareParts = new ESpareParts();
            eSpareParts = getSinglesparepart(SpareParts.sparepartId);
            if (eSpareParts == null)
            {
                throw new DomainValidationFundException("Validation : The SpareParts is not found, make sure you are updating the correct SpareParts");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.SpareParts.Attach(SpareParts);
                context.Entry(SpareParts).Property(x => x.sparepartName).IsModified = true;
                context.Entry(SpareParts).Property(x => x.sparepartDescription).IsModified = true;
                context.Entry(SpareParts).Property(x => x.supplierId).IsModified = true;
                context.Entry(SpareParts).Property(x => x.sparepartCode).IsModified = true;
                context.Entry(SpareParts).Property(x => x.inventeryId).IsModified = true;
                context.Entry(SpareParts).Property(x => x.Price).IsModified = true;
                context.Entry(SpareParts).Property(x => x.SpareparteCategoryId).IsModified = true;
				context.Entry(SpareParts).Property(x => x.brief).IsModified = true;



                await context.SaveChangesAsync();
            }

            return SpareParts;
        }
        public async Task<ESpareParts> deletesparepart(int Id)
        {
            ESpareParts eSpareParts = new ESpareParts();
            eSpareParts = getSinglesparepart(Id);
            if (eSpareParts == null)
            {
                throw new DomainValidationFundException("Validation : The SpareParts is not found, make sure you are deleting the correct SpareParts");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.SpareParts.Remove(eSpareParts);
                await context.SaveChangesAsync();

            }

            return eSpareParts;
        }


        public async Task<ESpareParts> removesparepart(int id)
        {
            ESpareParts eSpareParts = new ESpareParts();


            eSpareParts = getSinglesparepart(id);
            eSpareParts.endDate = DateTime.UtcNow;

            if (eSpareParts == null)
            {
                throw new DomainValidationFundException("Validation : The SpareParts is not found, make sure you are removing the correct SpareParts");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.SpareParts.Attach(eSpareParts);
                context.Entry(eSpareParts).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return eSpareParts;
        }


        public int gettotalSparePartsCount()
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
                    sQuery.AppendFormat(" select count(*)as SparePartsCount from SpareParts where EndDate is null ");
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

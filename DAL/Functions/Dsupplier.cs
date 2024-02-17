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
    public class Dsupplier
    {
        public List<Esupplier> getAllsupplier()
        {
            List<Esupplier> users = new List<Esupplier>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from supplier C ");
                    sQuery.Append(" where C.EndDate is null order by C.supplierName ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            Esupplier oEsupplier = new Esupplier();
                            if (dataReader["supplierId"] != DBNull.Value) { oEsupplier.supplierId = (int)dataReader["supplierId"]; }
                            if (dataReader["supplierName"] != DBNull.Value) { oEsupplier.supplierName = (string)dataReader["supplierName"]; }
                             if (dataReader["userId"] != DBNull.Value) { oEsupplier.userId = (int)dataReader["userId"]; }

                            users.Add(oEsupplier);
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


        public List<Esupplier> getAllCompanysupplier(int companyid)
        {
            List<Esupplier> users = new List<Esupplier>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from supplier C ");
                    sQuery.AppendFormat(" where C.CompnayId={0} and C.EndDate is null order by C.supplierName", companyid);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            Esupplier oEsupplier = new Esupplier();
                            if (dataReader["supplierId"] != DBNull.Value) { oEsupplier.supplierId = (int)dataReader["supplierId"]; }
                            if (dataReader["supplierName"] != DBNull.Value) { oEsupplier.supplierName = (string)dataReader["supplierName"]; }
                             if (dataReader["userId"] != DBNull.Value) { oEsupplier.userId = (int)dataReader["userId"]; }

                            users.Add(oEsupplier);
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

        public Esupplier getSinglesupplier(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            Esupplier oEsupplier = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from supplier C ");
                    sQuery.AppendFormat(" where C.supplierId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEsupplier = new Esupplier();
                            if (dataReader["supplierId"] != DBNull.Value) { oEsupplier.supplierId = (int)dataReader["supplierId"]; }
                            if (dataReader["supplierName"] != DBNull.Value) { oEsupplier.supplierName = (string)dataReader["supplierName"]; }
                             if (dataReader["userId"] != DBNull.Value) { oEsupplier.userId = (int)dataReader["userId"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEsupplier;
        }

        public async Task<Esupplier> addsupplier(Esupplier newsupplier)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.supplier.AddAsync(newsupplier);
                await context.SaveChangesAsync();
            }

            return newsupplier;
        }
        public async Task<Esupplier> updatesupplier(Esupplier supplier)
        {
            Esupplier esupplier = new Esupplier();
            esupplier = getSinglesupplier(supplier.supplierId);
            if (esupplier == null)
            {
                throw new DomainValidationFundException("Validation : The supplier is not found, make sure you are updating the correct supplier");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.supplier.Attach(supplier);
                context.Entry(supplier).Property(x => x.supplierName).IsModified = true;
 



                await context.SaveChangesAsync();
            }

            return supplier;
        }
        public async Task<Esupplier> deletesupplier(int Id)
        {
            Esupplier esupplier = new Esupplier();
            esupplier = getSinglesupplier(Id);
            if (esupplier == null)
            {
                throw new DomainValidationFundException("Validation : The supplier is not found, make sure you are deleting the correct supplier");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.supplier.Remove(esupplier);
                await context.SaveChangesAsync();

            }

            return esupplier;
        }


        public async Task<Esupplier> removesupplier(int id)
        {
            Esupplier esupplier = new Esupplier();


            esupplier = getSinglesupplier(id);
            esupplier.endDate = DateTime.UtcNow;

            if (esupplier == null)
            {
                throw new DomainValidationFundException("Validation : The supplier is not found, make sure you are removing the correct supplier");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.supplier.Attach(esupplier);
                context.Entry(esupplier).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return esupplier;
        }


        public int gettotalsupplierCount()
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
                    sQuery.AppendFormat(" select count(*)as supplierCount from supplier where EndDate is null ");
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

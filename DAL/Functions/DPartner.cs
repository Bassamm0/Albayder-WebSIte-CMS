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
    public class DPartner
    {
        public List<EPartner> getAllPartner()
        {
            List<EPartner> lPartner = new List<EPartner>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from Partner C ");
                    sQuery.Append(" where C.endDate is null order by C.PartnerId desc");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EPartner oEPartner = new EPartner();
                            if (dataReader["PartnerId"] != DBNull.Value) { oEPartner.PartnerId = (int)dataReader["PartnerId"]; }
                            if (dataReader["URL"] != DBNull.Value) { oEPartner.URL = (string)dataReader["URL"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEPartner.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["UserId"] != DBNull.Value) { oEPartner.UserId = (int)dataReader["UserId"]; }

                            lPartner.Add(oEPartner);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return lPartner;
        }


        public List<EPartner> getAllCompanyPartner(int companyid)
        {
            List<EPartner> lPartner = new List<EPartner>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from Partner C ");
                    sQuery.AppendFormat(" where C.PartnerId={0} and C.endDate is null order C.PartnerId desc", companyid);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EPartner oEPartner = new EPartner();
                            if (dataReader["PartnerId"] != DBNull.Value) { oEPartner.PartnerId = (int)dataReader["PartnerId"]; }
                            if (dataReader["URL"] != DBNull.Value) { oEPartner.URL = (string)dataReader["URL"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEPartner.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["UserId"] != DBNull.Value) { oEPartner.UserId = (int)dataReader["UserId"]; }

                            lPartner.Add(oEPartner);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return lPartner;
        }

        public EPartner getSinglePartner(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EPartner oEPartner = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from Partner C ");
                    sQuery.AppendFormat(" where C.PartnerId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEPartner = new EPartner();
                            if (dataReader["PartnerId"] != DBNull.Value) { oEPartner.PartnerId = (int)dataReader["PartnerId"]; }
                            if (dataReader["URL"] != DBNull.Value) { oEPartner.URL = (string)dataReader["URL"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEPartner.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["UserId"] != DBNull.Value) { oEPartner.UserId = (int)dataReader["UserId"]; }


                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEPartner;
        }

        public async Task<EPartner> addPartner(EPartner newPartner)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.Partner.AddAsync(newPartner);
                await context.SaveChangesAsync();
            }

            return newPartner;
        }
        public async Task<EPartner> updatePartner(EPartner Partner)
        {
            EPartner ePartner = new EPartner();
            ePartner = getSinglePartner(Partner.PartnerId);
            if (ePartner == null)
            {
                throw new DomainValidationFundException("Validation : The Partner is not found, make sure you are updating the correct Partner");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Partner.Attach(Partner);
                context.Entry(Partner).Property(x => x.URL).IsModified = true;
                context.Entry(Partner).Property(x => x.fileName).IsModified = true;
 
                await context.SaveChangesAsync();
            }

            return Partner;
        }
        public async Task<EPartner> deletePartner(int Id)
        {
            EPartner ePartner = new EPartner();
            ePartner = getSinglePartner(Id);
            if (ePartner == null)
            {
                throw new DomainValidationFundException("Validation : The Partner is not found, make sure you are deleting the correct Partner");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Partner.Remove(ePartner);
                await context.SaveChangesAsync();

            }

            return ePartner;
        }


        public async Task<EPartner> removePartner(int id)
        {
            EPartner ePartner = new EPartner();


            ePartner = getSinglePartner(id);
            ePartner.endDate = DateTime.UtcNow;

            if (ePartner == null)
            {
                throw new DomainValidationFundException("Validation : The Partner is not found, make sure you are removing the correct Partner");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Partner.Attach(ePartner);
                context.Entry(ePartner).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return ePartner;
        }

    }
}

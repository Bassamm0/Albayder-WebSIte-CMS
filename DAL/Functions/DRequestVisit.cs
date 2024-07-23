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
    public class DRequestVisit
    {
        public List<ERequestVisit> getAllRequestVisit()
        {
            List<ERequestVisit> users = new List<ERequestVisit>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append("  Select * from RequestVisit R ");
                    sQuery.Append("  inner join ticketStatus TS on TS.ticketStatusId=R.statusId ");
                    sQuery.Append("  inner join SiteVistType SVT on SVT.SiteVistTypeId = R.SiteVistTypeId ");

                    sQuery.Append(" where R.EndDate is null order by R.creationDate ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            ERequestVisit oERequestVisit = new ERequestVisit();
                            if (dataReader["requestVisitId"] != DBNull.Value) { oERequestVisit.requestVisitId = (int)dataReader["requestVisitId"]; }
                            if (dataReader["UserId"] != DBNull.Value) { oERequestVisit.UserId = (int)dataReader["UserId"]; }
                            if (dataReader["company"] != DBNull.Value) { oERequestVisit.company = (string)dataReader["company"]; }
                            if (dataReader["note"] != DBNull.Value) { oERequestVisit.note = (string)dataReader["note"]; }
                            if (dataReader["statusId"] != DBNull.Value) { oERequestVisit.statusId = (int)dataReader["statusId"]; }
                            if (dataReader["creationDate"] != DBNull.Value) { oERequestVisit.creationDate = (DateTime)dataReader["creationDate"]; }
                            if (dataReader["requestVisitDate"] != DBNull.Value) { oERequestVisit.requestVisitDate = (DateTime)dataReader["requestVisitDate"]; }
                            if (dataReader["SiteVistTypeId"] != DBNull.Value) { oERequestVisit.SiteVistTypeId = (int)dataReader["SiteVistTypeId"]; }
                            if (dataReader["StatusName"] != DBNull.Value) { oERequestVisit.StatusName = (string)dataReader["StatusName"]; }
                            if (dataReader["VistTypeName"] != DBNull.Value) { oERequestVisit.VistTypeName = (string)dataReader["VistTypeName"]; }


                            users.Add(oERequestVisit);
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


        public List<ERequestVisit> getAllOpenUserRequestVisit(int userId)
        {
            List<ERequestVisit> users = new List<ERequestVisit>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append("  Select * from RequestVisit R ");
                    sQuery.Append("  inner join ticketStatus TS on TS.ticketStatusId=R.statusId ");
                    sQuery.Append("  inner join SiteVistType SVT on SVT.SiteVistTypeId = R.SiteVistTypeId ");
                     sQuery.AppendFormat(" where R.UserId={0} and R.statusId !='7' and R.EndDate is null order by R.creationDate", userId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            ERequestVisit oERequestVisit = new ERequestVisit();
                            if (dataReader["requestVisitId"] != DBNull.Value) { oERequestVisit.requestVisitId = (int)dataReader["requestVisitId"]; }
                            if (dataReader["UserId"] != DBNull.Value) { oERequestVisit.UserId = (int)dataReader["UserId"]; }
                            if (dataReader["company"] != DBNull.Value) { oERequestVisit.company = (string)dataReader["company"]; }
                            if (dataReader["note"] != DBNull.Value) { oERequestVisit.note = (string)dataReader["note"]; }
                            if (dataReader["statusId"] != DBNull.Value) { oERequestVisit.statusId = (int)dataReader["statusId"]; }
                            if (dataReader["creationDate"] != DBNull.Value) { oERequestVisit.creationDate = (DateTime)dataReader["creationDate"]; }
                            if (dataReader["requestVisitDate"] != DBNull.Value) { oERequestVisit.requestVisitDate = (DateTime)dataReader["requestVisitDate"]; }
                            if (dataReader["SiteVistTypeId"] != DBNull.Value) { oERequestVisit.SiteVistTypeId = (int)dataReader["SiteVistTypeId"]; }
                            if (dataReader["StatusName"] != DBNull.Value) { oERequestVisit.StatusName = (string)dataReader["StatusName"]; }
                            if (dataReader["VistTypeName"] != DBNull.Value) { oERequestVisit.VistTypeName = (string)dataReader["VistTypeName"]; }


                            users.Add(oERequestVisit);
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

        public List<ERequestVisit> getAllClosedUserRequestVisit(int userId)
        {
            List<ERequestVisit> users = new List<ERequestVisit>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append("  Select * from RequestVisit R ");
                    sQuery.Append("  inner join ticketStatus TS on TS.ticketStatusId=R.statusId ");
                    sQuery.Append("  inner join SiteVistType SVT on SVT.SiteVistTypeId = R.SiteVistTypeId ");
                    sQuery.AppendFormat(" where R.UserId={0} and R.statusId ='7' and  R.EndDate is null order by R.creationDate", userId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            ERequestVisit oERequestVisit = new ERequestVisit();
                            if (dataReader["requestVisitId"] != DBNull.Value) { oERequestVisit.requestVisitId = (int)dataReader["requestVisitId"]; }
                            if (dataReader["UserId"] != DBNull.Value) { oERequestVisit.UserId = (int)dataReader["UserId"]; }
                            if (dataReader["company"] != DBNull.Value) { oERequestVisit.company = (string)dataReader["company"]; }
                            if (dataReader["note"] != DBNull.Value) { oERequestVisit.note = (string)dataReader["note"]; }
                            if (dataReader["statusId"] != DBNull.Value) { oERequestVisit.statusId = (int)dataReader["statusId"]; }
                            if (dataReader["creationDate"] != DBNull.Value) { oERequestVisit.creationDate = (DateTime)dataReader["creationDate"]; }
                            if (dataReader["requestVisitDate"] != DBNull.Value) { oERequestVisit.requestVisitDate = (DateTime)dataReader["requestVisitDate"]; }
                            if (dataReader["SiteVistTypeId"] != DBNull.Value) { oERequestVisit.SiteVistTypeId = (int)dataReader["SiteVistTypeId"]; }
                            if (dataReader["StatusName"] != DBNull.Value) { oERequestVisit.StatusName = (string)dataReader["StatusName"]; }
                            if (dataReader["VistTypeName"] != DBNull.Value) { oERequestVisit.VistTypeName = (string)dataReader["VistTypeName"]; }


                            users.Add(oERequestVisit);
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

        public ERequestVisit getSingleRequestVisit(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            ERequestVisit oERequestVisit = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append("  Select * from RequestVisit R ");
                    sQuery.Append("  inner join ticketStatus TS on TS.ticketStatusId=R.statusId ");
                    sQuery.Append("  inner join SiteVistType SVT on SVT.SiteVistTypeId = R.SiteVistTypeId ");
                    sQuery.AppendFormat(" where R.requestVisitId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oERequestVisit = new ERequestVisit();

                            if (dataReader["requestVisitId"] != DBNull.Value) { oERequestVisit.requestVisitId = (int)dataReader["requestVisitId"]; }
                            if (dataReader["UserId"] != DBNull.Value) { oERequestVisit.UserId = (int)dataReader["UserId"]; }
                            if (dataReader["company"] != DBNull.Value) { oERequestVisit.company = (string)dataReader["company"]; }
                            if (dataReader["note"] != DBNull.Value) { oERequestVisit.note = (string)dataReader["note"]; }
                            if (dataReader["statusId"] != DBNull.Value) { oERequestVisit.statusId = (int)dataReader["statusId"]; }
                            if (dataReader["creationDate"] != DBNull.Value) { oERequestVisit.creationDate = (DateTime)dataReader["creationDate"]; }
                            if (dataReader["requestVisitDate"] != DBNull.Value) { oERequestVisit.requestVisitDate = (DateTime)dataReader["requestVisitDate"]; }
                            if (dataReader["SiteVistTypeId"] != DBNull.Value) { oERequestVisit.SiteVistTypeId = (int)dataReader["SiteVistTypeId"]; }
                            if (dataReader["StatusName"] != DBNull.Value) { oERequestVisit.StatusName = (string)dataReader["StatusName"]; }
                            if (dataReader["VistTypeName"] != DBNull.Value) { oERequestVisit.VistTypeName = (string)dataReader["VistTypeName"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oERequestVisit;
        }

        public async Task<ERequestVisit> addRequestVisit(ERequestVisit newRequestVisit)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.requestVisit.AddAsync(newRequestVisit);
                await context.SaveChangesAsync();
            }

            return newRequestVisit;
        }
        public async Task<ERequestVisit> updateRequestVisit(ERequestVisit RequestVisit)
        {

 
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.requestVisit.Attach(RequestVisit);

                context.Entry(RequestVisit).Property(x => x.company).IsModified = true;
                context.Entry(RequestVisit).Property(x => x.note).IsModified = true;
                context.Entry(RequestVisit).Property(x => x.statusId).IsModified = true;
                context.Entry(RequestVisit).Property(x => x.requestVisitDate).IsModified = true;
                context.Entry(RequestVisit).Property(x => x.SiteVistTypeId).IsModified = true;
              
                await context.SaveChangesAsync();
            }

            return RequestVisit;
        }
        public async Task<ERequestVisit> deleteRequestVisit(int Id)
        {
            ERequestVisit eRequestVisit = new ERequestVisit();
            eRequestVisit = getSingleRequestVisit(Id);
      
            if (eRequestVisit == null)
            {
                throw new DomainValidationFundException("Validation : The RequestVisit is not found, make sure you are deleting the correct RequestVisit");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.requestVisit.Remove(eRequestVisit);
                await context.SaveChangesAsync();

            }

            return eRequestVisit;
        }


        public async Task<ERequestVisit> removeRequestVisit(int id)
        {
            ERequestVisit eRequestVisit = new ERequestVisit();


            eRequestVisit = getSingleRequestVisit(id);
            eRequestVisit.endDate = DateTime.UtcNow;
           
            
            if (eRequestVisit == null)
            {
                throw new DomainValidationFundException("Validation : The RequestVisit is not found, make sure you are removing the correct RequestVisit");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.requestVisit.Attach(eRequestVisit);
                context.Entry(eRequestVisit).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return eRequestVisit;
        }

        public async Task<ERequestVisit> changeStatus(int requestVisitId, int statusId)
        {
            ERequestVisit eRequestVisit = new ERequestVisit();


            eRequestVisit = getSingleRequestVisit(requestVisitId);
            eRequestVisit.statusId = statusId;


            if (eRequestVisit == null)
            {
                throw new DomainValidationFundException("Validation : The RequestVisit is not found, make sure you are removing the correct RequestVisit");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.requestVisit.Attach(eRequestVisit);
                context.Entry(eRequestVisit).Property(x => x.statusId).IsModified = true;

                await context.SaveChangesAsync();
            }

            return eRequestVisit;
        }

    }
}

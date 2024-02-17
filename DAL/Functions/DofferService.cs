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
    public class DofferService
    {
        public List<EofferService> getAllofferService()
        {
            List<EofferService> users = new List<EofferService>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append("  Select * from offerService OS ");
                    sQuery.Append("  inner join serviceCategory SC on SC.serviceCategoryId=OS.serviceCategoryId ");
                    sQuery.Append("  where OS.EndDate is null order by OS.offerServiceId desc  ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EofferService oEofferService = new EofferService();
                            if (dataReader["offerServiceId"] != DBNull.Value) { oEofferService.offerServiceId = (int)dataReader["offerServiceId"]; }
                            if (dataReader["offerServiceName"] != DBNull.Value) { oEofferService.offerServiceName = (string)dataReader["offerServiceName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEofferService.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["offerServiceContent"] != DBNull.Value) { oEofferService.offerServiceContent = (string)dataReader["offerServiceContent"]; }
                             if (dataReader["userId"] != DBNull.Value) { oEofferService.userId = (int)dataReader["userId"]; }
                            if (dataReader["serviceCategoryId"] != DBNull.Value) { oEofferService.serviceCategoryId = (int)dataReader["serviceCategoryId"]; }
                            if (dataReader["serviceCategoryName"] != DBNull.Value) { oEofferService.serviceCategoryName = (string)dataReader["serviceCategoryName"]; }

                            users.Add(oEofferService);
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

        public List<EofferService> getofferServiceByCategory(int serviceCategoryId)
        {
            List<EofferService> users = new List<EofferService>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append("  Select * from offerService OS ");
                    sQuery.Append("  inner join serviceCategory SC on SC.serviceCategoryId=OS.serviceCategoryId ");
                    sQuery.AppendFormat("  where OS.serviceCategoryId={0} and OS.EndDate is null order by OS.offerServiceId   ", serviceCategoryId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EofferService oEofferService = new EofferService();
                            if (dataReader["offerServiceId"] != DBNull.Value) { oEofferService.offerServiceId = (int)dataReader["offerServiceId"]; }
                            if (dataReader["offerServiceName"] != DBNull.Value) { oEofferService.offerServiceName = (string)dataReader["offerServiceName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEofferService.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["offerServiceContent"] != DBNull.Value) { oEofferService.offerServiceContent = (string)dataReader["offerServiceContent"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEofferService.userId = (int)dataReader["userId"]; }
                            if (dataReader["serviceCategoryId"] != DBNull.Value) { oEofferService.serviceCategoryId = (int)dataReader["serviceCategoryId"]; }
                            if (dataReader["serviceCategoryName"] != DBNull.Value) { oEofferService.serviceCategoryName = (string)dataReader["serviceCategoryName"]; }
                            if (dataReader["headerFile"] != DBNull.Value) { oEofferService.headerFile = (string)dataReader["headerFile"]; }

                            users.Add(oEofferService);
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

       
        public EofferService getSingleofferService(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EofferService oEofferService = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from offerService OS ");
                    sQuery.Append(" inner join serviceCategory SC on SC.serviceCategoryId=OS.serviceCategoryId ");
                    sQuery.AppendFormat(" where OS.offerServiceId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEofferService = new EofferService();
                            if (dataReader["offerServiceId"] != DBNull.Value) { oEofferService.offerServiceId = (int)dataReader["offerServiceId"]; }
                            if (dataReader["offerServiceName"] != DBNull.Value) { oEofferService.offerServiceName = (string)dataReader["offerServiceName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEofferService.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["offerServiceContent"] != DBNull.Value) { oEofferService.offerServiceContent = (string)dataReader["offerServiceContent"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEofferService.userId = (int)dataReader["userId"]; }
                            if (dataReader["serviceCategoryId"] != DBNull.Value) { oEofferService.serviceCategoryId = (int)dataReader["serviceCategoryId"]; }
                            if (dataReader["serviceCategoryId"] != DBNull.Value) { oEofferService.serviceCategoryId = (int)dataReader["serviceCategoryId"]; }
                            if (dataReader["serviceCategoryName"] != DBNull.Value) { oEofferService.serviceCategoryName = (string)dataReader["serviceCategoryName"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEofferService;
        }

        public async Task<EofferService> addofferService(EofferService newofferService)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.offerService.AddAsync(newofferService);
                await context.SaveChangesAsync();
            }

            return newofferService;
        }
        public async Task<EofferService> updateofferService(EofferService offerService)
        {
           
            if (offerService == null)
            {
                throw new DomainValidationFundException("Validation : The offerService is not found, make sure you are updating the correct offerService");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.offerService.Attach(offerService);
                context.Entry(offerService).Property(x => x.offerServiceName).IsModified = true;
                 context.Entry(offerService).Property(x => x.offerServiceContent).IsModified = true;
                context.Entry(offerService).Property(x => x.fileName).IsModified = true;
                context.Entry(offerService).Property(x => x.serviceCategoryId).IsModified = true;
             
                await context.SaveChangesAsync();
            }

            return offerService;
        }
        public async Task<EofferService> deleteofferService(int Id)
        {
          
            EofferService eofferService = getSingleofferService(Id);
            if (eofferService == null)
            {
                throw new DomainValidationFundException("Validation : The offerService is not found, make sure you are deleting the correct offerService");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.offerService.Remove(eofferService);
                await context.SaveChangesAsync();

            }

            return eofferService;
        }


        public async Task<EofferService> removeofferService(int id)
        {
           

            EofferService eofferService = getSingleofferService(id);
            eofferService.endDate = DateTime.UtcNow;

            if (eofferService == null)
            {
                throw new DomainValidationFundException("Validation : The offerService is not found, make sure you are removing the correct offerService");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.offerService.Attach(eofferService);
                context.Entry(eofferService).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return eofferService;
        }


        public int gettotalofferServiceCount()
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
                    sQuery.AppendFormat(" select count(*)as offerServiceCount from offerService where EndDate is null ");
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

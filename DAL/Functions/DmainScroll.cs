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
    public class DmainScroll
    {
        public List<EmainScroll> getAllmainScroll()
        {
            List<EmainScroll> users = new List<EmainScroll>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from mainScroll C ");
                    sQuery.Append(" where C.EndDate is null order by C.mainScrollId ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EmainScroll oEmainScroll = new EmainScroll();
                            if (dataReader["mainScrollId"] != DBNull.Value) { oEmainScroll.mainScrollId = (int)dataReader["mainScrollId"]; }
                            if (dataReader["mainScrollImage"] != DBNull.Value) { oEmainScroll.mainScrollImage = (string)dataReader["mainScrollImage"]; }
                            if (dataReader["mainScrollContent"] != DBNull.Value) { oEmainScroll.mainScrollContent = (string)dataReader["mainScrollContent"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEmainScroll.userId = (int)dataReader["userId"]; }

                            users.Add(oEmainScroll);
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


        public List<EmainScroll> getAllCompanymainScroll(int companyid)
        {
            List<EmainScroll> users = new List<EmainScroll>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from mainScroll C ");
                    sQuery.AppendFormat(" where C.CompnayId={0} and C.EndDate is null order by C.mainScrollId", companyid);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EmainScroll oEmainScroll = new EmainScroll();
                            if (dataReader["mainScrollId"] != DBNull.Value) { oEmainScroll.mainScrollId = (int)dataReader["mainScrollId"]; }
                            if (dataReader["mainScrollImage"] != DBNull.Value) { oEmainScroll.mainScrollImage = (string)dataReader["mainScrollImage"]; }
                            if (dataReader["mainScrollContent"] != DBNull.Value) { oEmainScroll.mainScrollContent = (string)dataReader["mainScrollContent"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEmainScroll.userId = (int)dataReader["userId"]; }

                            users.Add(oEmainScroll);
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

        public EmainScroll getSinglemainScroll(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EmainScroll oEmainScroll = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from mainScroll C ");
                    sQuery.AppendFormat(" where C.mainScrollId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEmainScroll = new EmainScroll();
                            if (dataReader["mainScrollId"] != DBNull.Value) { oEmainScroll.mainScrollId = (int)dataReader["mainScrollId"]; }
                            if (dataReader["mainScrollImage"] != DBNull.Value) { oEmainScroll.mainScrollImage = (string)dataReader["mainScrollImage"]; }
                            if (dataReader["mainScrollContent"] != DBNull.Value) { oEmainScroll.mainScrollContent = (string)dataReader["mainScrollContent"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEmainScroll.userId = (int)dataReader["userId"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEmainScroll;
        }

        public async Task<EmainScroll> addmainScroll(EmainScroll newmainScroll)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.mainScroll.AddAsync(newmainScroll);
                await context.SaveChangesAsync();
            }

            return newmainScroll;
        }
        public async Task<EmainScroll> updatemainScroll(EmainScroll mainScroll)
        {
            EmainScroll emainScroll = new EmainScroll();
            emainScroll = getSinglemainScroll(mainScroll.mainScrollId);
            if (emainScroll == null)
            {
                throw new DomainValidationFundException("Validation : The mainScroll is not found, make sure you are updating the correct mainScroll");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.mainScroll.Attach(mainScroll);
                context.Entry(mainScroll).Property(x => x.mainScrollImage).IsModified = true;
                context.Entry(mainScroll).Property(x => x.mainScrollContent).IsModified = true;




                await context.SaveChangesAsync();
            }

            return mainScroll;
        }
        public async Task<EmainScroll> deletemainScroll(int Id)
        {
            EmainScroll emainScroll = new EmainScroll();
            emainScroll = getSinglemainScroll(Id);
            if (emainScroll == null)
            {
                throw new DomainValidationFundException("Validation : The mainScroll is not found, make sure you are deleting the correct mainScroll");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.mainScroll.Remove(emainScroll);
                await context.SaveChangesAsync();

            }

            return emainScroll;
        }


        public async Task<EmainScroll> removemainScroll(int id)
        {
            EmainScroll emainScroll = new EmainScroll();


            emainScroll = getSinglemainScroll(id);
            emainScroll.endDate = DateTime.UtcNow;

            if (emainScroll == null)
            {
                throw new DomainValidationFundException("Validation : The mainScroll is not found, make sure you are removing the correct mainScroll");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.mainScroll.Attach(emainScroll);
                context.Entry(emainScroll).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return emainScroll;
        }


        public int gettotalmainScrollCount()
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
                    sQuery.AppendFormat(" select count(*)as mainScrollCount from mainScroll where EndDate is null ");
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

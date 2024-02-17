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
    public class Dinventery
    {
        public List<Einventery> getAllinventery()
        {
            List<Einventery> users = new List<Einventery>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from inventery C ");
                    sQuery.Append(" where C.EndDate is null order by C.inventeryName ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            Einventery oEinventery = new Einventery();
                            if (dataReader["inventeryId"] != DBNull.Value) { oEinventery.inventeryId = (int)dataReader["inventeryId"]; }
                            if (dataReader["quantity"] != DBNull.Value) { oEinventery.quantity = (int)dataReader["quantity"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEinventery.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEinventery.userId = (int)dataReader["userId"]; }

                            users.Add(oEinventery);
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


        public List<Einventery> getAllCompanyinventery(int companyid)
        {
            List<Einventery> users = new List<Einventery>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from inventery C ");
                    sQuery.AppendFormat(" where C.CompnayId={0} and C.EndDate is null order by C.inventeryName", companyid);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            Einventery oEinventery = new Einventery();
                            if (dataReader["inventeryId"] != DBNull.Value) { oEinventery.inventeryId = (int)dataReader["inventeryId"]; }
                            if (dataReader["quantity"] != DBNull.Value) { oEinventery.quantity = (int)dataReader["quantity"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEinventery.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEinventery.userId = (int)dataReader["userId"]; }

                            users.Add(oEinventery);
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

        public Einventery getSingleinventery(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            Einventery oEinventery = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from inventery C ");
                    sQuery.AppendFormat(" where C.inventeryId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEinventery = new Einventery();
                            if (dataReader["inventeryId"] != DBNull.Value) { oEinventery.inventeryId = (int)dataReader["inventeryId"]; }
                            if (dataReader["quantity"] != DBNull.Value) { oEinventery.quantity = (int)dataReader["quantity"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEinventery.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEinventery.userId = (int)dataReader["userId"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEinventery;
        }

        public async Task<Einventery> addinventery(Einventery newinventery)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.inventery.AddAsync(newinventery);
                await context.SaveChangesAsync();
            }

            return newinventery;
        }
        public async Task<Einventery> updateinventery(Einventery inventery)
        {
            Einventery einventery = new Einventery();
           // einventery = getSingleinventery(inventery.inventeryId);
            if (einventery == null)
            {
                throw new DomainValidationFundException("Validation : The inventery is not found, make sure you are updating the correct inventery");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.inventery.Attach(inventery);
                 context.Entry(inventery).Property(x => x.quantity).IsModified = true;
               
                await context.SaveChangesAsync();
            }

            return inventery;
        }
        public async Task<Einventery> deleteinventery(int Id)
        {
            Einventery einventery = new Einventery();
            einventery = getSingleinventery(Id);
            if (einventery == null)
            {
                throw new DomainValidationFundException("Validation : The inventery is not found, make sure you are deleting the correct inventery");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.inventery.Remove(einventery);
                await context.SaveChangesAsync();

            }

            return einventery;
        }


        public async Task<Einventery> removeinventery(int id)
        {
            Einventery einventery = new Einventery();


            einventery = getSingleinventery(id);
            einventery.endDate = DateTime.UtcNow;

            if (einventery == null)
            {
                throw new DomainValidationFundException("Validation : The inventery is not found, make sure you are removing the correct inventery");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.inventery.Attach(einventery);
                context.Entry(einventery).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return einventery;
        }


        public int gettotalinventeryCount()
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
                    sQuery.AppendFormat(" select count(*)as inventeryCount from inventery where EndDate is null ");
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

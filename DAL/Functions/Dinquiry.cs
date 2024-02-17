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
using DAL.Functions;


namespace DAL.Functions
{
    public class Dinquiry
    {
        DProducts product = new DProducts();
        DSpareParts part = new DSpareParts();
        public List<Einquiry> getinquiry()
        {

           
            List<Einquiry> linquiry = new List<Einquiry>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from inquiry C ");
                    sQuery.Append(" where C.EndDate is null order by C.inquiryId desc");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            Einquiry oEinquiry = new Einquiry();
                            if (dataReader["inquiryId"] != DBNull.Value) { oEinquiry.inquiryId = (int)dataReader["inquiryId"]; }
                            if (dataReader["firstName"] != DBNull.Value) { oEinquiry.firstName = (string)dataReader["firstName"]; }
                            if (dataReader["email"] != DBNull.Value) { oEinquiry.email = (string)dataReader["email"]; }
                            if (dataReader["message"] != DBNull.Value) { oEinquiry.message = (string)dataReader["message"]; }
                            if (dataReader["mobile"] != DBNull.Value) { oEinquiry.mobile = (string)dataReader["mobile"]; }
                            if (dataReader["type"] != DBNull.Value) { oEinquiry.type = (int)dataReader["type"]; }
                            if (dataReader["company"] != DBNull.Value) { oEinquiry.company = (string)dataReader["company"]; }

                            if (dataReader["sparepartId"] != DBNull.Value) { oEinquiry.sparepartId = (int)dataReader["sparepartId"]; }
                            if (oEinquiry.type == 1)
                            {
                                    oEinquiry.product = product.getSingleProduct(oEinquiry.sparepartId);
                              }
                            else
                            {
                                oEinquiry.part = part.getSinglesparepart(oEinquiry.sparepartId);

                            }


                            linquiry.Add(oEinquiry);
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return linquiry;
        }


       

        public Einquiry getSingleinquiry(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            Einquiry oEinquiry = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from inquiry C ");
                    sQuery.AppendFormat(" where C.inquiryId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEinquiry = new Einquiry();

                            if (dataReader["inquiryId"] != DBNull.Value) { oEinquiry.inquiryId = (int)dataReader["inquiryId"]; }
                            if (dataReader["firstName"] != DBNull.Value) { oEinquiry.firstName = (string)dataReader["firstName"]; }
                            if (dataReader["email"] != DBNull.Value) { oEinquiry.email = (string)dataReader["email"]; }
                            if (dataReader["message"] != DBNull.Value) { oEinquiry.message = (string)dataReader["message"]; }
                            if (dataReader["mobile"] != DBNull.Value) { oEinquiry.mobile = (string)dataReader["mobile"]; }
                            if (dataReader["company"] != DBNull.Value) { oEinquiry.company = (string)dataReader["company"]; }
                            if (dataReader["type"] != DBNull.Value) { oEinquiry.type = (int)dataReader["type"]; }

                            if (dataReader["sparepartId"] != DBNull.Value) { oEinquiry.sparepartId = (int)dataReader["sparepartId"]; }
                            if (oEinquiry.type == 1)
                            {
                                oEinquiry.product = product.getSingleProduct(oEinquiry.sparepartId);
                            }
                            else
                            {
                                oEinquiry.part = part.getSinglesparepart(oEinquiry.sparepartId);

                            }
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEinquiry;
        }

        public async Task<Einquiry> addinquiry(Einquiry newinquiry)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.inquiry.AddAsync(newinquiry);
                await context.SaveChangesAsync();
            }

            return newinquiry;
        }
        public async Task<Einquiry> updateinquiry(Einquiry inquiry)
        {
            Einquiry einquiry = new Einquiry();
            
            if(inquiry.type == 1)
            {
                inquiry.sparepartId = 0;
            }
            else
            {
                inquiry.productId = 0;

            }

            if (einquiry == null)
            {
                throw new DomainValidationFundException("Validation : The inquiry is not found, make sure you are updating the correct inquiry");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.inquiry.Attach(inquiry);
                context.Entry(inquiry).Property(x => x.firstName).IsModified = true;
                context.Entry(inquiry).Property(x => x.email).IsModified = true;
                context.Entry(inquiry).Property(x => x.mobile).IsModified = true;
                context.Entry(inquiry).Property(x => x.message).IsModified = true;
                context.Entry(inquiry).Property(x => x.productId).IsModified = true;
                context.Entry(inquiry).Property(x => x.sparepartId).IsModified = true;

                await context.SaveChangesAsync();
            }

            return inquiry;
        }
        public async Task<Einquiry> deleteinquiry(int Id)
        {
            Einquiry einquiry = new Einquiry();
            einquiry = getSingleinquiry(Id);
            if (einquiry == null)
            {
                throw new DomainValidationFundException("Validation : The inquiry is not found, make sure you are deleting the correct inquiry");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.inquiry.Remove(einquiry);
                await context.SaveChangesAsync();

            }

            return einquiry;
        }


        public async Task<Einquiry> removeinquiry(int id)
        {
            Einquiry einquiry = new Einquiry();


            einquiry = getSingleinquiry(id);
 
            if (einquiry == null)
            {
                throw new DomainValidationFundException("Validation : The inquiry is not found, make sure you are removing the correct inquiry");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.inquiry.Attach(einquiry);
                context.Entry(einquiry).Property(x => x.Enddate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return einquiry;
        }

    }
}

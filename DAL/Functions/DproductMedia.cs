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
    public class DproductMedia
    {
        public List<EproductMedia> getAllproductMedia()
        {
            List<EproductMedia> users = new List<EproductMedia>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from productMedia C ");
                    sQuery.Append(" where C.EndDate is null order by C.productId desc");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EproductMedia oEproductMedia = new EproductMedia();
                            if (dataReader["productMediaId"] != DBNull.Value) { oEproductMedia.productMediaId = (int)dataReader["productMediaId"]; }
                            if (dataReader["productId"] != DBNull.Value) { oEproductMedia.productId = (int)dataReader["productId"]; }
                            if (dataReader["thumbFileName"] != DBNull.Value) { oEproductMedia.thumbFileName = (string)dataReader["thumbFileName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEproductMedia.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["mediaTypeId"] != DBNull.Value) { oEproductMedia.mediaTypeId = (int)dataReader["mediaTypeId"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEproductMedia.userId = (int)dataReader["userId"]; }

                            users.Add(oEproductMedia);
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



        public List<EproductMedia> getProductMedia(int Id)
        {
            List<EproductMedia> users = new List<EproductMedia>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from productMedia C ");
                    sQuery.AppendFormat(" where C.productId={0} and C.EndDate is null order by C.productId desc", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EproductMedia oEproductMedia = new EproductMedia();
                            if (dataReader["productMediaId"] != DBNull.Value) { oEproductMedia.productMediaId = (int)dataReader["productMediaId"]; }
                            if (dataReader["productId"] != DBNull.Value) { oEproductMedia.productId = (int)dataReader["productId"]; }
                            if (dataReader["thumbFileName"] != DBNull.Value) { oEproductMedia.thumbFileName = (string)dataReader["thumbFileName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEproductMedia.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["mediaTypeId"] != DBNull.Value) { oEproductMedia.mediaTypeId = (int)dataReader["mediaTypeId"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEproductMedia.userId = (int)dataReader["userId"]; }

                            users.Add(oEproductMedia);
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
        public List<EproductMedia> getAllProductProductMedia(int productId)
        {
            List<EproductMedia> users = new List<EproductMedia>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from productMedia PM ");
                    sQuery.AppendFormat(" where PM.productId={0} and PM.EndDate is null order by PM.productId", productId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EproductMedia oEproductMedia = new EproductMedia();
                            if (dataReader["productMediaId"] != DBNull.Value) { oEproductMedia.productMediaId = (int)dataReader["productMediaId"]; }
                            if (dataReader["productId"] != DBNull.Value) { oEproductMedia.productId = (int)dataReader["productId"]; }
                            if (dataReader["thumbFileName"] != DBNull.Value) { oEproductMedia.thumbFileName = (string)dataReader["thumbFileName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEproductMedia.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["mediaTypeId"] != DBNull.Value) { oEproductMedia.mediaTypeId = (int)dataReader["mediaTypeId"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEproductMedia.userId = (int)dataReader["userId"]; }

                            users.Add(oEproductMedia);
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



        public EproductMedia getSingleproductMedia(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EproductMedia oEproductMedia = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from productMedia C ");
                    sQuery.AppendFormat(" where C.productMediaId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEproductMedia = new EproductMedia();
                            if (dataReader["productMediaId"] != DBNull.Value) { oEproductMedia.productMediaId = (int)dataReader["productMediaId"]; }
                            if (dataReader["productId"] != DBNull.Value) { oEproductMedia.productId = (int)dataReader["productId"]; }
                            if (dataReader["thumbFileName"] != DBNull.Value) { oEproductMedia.thumbFileName = (string)dataReader["thumbFileName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEproductMedia.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["mediaTypeId"] != DBNull.Value) { oEproductMedia.mediaTypeId = (int)dataReader["mediaTypeId"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEproductMedia.userId = (int)dataReader["userId"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEproductMedia;
        }

        public async Task<EproductMedia> addproductMedia(EproductMedia newproductMedia)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.productMedia.AddAsync(newproductMedia);
                await context.SaveChangesAsync();
            }

            return newproductMedia;
        }
        public async Task<EproductMedia> updateproductMedia(EproductMedia productMedia)
        {
            EproductMedia EproductMedia = new EproductMedia();
            EproductMedia = getSingleproductMedia(productMedia.productMediaId);
            if (EproductMedia == null)
            {
                throw new DomainValidationFundException("Validation : The productMedia is not found, make sure you are updating the correct productMedia");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.productMedia.Attach(productMedia);
                context.Entry(productMedia).Property(x => x.productId).IsModified = true;
                context.Entry(productMedia).Property(x => x.thumbFileName).IsModified = true;
                context.Entry(productMedia).Property(x => x.fileName).IsModified = true;
                context.Entry(productMedia).Property(x => x.mediaTypeId).IsModified = true;
                context.Entry(productMedia).Property(x => x.userId).IsModified = true;
  



                await context.SaveChangesAsync();
            }

            return productMedia;
        }
        public async Task<EproductMedia> deleteproductMedia(int Id)
        {
            EproductMedia EproductMedia = new EproductMedia();
            EproductMedia = getSingleproductMedia(Id);
            if (EproductMedia == null)
            {
                throw new DomainValidationFundException("Validation : The productMedia is not found, make sure you are deleting the correct productMedia");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.productMedia.Remove(EproductMedia);
                await context.SaveChangesAsync();

            }

            return EproductMedia;
        }


        public async Task<EproductMedia> removeproductMedia(int id)
        {
            EproductMedia EproductMedia = new EproductMedia();


            EproductMedia = getSingleproductMedia(id);
            EproductMedia.endDate = DateTime.UtcNow;

            if (EproductMedia == null)
            {
                throw new DomainValidationFundException("Validation : The productMedia is not found, make sure you are removing the correct productMedia");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.productMedia.Attach(EproductMedia);
                context.Entry(EproductMedia).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return EproductMedia;
        }


        public int gettotalproductMediaCount()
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
                    sQuery.AppendFormat(" select count(*)as productMediaCount from productMedia where EndDate is null ");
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
        public async Task<EproductMedia> UploadProductImages(string file, string thumbFile,int productId,int userId)
        {


            EproductMedia eproductMedia = new EproductMedia();

            eproductMedia.fileName = file;
            eproductMedia.thumbFileName = thumbFile;
            eproductMedia.productId = productId;
            eproductMedia.userId = userId;
            eproductMedia.mediaTypeId = 1;


            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.productMedia.AddAsync(eproductMedia);
                await context.SaveChangesAsync();
            }

            return eproductMedia;
        }

    }
}

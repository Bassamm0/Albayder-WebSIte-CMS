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
    public class DsparepartMedia
    {
        public List<EsparepartMedia> getAllsparepartMedia()
        {
            List<EsparepartMedia> users = new List<EsparepartMedia>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from sparepartMedia C ");
                    sQuery.Append(" where C.EndDate is null order by C.sparepartId ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EsparepartMedia oEsparepartMedia = new EsparepartMedia();
                            if (dataReader["sparepartMediaId"] != DBNull.Value) { oEsparepartMedia.sparepartMediaId = (int)dataReader["sparepartMediaId"]; }
                            if (dataReader["sparepartId"] != DBNull.Value) { oEsparepartMedia.sparepartId = (int)dataReader["sparepartId"]; }
                            if (dataReader["thumbFileName"] != DBNull.Value) { oEsparepartMedia.thumbFileName = (string)dataReader["thumbFileName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEsparepartMedia.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["mediaTypeId"] != DBNull.Value) { oEsparepartMedia.mediaTypeId = (int)dataReader["mediaTypeId"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEsparepartMedia.userId = (int)dataReader["userId"]; }

                            users.Add(oEsparepartMedia);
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

      

        public List<EsparepartMedia> getSparePartMedia(int sparepartId)
        {
            List<EsparepartMedia> users = new List<EsparepartMedia>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from sparepartMedia SPM ");
                    sQuery.AppendFormat(" where SPM.sparepartId={0} and SPM.EndDate is null order by SPM.sparepartId", sparepartId);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EsparepartMedia oEsparepartMedia = new EsparepartMedia();
                            if (dataReader["sparepartMediaId"] != DBNull.Value) { oEsparepartMedia.sparepartMediaId = (int)dataReader["sparepartMediaId"]; }
                            if (dataReader["sparepartId"] != DBNull.Value) { oEsparepartMedia.sparepartId = (int)dataReader["sparepartId"]; }
                            if (dataReader["thumbFileName"] != DBNull.Value) { oEsparepartMedia.thumbFileName = (string)dataReader["thumbFileName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEsparepartMedia.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["mediaTypeId"] != DBNull.Value) { oEsparepartMedia.mediaTypeId = (int)dataReader["mediaTypeId"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEsparepartMedia.userId = (int)dataReader["userId"]; }

                            users.Add(oEsparepartMedia);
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

        public EsparepartMedia getSinglesparepartMedia(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EsparepartMedia oEsparepartMedia = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from sparepartMedia C ");
                    sQuery.AppendFormat(" where C.sparepartMediaId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEsparepartMedia = new EsparepartMedia();
                            if (dataReader["sparepartMediaId"] != DBNull.Value) { oEsparepartMedia.sparepartMediaId = (int)dataReader["sparepartMediaId"]; }
                            if (dataReader["sparepartId"] != DBNull.Value) { oEsparepartMedia.sparepartId = (int)dataReader["sparepartId"]; }
                            if (dataReader["thumbFileName"] != DBNull.Value) { oEsparepartMedia.thumbFileName = (string)dataReader["thumbFileName"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEsparepartMedia.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["mediaTypeId"] != DBNull.Value) { oEsparepartMedia.mediaTypeId = (int)dataReader["mediaTypeId"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEsparepartMedia.userId = (int)dataReader["userId"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEsparepartMedia;
        }

        public async Task<EsparepartMedia> addsparepartMedia(EsparepartMedia newsparepartMedia)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.sparepartMedia.AddAsync(newsparepartMedia);
                await context.SaveChangesAsync();
            }

            return newsparepartMedia;
        }
        public async Task<EsparepartMedia> updatesparepartMedia(EsparepartMedia sparepartMedia)
        {
            EsparepartMedia EsparepartMedia = new EsparepartMedia();
            EsparepartMedia = getSinglesparepartMedia(sparepartMedia.sparepartMediaId);
            if (EsparepartMedia == null)
            {
                throw new DomainValidationFundException("Validation : The sparepartMedia is not found, make sure you are updating the correct sparepartMedia");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.sparepartMedia.Attach(sparepartMedia);
                context.Entry(sparepartMedia).Property(x => x.sparepartId).IsModified = true;
                context.Entry(sparepartMedia).Property(x => x.thumbFileName).IsModified = true;
                context.Entry(sparepartMedia).Property(x => x.fileName).IsModified = true;
                context.Entry(sparepartMedia).Property(x => x.mediaTypeId).IsModified = true;
                context.Entry(sparepartMedia).Property(x => x.userId).IsModified = true;




                await context.SaveChangesAsync();
            }

            return sparepartMedia;
        }
        public async Task<EsparepartMedia> deletesparepartMedia(int Id)
        {
            EsparepartMedia EsparepartMedia = new EsparepartMedia();
            EsparepartMedia = getSinglesparepartMedia(Id);
            if (EsparepartMedia == null)
            {
                throw new DomainValidationFundException("Validation : The sparepartMedia is not found, make sure you are deleting the correct sparepartMedia");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.sparepartMedia.Remove(EsparepartMedia);
                await context.SaveChangesAsync();

            }

            return EsparepartMedia;
        }


        public async Task<EsparepartMedia> removesparepartMedia(int id)
        {
            EsparepartMedia EsparepartMedia = new EsparepartMedia();


            EsparepartMedia = getSinglesparepartMedia(id);
            EsparepartMedia.endDate = DateTime.UtcNow;

            if (EsparepartMedia == null)
            {
                throw new DomainValidationFundException("Validation : The sparepartMedia is not found, make sure you are removing the correct sparepartMedia");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.sparepartMedia.Attach(EsparepartMedia);
                context.Entry(EsparepartMedia).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return EsparepartMedia;
        }


        public int gettotalsparepartMediaCount()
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
                    sQuery.AppendFormat(" select count(*)as sparepartMediaCount from sparepartMedia where EndDate is null ");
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


        public async Task<EsparepartMedia> UploadSparepartImages(string file, string thumbFile, int sparePartId, int userId)
        {


            EsparepartMedia esparePartMedia = new EsparepartMedia();

            esparePartMedia.fileName = file;
            esparePartMedia.thumbFileName = thumbFile;
            esparePartMedia.sparepartId = sparePartId;
            esparePartMedia.userId = userId;
            esparePartMedia.mediaTypeId = 1;


            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.sparepartMedia.AddAsync(esparePartMedia);
                await context.SaveChangesAsync();
            }

            return esparePartMedia;
        }

    }
}

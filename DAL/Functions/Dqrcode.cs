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
    public class Dqrcode
    {   
        public List<EEquipmentqrcode> getAllEquipmentqrcode()
        {
            List<EEquipmentqrcode> users = new List<EEquipmentqrcode>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from Equipmentqrcode EQ ");
                    sQuery.Append(" inner join Equipments E on E.EquipmentId= EQ.EquipmentId ");
                    sQuery.Append(" where EQ.EndDate is null order by EQ.EquipmentqrcodeId desc ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EEquipmentqrcode oEEquipmentqrcode = new EEquipmentqrcode();
                            if (dataReader["EquipmentqrcodeId"] != DBNull.Value) { oEEquipmentqrcode.EquipmentqrcodeId = (int)dataReader["EquipmentqrcodeId"]; }
                            if (dataReader["EquipmentId"] != DBNull.Value) { oEEquipmentqrcode.EquipmentId = (int)dataReader["EquipmentId"]; }
                            if (dataReader["SerialNo"] != DBNull.Value) { oEEquipmentqrcode.SerialNo = (string)dataReader["SerialNo"]; }
                            if (dataReader["Model"] != DBNull.Value) { oEEquipmentqrcode.Model = (string)dataReader["Model"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEEquipmentqrcode.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["name"] != DBNull.Value) { oEEquipmentqrcode.Equipmentname = (string)dataReader["name"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEEquipmentqrcode.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["endDate"] != DBNull.Value) { oEEquipmentqrcode.endDate = (DateTime)dataReader["endDate"]; }
                            if (dataReader["createdBy"] != DBNull.Value) { oEEquipmentqrcode.createdBy = (int)dataReader["createdBy"]; }
                            if (dataReader["EquipmentPicture"] != DBNull.Value) { oEEquipmentqrcode.EquipmentPicture = (string)dataReader["EquipmentPicture"]; }

                            users.Add(oEEquipmentqrcode);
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


        public List<EEquipmentqrcode> getAllCompanyqrcode(int companyid)
        {
            List<EEquipmentqrcode> users = new List<EEquipmentqrcode>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from Equipmentqrcode C ");
                    sQuery.AppendFormat(" where C.CompnayId={0} and C.EndDate is null order by C.qrcodeName", companyid);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EEquipmentqrcode oEEquipmentqrcode = new EEquipmentqrcode();
                            if (dataReader["EquipmentqrcodeId"] != DBNull.Value) { oEEquipmentqrcode.EquipmentqrcodeId = (int)dataReader["EquipmentqrcodeId"]; }
                            if (dataReader["EquipmentId"] != DBNull.Value) { oEEquipmentqrcode.EquipmentId = (int)dataReader["EquipmentId"]; }
                            if (dataReader["SerialNo"] != DBNull.Value) { oEEquipmentqrcode.SerialNo = (string)dataReader["SerialNo"]; }
                            if (dataReader["Model"] != DBNull.Value) { oEEquipmentqrcode.Model = (string)dataReader["Model"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEEquipmentqrcode.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["name"] != DBNull.Value) { oEEquipmentqrcode.Equipmentname = (string)dataReader["name"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEEquipmentqrcode.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["endDate"] != DBNull.Value) { oEEquipmentqrcode.endDate = (DateTime)dataReader["endDate"]; }
                            if (dataReader["createdBy"] != DBNull.Value) { oEEquipmentqrcode.createdBy = (int)dataReader["createdBy"]; }
                            if (dataReader["EquipmentPicture"] != DBNull.Value) { oEEquipmentqrcode.EquipmentPicture = (string)dataReader["EquipmentPicture"]; }


                            users.Add(oEEquipmentqrcode);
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

        public EEquipmentqrcode getSingleEquipmentqrcode(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EEquipmentqrcode oEEquipmentqrcode = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from Equipmentqrcode EQ ");
                    sQuery.Append(" inner join Equipments E on E.EquipmentId= EQ.EquipmentId ");
                    sQuery.AppendFormat(" where EQ.EquipmentqrcodeId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEEquipmentqrcode = new EEquipmentqrcode();
                            if (dataReader["EquipmentqrcodeId"] != DBNull.Value) { oEEquipmentqrcode.EquipmentqrcodeId = (int)dataReader["EquipmentqrcodeId"]; }
                            if (dataReader["EquipmentId"] != DBNull.Value) { oEEquipmentqrcode.EquipmentId = (int)dataReader["EquipmentId"]; }
                            if (dataReader["SerialNo"] != DBNull.Value) { oEEquipmentqrcode.SerialNo = (string)dataReader["SerialNo"]; }
                            if (dataReader["Model"] != DBNull.Value) { oEEquipmentqrcode.Model = (string)dataReader["Model"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEEquipmentqrcode.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["name"] != DBNull.Value) { oEEquipmentqrcode.Equipmentname = (string)dataReader["name"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEEquipmentqrcode.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["endDate"] != DBNull.Value) { oEEquipmentqrcode.endDate = (DateTime)dataReader["endDate"]; }
                            if (dataReader["createdBy"] != DBNull.Value) { oEEquipmentqrcode.createdBy = (int)dataReader["createdBy"]; }
                            if (dataReader["EquipmentPicture"] != DBNull.Value) { oEEquipmentqrcode.EquipmentPicture = (string)dataReader["EquipmentPicture"]; }


                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEEquipmentqrcode;
        }

        public EEquipmentqrcode getEquipmentqrcodeBysr(int EquipmentId, string SerialNo)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EEquipmentqrcode oEEquipmentqrcode = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from Equipmentqrcode EQ ");
                    sQuery.Append(" inner join Equipments E on E.EquipmentId= EQ.EquipmentId ");
                    sQuery.AppendFormat(" where EQ.EquipmentId ={0} and EQ.SerialNo={1} ", EquipmentId,SerialNo);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEEquipmentqrcode = new EEquipmentqrcode();
                            if (dataReader["EquipmentqrcodeId"] != DBNull.Value) { oEEquipmentqrcode.EquipmentqrcodeId = (int)dataReader["EquipmentqrcodeId"]; }
                            if (dataReader["EquipmentId"] != DBNull.Value) { oEEquipmentqrcode.EquipmentId = (int)dataReader["EquipmentId"]; }
                            if (dataReader["SerialNo"] != DBNull.Value) { oEEquipmentqrcode.SerialNo = (string)dataReader["SerialNo"]; }
                            if (dataReader["Model"] != DBNull.Value) { oEEquipmentqrcode.Model = (string)dataReader["Model"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oEEquipmentqrcode.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["name"] != DBNull.Value) { oEEquipmentqrcode.Equipmentname = (string)dataReader["name"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oEEquipmentqrcode.createdDate = (DateTime)dataReader["createdDate"]; }
                            if (dataReader["endDate"] != DBNull.Value) { oEEquipmentqrcode.endDate = (DateTime)dataReader["endDate"]; }
                            if (dataReader["createdBy"] != DBNull.Value) { oEEquipmentqrcode.createdBy = (int)dataReader["createdBy"]; }
                            if (dataReader["EquipmentPicture"] != DBNull.Value) { oEEquipmentqrcode.EquipmentPicture = (string)dataReader["EquipmentPicture"]; }


                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEEquipmentqrcode;
        }

        public async Task<EEquipmentqrcode> addEquipmentqrcode(EEquipmentqrcode newqrcode)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.Equipmentqrcode.AddAsync(newqrcode);
                await context.SaveChangesAsync();
            }

            return newqrcode;
        }
        public async Task<EEquipmentqrcode> updateEquipmentqrcode(EEquipmentqrcode qrcode)
        {
            EEquipmentqrcode EEquipmentqrcode = new EEquipmentqrcode();
            if (EEquipmentqrcode == null)
            {
                throw new DomainValidationFundException("Validation : The qrcode is not found, make sure you are updating the correct qrcode");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Equipmentqrcode.Attach(qrcode);
                context.Entry(qrcode).Property(x => x.EquipmentId).IsModified = true;
                context.Entry(qrcode).Property(x => x.SerialNo).IsModified = true;
                context.Entry(qrcode).Property(x => x.fileName).IsModified = true;
                context.Entry(qrcode).Property(x => x.Model).IsModified = true;
                context.Entry(qrcode).Property(x => x.EquipmentPicture).IsModified = true;

                await context.SaveChangesAsync();
            }

            return qrcode;
        }
        public async Task<EEquipmentqrcode> updateFileEquipmentqrcode(EEquipmentqrcode qrcode)
        {
            EEquipmentqrcode EEquipmentqrcode = new EEquipmentqrcode();
            if (EEquipmentqrcode == null)
            {
                throw new DomainValidationFundException("Validation : The qrcode is not found, make sure you are updating the correct qrcode");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Equipmentqrcode.Attach(qrcode);
                  context.Entry(qrcode).Property(x => x.fileName).IsModified = true;
 
                await context.SaveChangesAsync();
            }

            return qrcode;
        }
        public async Task<EEquipmentqrcode> deletEEquipmentqrcode(int Id)
        {
            EEquipmentqrcode EEquipmentqrcode = new EEquipmentqrcode();
            EEquipmentqrcode = getSingleEquipmentqrcode(Id);
            if (EEquipmentqrcode == null)
            {
                throw new DomainValidationFundException("Validation : The qrcode is not found, make sure you are deleting the correct qrcode");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Equipmentqrcode.Remove(EEquipmentqrcode);
                await context.SaveChangesAsync();

            }

            return EEquipmentqrcode;
        }


        public async Task<EEquipmentqrcode> removeEquipmentqrcode(int id)
        {
            EEquipmentqrcode EEquipmentqrcode = new EEquipmentqrcode();


            EEquipmentqrcode = getSingleEquipmentqrcode(id);
            EEquipmentqrcode.endDate = DateTime.UtcNow;

            if (EEquipmentqrcode == null)
            {
                throw new DomainValidationFundException("Validation : The qrcode is not found, make sure you are removing the correct qrcode");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Equipmentqrcode.Attach(EEquipmentqrcode);
                context.Entry(EEquipmentqrcode).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return EEquipmentqrcode;
        }


       

    }
}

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
    public class DNotificationService
    {
        public List<ENotifications> getAllNotifications()
        {
            List<ENotifications> users = new List<ENotifications>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from Notifications C ");
                    sQuery.Append(" where C.EndDate is null order by C.NotificationName ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            ENotifications oENotifications = new ENotifications();
                            if (dataReader["NotificationID"] != DBNull.Value) { oENotifications.NotificationId = (int)dataReader["NotificationID"]; }
                            if (dataReader["Title"] != DBNull.Value) { oENotifications.Title = (string)dataReader["Title"]; }
                            if (dataReader["Body"] != DBNull.Value) { oENotifications.Body = (string)dataReader["Body"]; }
                            if (dataReader["Data"] != DBNull.Value) { oENotifications.Data = (string)dataReader["Data"]; }
                             if (dataReader["SentTime"] != DBNull.Value) { oENotifications.SentTime = (DateTime)dataReader["SentTime"]; }
                            if (dataReader["ReceivedTime"] != DBNull.Value) { oENotifications.ReceivedTime = (DateTime)dataReader["ReceivedTime"]; }
                            if (dataReader["Status"] != DBNull.Value) { oENotifications.Status = (string)dataReader["Status"]; }
                            if (dataReader["FCMToken"] != DBNull.Value) { oENotifications.FCMToken = (string)dataReader["FCMToken"]; }
                            if (dataReader["DeviceId"] != DBNull.Value) { oENotifications.DeviceId = (int)dataReader["DeviceId"]; }

                            users.Add(oENotifications);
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


        public List<ENotifications> getAllCompanyNotifications(int companyid)
        {
            List<ENotifications> users = new List<ENotifications>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from Notifications C ");
                    sQuery.AppendFormat(" where C.CompnayId={0} and C.EndDate is null order by C.NotificationName", companyid);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            ENotifications oENotifications = new ENotifications();
                            if (dataReader["NotificationID"] != DBNull.Value) { oENotifications.NotificationId = (int)dataReader["NotificationID"]; }
                            if (dataReader["Title"] != DBNull.Value) { oENotifications.Title = (string)dataReader["Title"]; }
                            if (dataReader["Body"] != DBNull.Value) { oENotifications.Body = (string)dataReader["Body"]; }
                            if (dataReader["Data"] != DBNull.Value) { oENotifications.Data = (string)dataReader["Data"]; }
                            if (dataReader["SentTime"] != DBNull.Value) { oENotifications.SentTime = (DateTime)dataReader["SentTime"]; }
                            if (dataReader["ReceivedTime"] != DBNull.Value) { oENotifications.ReceivedTime = (DateTime)dataReader["ReceivedTime"]; }
                            if (dataReader["Status"] != DBNull.Value) { oENotifications.Status = (string)dataReader["Status"]; }
                            if (dataReader["FCMToken"] != DBNull.Value) { oENotifications.FCMToken = (string)dataReader["FCMToken"]; }
                            if (dataReader["DeviceId"] != DBNull.Value) { oENotifications.DeviceId = (int)dataReader["DeviceId"]; }


                            users.Add(oENotifications);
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

        public ENotifications getSingleNotification(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            ENotifications oENotifications = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from Notifications C ");
                    sQuery.AppendFormat(" where C.NotificationId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oENotifications = new ENotifications();

                            if (dataReader["NotificationID"] != DBNull.Value) { oENotifications.NotificationId = (int)dataReader["NotificationID"]; }
                            if (dataReader["Title"] != DBNull.Value) { oENotifications.Title = (string)dataReader["Title"]; }
                            if (dataReader["Body"] != DBNull.Value) { oENotifications.Body = (string)dataReader["Body"]; }
                            if (dataReader["Data"] != DBNull.Value) { oENotifications.Data = (string)dataReader["Data"]; }
                            if (dataReader["SentTime"] != DBNull.Value) { oENotifications.SentTime = (DateTime)dataReader["SentTime"]; }
                            if (dataReader["ReceivedTime"] != DBNull.Value) { oENotifications.ReceivedTime = (DateTime)dataReader["ReceivedTime"]; }
                            if (dataReader["Status"] != DBNull.Value) { oENotifications.Status = (string)dataReader["Status"]; }
                            if (dataReader["FCMToken"] != DBNull.Value) { oENotifications.FCMToken = (string)dataReader["FCMToken"]; }
                            if (dataReader["DeviceId"] != DBNull.Value) { oENotifications.DeviceId = (int)dataReader["DeviceId"]; }
 
                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oENotifications;
        }

        public async Task<ENotifications> addNotification(ENotifications newNotification)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.Notifications.AddAsync(newNotification);
                await context.SaveChangesAsync();
            }

            return newNotification;
        }
        public async Task<ENotifications> updateNotification(ENotifications Notification)
        {
            ENotifications eNotification = new ENotifications();
            eNotification = getSingleNotification(Notification.NotificationId);
            if (eNotification == null)
            {
                throw new DomainValidationFundException("Validation : The Notification is not found, make sure you are updating the correct Notification");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Notifications.Attach(Notification);
                context.Entry(Notification).Property(x => x.UserID).IsModified = true;
                context.Entry(Notification).Property(x => x.Title).IsModified = true;
                context.Entry(Notification).Property(x => x.Body).IsModified = true;
                context.Entry(Notification).Property(x => x.Data).IsModified = true;
                context.Entry(Notification).Property(x => x.SentTime).IsModified = true;
                context.Entry(Notification).Property(x => x.ReceivedTime).IsModified = true;
                context.Entry(Notification).Property(x => x.Status).IsModified = true;
                context.Entry(Notification).Property(x => x.DeviceId).IsModified = true;
                context.Entry(Notification).Property(x => x.FCMToken).IsModified = true;

                await context.SaveChangesAsync();
            }

            return Notification;
        }
        public async Task<ENotifications> deleteNotification(int Id)
        {
            ENotifications eNotification = new ENotifications();
            eNotification = getSingleNotification(Id);
            if (eNotification == null)
            {
                throw new DomainValidationFundException("Validation : The Notification is not found, make sure you are deleting the correct Notification");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Notifications.Remove(eNotification);
                await context.SaveChangesAsync();

            }

            return eNotification;
        }


        public async Task<ENotifications> removeNotification(int id)
        {
            ENotifications eNotification = new ENotifications();


            eNotification = getSingleNotification(id);
            eNotification.endDate = DateTime.UtcNow;

            if (eNotification == null)
            {
                throw new DomainValidationFundException("Validation : The Notification is not found, make sure you are removing the correct Notification");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Notifications.Attach(eNotification);
                context.Entry(eNotification).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return eNotification;
        }


        public int gettotalNotificationCount()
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
                    sQuery.AppendFormat(" select count(*)as NotificationCount from Notifications where EndDate is null ");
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

        public int getCompanytotalNotificationCount(int companyId)
        {
            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            int result;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" select count(*)as NotificationCount from Notifications br ");
                    sQuery.Append(" inner join Companies C on C.CompanyID=BR.compnayId ");
                    sQuery.AppendFormat(" where BR.EndDate is null and C.CompanyID={0} ", companyId);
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


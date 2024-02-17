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
    public class DPages
    {
        public List<EPages> getAllPages()
        {
            List<EPages> users = new List<EPages>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from Pages C ");
                    sQuery.Append(" where C.EndDate is null order by C.pageName ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EPages oEPages = new EPages();
                            if (dataReader["pageId"] != DBNull.Value) { oEPages.pageId = (int)dataReader["pageId"]; }
                            if (dataReader["pageTitle"] != DBNull.Value) { oEPages.pageTitle = (string)dataReader["pageTitle"]; }
                            if (dataReader["pageName"] != DBNull.Value) { oEPages.pageName = (string)dataReader["pageName"]; }
                            if (dataReader["pageContent"] != DBNull.Value) { oEPages.pageContent = (string)dataReader["pageContent"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEPages.userId = (int)dataReader["userId"]; }

                            users.Add(oEPages);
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


        public List<EPages> getAllCompanyPages(int companyid)
        {
            List<EPages> users = new List<EPages>();

            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {

                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from Pages C ");
                    sQuery.AppendFormat(" where C.CompnayId={0} and C.EndDate is null order by C.pageName", companyid);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            EPages oEPages = new EPages();
                            if (dataReader["pageId"] != DBNull.Value) { oEPages.pageId = (int)dataReader["pageId"]; }
                            if (dataReader["pageTitle"] != DBNull.Value) { oEPages.pageTitle = (string)dataReader["pageTitle"]; }
                            if (dataReader["pageName"] != DBNull.Value) { oEPages.pageName = (string)dataReader["pageName"]; }
                            if (dataReader["pageContent"] != DBNull.Value) { oEPages.pageContent = (string)dataReader["pageContent"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEPages.userId = (int)dataReader["userId"]; }

                            users.Add(oEPages);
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

        public EPages getSinglePages(int Id)
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            EPages oEPages = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select * from Pages C ");
                    sQuery.AppendFormat(" where C.pageId ={0} ", Id);

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oEPages = new EPages();
                            if (dataReader["pageId"] != DBNull.Value) { oEPages.pageId = (int)dataReader["pageId"]; }
                            if (dataReader["pageTitle"] != DBNull.Value) { oEPages.pageTitle = (string)dataReader["pageTitle"]; }
                            if (dataReader["pageName"] != DBNull.Value) { oEPages.pageName = (string)dataReader["pageName"]; }
                            if (dataReader["pageContent"] != DBNull.Value) { oEPages.pageContent = (string)dataReader["pageContent"]; }
                            if (dataReader["userId"] != DBNull.Value) { oEPages.userId = (int)dataReader["userId"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oEPages;
        }

        public async Task<EPages> addPages(EPages newPages)
        {
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                await context.Pages.AddAsync(newPages);
                await context.SaveChangesAsync();
            }

            return newPages;
        }
        public async Task<EPages> updatePages(EPages Pages)
        {
            EPages ePages = new EPages();
            ePages = getSinglePages(Pages.pageId);
            if (ePages == null)
            {
                throw new DomainValidationFundException("Validation : The Pages is not found, make sure you are updating the correct Pages");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Pages.Attach(Pages);
                context.Entry(Pages).Property(x => x.pageName).IsModified = true;
                context.Entry(Pages).Property(x => x.pageTitle).IsModified = true;
                context.Entry(Pages).Property(x => x.pageContent).IsModified = true;




                await context.SaveChangesAsync();
            }

            return Pages;
        }
        public async Task<EPages> deletePages(int Id)
        {
            EPages ePages = new EPages();
            ePages = getSinglePages(Id);
            if (ePages == null)
            {
                throw new DomainValidationFundException("Validation : The Pages is not found, make sure you are deleting the correct Pages");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Pages.Remove(ePages);
                await context.SaveChangesAsync();

            }

            return ePages;
        }


        public async Task<EPages> removePages(int id)
        {
            EPages ePages = new EPages();


            ePages = getSinglePages(id);
            ePages.endDate = DateTime.UtcNow;

            if (ePages == null)
            {
                throw new DomainValidationFundException("Validation : The Pages is not found, make sure you are removing the correct Pages");
            }
            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
            {
                context.Pages.Attach(ePages);
                context.Entry(ePages).Property(x => x.endDate).IsModified = true;

                await context.SaveChangesAsync();
            }

            return ePages;
        }


        public int gettotalPagesCount()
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
                    sQuery.AppendFormat(" select count(*)as PagesCount from Pages where EndDate is null ");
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

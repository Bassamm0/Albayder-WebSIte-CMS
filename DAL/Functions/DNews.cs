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
	public class DNews
	{
		public List<ENews> getAllNews()
		{
			List<ENews> users = new List<ENews>();

			var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
			var conn = context.Database.GetDbConnection();
			try
			{
				conn.Open();
				using (var command = conn.CreateCommand())
				{

					StringBuilder sQuery = new StringBuilder();
					sQuery.Append(" Select * from News C ");
					sQuery.Append(" where C.EndDate is null order by C.createdDate desc  ");

					command.CommandText = sQuery.ToString();
					DbDataReader dataReader = command.ExecuteReader();

					if (dataReader.HasRows)
					{
						while (dataReader.Read())
						{
							ENews oENews = new ENews();
							if (dataReader["newsId"] != DBNull.Value) { oENews.newsId = (int)dataReader["newsId"]; }
							if (dataReader["title"] != DBNull.Value) { oENews.title = (string)dataReader["title"]; }
							if (dataReader["brief"] != DBNull.Value) { oENews.brief = (string)dataReader["brief"]; }
							if (dataReader["details"] != DBNull.Value) { oENews.details = (string)dataReader["details"]; }
							if (dataReader["fileName"] != DBNull.Value) { oENews.fileName = (string)dataReader["fileName"]; }
							if (dataReader["createdDate"] != DBNull.Value) { oENews.createdDate = (DateTime)dataReader["createdDate"]; }

							users.Add(oENews);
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

        public ENews getTopNews()
        {


            var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
            var conn = context.Database.GetDbConnection();
            ENews oENews = null;
            try
            {
                conn.Open();
                using (var command = conn.CreateCommand())
                {
                    StringBuilder sQuery = new StringBuilder();
                    sQuery.Append(" Select top(1) * from News C ");
                    sQuery.AppendFormat("  where C.EndDate is null  order by C.createdDate desc ");

                    command.CommandText = sQuery.ToString();
                    DbDataReader dataReader = command.ExecuteReader();

                    if (dataReader.HasRows)
                    {
                        while (dataReader.Read())
                        {
                            oENews = new ENews();
                            if (dataReader["newsId"] != DBNull.Value) { oENews.newsId = (int)dataReader["newsId"]; }
                            if (dataReader["title"] != DBNull.Value) { oENews.title = (string)dataReader["title"]; }
                            if (dataReader["brief"] != DBNull.Value) { oENews.brief = (string)dataReader["brief"]; }
                            if (dataReader["details"] != DBNull.Value) { oENews.details = (string)dataReader["details"]; }
                            if (dataReader["fileName"] != DBNull.Value) { oENews.fileName = (string)dataReader["fileName"]; }
                            if (dataReader["createdDate"] != DBNull.Value) { oENews.createdDate = (DateTime)dataReader["createdDate"]; }

                        }
                    }
                    dataReader.Dispose();
                }
            }
            finally
            {
                conn.Close();
            }

            return oENews;
        }


		public List<ENews> getTopThreeNews()
		{
			List<ENews> users = new List<ENews>();

			var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
			var conn = context.Database.GetDbConnection();
			try
			{
				conn.Open();
				using (var command = conn.CreateCommand())
				{

					StringBuilder sQuery = new StringBuilder();
					sQuery.Append(" Select top(3) * from News C ");
					sQuery.AppendFormat("  where C.EndDate is null  order by C.createdDate desc ");

					command.CommandText = sQuery.ToString();
					DbDataReader dataReader = command.ExecuteReader();

					if (dataReader.HasRows)
					{
						while (dataReader.Read())
						{
							ENews oENews = new ENews();
							if (dataReader["newsId"] != DBNull.Value) { oENews.newsId = (int)dataReader["newsId"]; }
							if (dataReader["title"] != DBNull.Value) { oENews.title = (string)dataReader["title"]; }
							if (dataReader["brief"] != DBNull.Value) { oENews.brief = (string)dataReader["brief"]; }
							if (dataReader["details"] != DBNull.Value) { oENews.details = (string)dataReader["details"]; }
							if (dataReader["fileName"] != DBNull.Value) { oENews.fileName = (string)dataReader["fileName"]; }
							if (dataReader["createdDate"] != DBNull.Value) { oENews.createdDate = (DateTime)dataReader["createdDate"]; }

							users.Add(oENews);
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



		public ENews getSingleNews(int Id)
		{


			var context = new DatabaseContext(DatabaseContext.ops.dbOptions);
			var conn = context.Database.GetDbConnection();
			ENews oENews = null;
			try
			{
				conn.Open();
				using (var command = conn.CreateCommand())
				{
					StringBuilder sQuery = new StringBuilder();
					sQuery.Append(" Select * from News C ");
					sQuery.AppendFormat(" where C.NewsId ={0} ", Id);

					command.CommandText = sQuery.ToString();
					DbDataReader dataReader = command.ExecuteReader();

					if (dataReader.HasRows)
					{
						while (dataReader.Read())
						{
							oENews = new ENews();
							if (dataReader["newsId"] != DBNull.Value) { oENews.newsId = (int)dataReader["newsId"]; }
							if (dataReader["title"] != DBNull.Value) { oENews.title = (string)dataReader["title"]; }
							if (dataReader["brief"] != DBNull.Value) { oENews.brief = (string)dataReader["brief"]; }
							if (dataReader["details"] != DBNull.Value) { oENews.details = (string)dataReader["details"]; }
							if (dataReader["fileName"] != DBNull.Value) { oENews.fileName = (string)dataReader["fileName"]; }
							if (dataReader["createdDate"] != DBNull.Value) { oENews.createdDate = (DateTime)dataReader["createdDate"]; }

						}
					}
					dataReader.Dispose();
				}
			}
			finally
			{
				conn.Close();
			}

			return oENews;
		}

		public async Task<ENews> addNews(ENews newNews)
		{
			newNews.createdDate = DateTime.UtcNow;
			using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
			{
				await context.News.AddAsync(newNews);
				await context.SaveChangesAsync();
			}

			return newNews;
		}
		public async Task<ENews> updateNews(ENews News)
		{
			ENews eNews = new ENews();
			eNews = getSingleNews(News.newsId);
			News.createdDate = eNews.createdDate;
			if (eNews == null)
			{
				throw new DomainValidationFundException("Validation : The News is not found, make sure you are updating the correct News");
			}
		 

            using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
			{
				context.News.Attach(News);
				context.Entry(News).Property(x => x.title).IsModified = true;
				context.Entry(News).Property(x => x.brief).IsModified = true;
				context.Entry(News).Property(x => x.details).IsModified = true;
				context.Entry(News).Property(x => x.fileName).IsModified = true;
                context.Entry(News).Property(x => x.createdDate).IsModified = true;


				await context.SaveChangesAsync();
			}

			return News;
		}
		public async Task<ENews> deleteNews(int Id)
		{
			ENews eNews = new ENews();
			eNews = getSingleNews(Id);
			if (eNews == null)
			{
				throw new DomainValidationFundException("Validation : The News is not found, make sure you are deleting the correct News");
			}
			using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
			{
				context.News.Remove(eNews);
				await context.SaveChangesAsync();

			}

			return eNews;
		}


		public async Task<ENews> removeNews(int id)
		{
			ENews eNews = new ENews();


			eNews = getSingleNews(id);
			eNews.endDate = DateTime.UtcNow;

			if (eNews == null)
			{
				throw new DomainValidationFundException("Validation : The News is not found, make sure you are removing the correct News");
			}
			using (var context = new DatabaseContext(DatabaseContext.ops.dbOptions))
			{
				context.News.Attach(eNews);
				context.Entry(eNews).Property(x => x.endDate).IsModified = true;

				await context.SaveChangesAsync();
			}

			return eNews;
		}


	
	}
}

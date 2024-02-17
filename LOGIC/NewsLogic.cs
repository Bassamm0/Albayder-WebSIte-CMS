using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces;
using DAL;
using Entity;
using DAL.Functions;

namespace LOGIC
{
	public class NewsLogic
	{
		DNews dNews = new DNews();
		public async Task<List<ENews>> getAllNews()
		{

			List<ENews> News = new List<ENews>();

			News = dNews.getAllNews();



			return News;
		}
		
		public async Task<ENews> getNewsById(int id)
		{

			ENews News = dNews.getSingleNews(id);

			return News;
		}
		public async Task<List<ENews>> getTopThreeNews()
		{

			List<ENews> News = new List<ENews>();

			News = dNews.getTopThreeNews();



			return News;
		}

		public async Task<ENews> getTopNews()
        {

            ENews News = dNews.getTopNews();

            return News;
        }
        public async Task<Boolean> addNews(ENews newNews)
		{

			var resul = await dNews.addNews(newNews);
			if (resul.newsId > 0)
			{
				return true;
			}
			else
			{
				return false;
			}
		}
		public async Task<Boolean> updateNews(ENews News)
		{

			var resul = await dNews.updateNews(News);
			if (resul != null && resul.newsId > 0)
			{
				return true;
			}
			else
			{
				return false;
			}

		}
		public async Task<Boolean> deleteNews(int Id)
		{

			var resul = await dNews.deleteNews(Id);
			if (resul != null && resul.newsId > 0)
			{
				return true;
			}
			else
			{
				return false;
			}
		}
		public async Task<Boolean> removeNews(int id)
		{

			var resul = await dNews.removeNews(id);
			if (resul != null && resul.newsId > 0)
			{
				return true;
			}
			else
			{
				return false;
			}

		}
	}
}

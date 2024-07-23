using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Entity;

namespace DAL.DataContext
{
    public class DatabaseContext :DbContext
    {

        public class OptionsBuild
        {
            public OptionsBuild()
            {
                settings = new AppConfiguration();
                opsBuilder = new DbContextOptionsBuilder<DatabaseContext>();
                opsBuilder.UseSqlServer(settings.sqlConnectionString);
                dbOptions = opsBuilder.Options;

            }
            public DbContextOptionsBuilder<DatabaseContext> opsBuilder { get; set; }
            public DbContextOptions<DatabaseContext> dbOptions { get; set; }
            private AppConfiguration settings { get; set; }


        }
        public static OptionsBuild ops =new OptionsBuild();
        public DatabaseContext(DbContextOptions<DatabaseContext>options): base(options) { }

        public DbSet<EUser> Users { get; set; }
        public DbSet<ECompanies> Companies { get; set; }
        public DbSet<EBranchs> Branchs { get; set; }
        public DbSet<ERecoverPassword> RecoverPassword { get; set; }
        public DbSet<EUserAndBranch> UserAndBranch { get; set; }
        public DbSet<AuthenticationLevel> AuthenticationLevels { get; set; }
        public DbSet<ELoginLog> LoginLog { get; set; }
        public DbSet<EErrorLogin> ErrorLogin { get; set; }
        public DbSet<EServices> Services { get; set; }
        public DbSet<EServiceDetails> ServiceDetails { get; set; }
        public DbSet<ECorrectiveServiceDetails> CorrectiveServiceDetails { get; set; }
        public DbSet<EServicePictures> ServicePictures{ get; set; }
        public DbSet<EServiceComment> ServiceComment{ get; set; }
        public DbSet<EMaterials> materials{ get; set; }
        public DbSet<EServiceQuote> ServiceQuotes { get; set; }
        public DbSet<EQuotationDetails> quotationDetails { get; set; }
        public DbSet<ECalenderEvents> CalenderEvents { get; set; }
        public DbSet<EEquipments> Equipments { get; set; }
        public DbSet<Etickets> tickets { get; set; }
        public DbSet<EticketAndStatus> ticketAndStatus { get; set; }
        public DbSet<EticketLog> ticketLog { get; set; }
        public DbSet<EticketAndUser> ticketAndUser { get; set; }
        public DbSet<EticketAndService> ticketAndService { get; set; }
        public DbSet<EticketFiles> ticketFiles { get; set; }
        public DbSet<ELogFiles> ticketLogFiles { get; set; }
        public DbSet<EProductCategory> productCategory { get; set; }
        public DbSet<EProducts> Products { get; set; }
        public DbSet<EproductMedia> productMedia { get; set; }
        public DbSet<ESpareParts> SpareParts { get; set; }
        public DbSet<EsparepartMedia> sparepartMedia { get; set; }
        public DbSet<Einventery> inventery { get; set; }
        public DbSet<EofferService> offerService { get; set; }
        public DbSet<Esupplier> supplier { get; set; }
        public DbSet<EPages> Pages { get; set; }
        public DbSet<EmainScroll> mainScroll { get; set; }
        public DbSet<EnewProduct> newProduct { get; set; }
        public DbSet<EwebSettings> webSettings { get; set; }
        public DbSet<EserviceCategory> serviceCategory { get; set; }
        public DbSet<EProductSubcategory> ProductSubcategory { get; set; }
        public DbSet <ESpareparteCategory> SpareparteCategory { get; set; }
        public DbSet <EPartner> Partner { get; set; }
        public DbSet <Einquiry> inquiry { get; set; }
		public DbSet <ENews> News { get; set; }
        public DbSet <EEquipmentqrcode> Equipmentqrcode { get; set; }
        public DbSet <EShippingAddress> ShippingAddress { get; set; }
        public DbSet <EDevice> device { get; set; }
        public DbSet <EUserDevices> userDevices { get; set; }
        public DbSet <ENotifications> Notifications { get; set; }
        public DbSet <ERequestVisit> requestVisit { get; set; }

        

    }
}

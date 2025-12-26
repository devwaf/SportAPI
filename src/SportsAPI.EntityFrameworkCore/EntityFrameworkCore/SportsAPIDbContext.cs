using Microsoft.EntityFrameworkCore;
using Abp.Zero.EntityFrameworkCore;
using SportsAPI.Authorization.Roles;
using SportsAPI.Authorization.Users;
using SportsAPI.MultiTenancy;
using SportsAPI.Entities;

namespace SportsAPI.EntityFrameworkCore
{
    public class SportsAPIDbContext : AbpZeroDbContext<Tenant, Role, User, SportsAPIDbContext>
    {
        /* Define a DbSet for each entity of the application */
        public virtual DbSet<InspectVideo> InspectVideo { get; set; }//检测视频
        public virtual DbSet<SportHistory> SportHistory { get; set; }//运动历史
        public virtual DbSet<SportType> SportType { get; set; }//运动类型
        public virtual DbSet<UserInfo> UserInfo { get; set; }//用户信息
        public virtual DbSet<FileManage> FileManage { get; set; }//文件上传
        public virtual DbSet<Test> Test { get; set; } //测试

        public SportsAPIDbContext(DbContextOptions<SportsAPIDbContext> options)
            : base(options)
        {
        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().Ignore(a => a.Name);
            modelBuilder.Entity<User>().Ignore(a => a.Surname);

            modelBuilder.Entity<User>().Property(a => a.EmailAddress).IsRequired(false);

        }
    }
}

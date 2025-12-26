using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Authorization.Users;
using Abp.Extensions;

namespace SportsAPI.Authorization.Users
{
    public class User : AbpUser<User>
    {
        /// <summary>
        /// 邮箱
        /// </summary>      
        [Required(AllowEmptyStrings = true)]
        public override string EmailAddress { get; set; }
        private new string Name { get; set; }
        private new string Surname { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public virtual string Gender { get; set; }
        /// <summary>
        /// 头像（相对路径：最好单独搞个文件夹）
        /// </summary>
        public virtual string HeadPortrait { get; set; }
        /// <summary>
        /// 身高
        /// </summary>
        public virtual string Height { get; set; }
        /// <summary>
        /// 体重
        /// </summary>
        public virtual string Weight { get; set; }
        /// <summary>
        /// 自我介绍
        /// </summary>
        public virtual string SelfIntroduction { get; set; }

        public const string DefaultPassword = "123456";

        public static string CreateRandomPassword()
        {
            return Guid.NewGuid().ToString("N").Truncate(16);
        }

        public static User CreateTenantAdminUser(int tenantId, string emailAddress)
        {
            var user = new User
            {
                TenantId = tenantId,
                UserName = AdminUserName,
                Name = AdminUserName,
                Surname = AdminUserName,
                EmailAddress = emailAddress,
                Roles = new List<UserRole>()
            };

            user.SetNormalizedNames();

            return user;
        }
    }
}

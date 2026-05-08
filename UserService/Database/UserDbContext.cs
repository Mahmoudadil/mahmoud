using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UserService.Models;

namespace UserService.Database
{
    public class UserDbContext : IdentityDbContext<ApplicationUser>
    {
        public UserDbContext(DbContextOptions<UserDbContext> options)
           : base(options)
        {
        }
        public DbSet<Notification> Notifications { get; set; }

        //        override protected void OnModelCreating(ModelBuilder builder)
        //        {
        //            base.OnModelCreating(builder);
        //            //var adminRoleId = "530064d1-8724-4632-a320-94d38f5f4b50";
        //            //var customerRoleId = "8e154030-9975-47e0-9473-b328a699042b";
        //            //builder.Entity<IdentityRole>().HasData(
        //            //    new IdentityRole { Id = adminRoleId, Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = "1" },
        //            //    new IdentityRole { Id = customerRoleId, Name = "Customer", NormalizedName = "CUSTOMER", ConcurrencyStamp = "2" }
        //            //);

        //            //var adminUserId = "8e154030-d621-a320-b861-94d38f5f4b50";
        //            //var customPasswordHash = "69FpCZxmHV6hqu9homejwsSQ2ZMw/gLu58y5ZS7NHE0=";
        //            //var customPasswordSalt = "FFgYk4+27YAWzCy4LKQw6A==";

        //            //var adminUser = new ApplicationUser
        //            //{
        //            //    Id = adminUserId,
        //            //    UserName = "admin@gmail.com",
        //            //    NormalizedUserName = "ADMIN@GMAIL.COM",
        //            //    Email = "admin@gmail.com",
        //            //    NormalizedEmail = "ADMIN@GMAIL.COM",
        //            //    EmailConfirmed = true,
        //            //    FullName = "Abdallh Alkomy",
        //            //    PhoneNumber = "0000000000",

        //            //    SecurityStamp = "B76E9B9A-4B6A-4A7B-9E1A-0C0C0C0C0C0C",
        //            //    ConcurrencyStamp = "D1A1A1A1-B2B2-C3C3-D4D4-E5E5E5E5E5E5",

        //            //    PasswordHash = "AQAAAAIAAYagAAAAEBXAVuMcI3TT4Lgu/3n2T40idp46T9AQ5rEpoBYDRIImZiS+bArkYvRowk6/xdrM6A==",

        //            //};

        ////            builder.Entity<ApplicationUser>().HasData(adminUser);
        ////            builder.Entity<IdentityUserRole<string>>().HasData(
        ////    new IdentityUserRole<string>
        ////    {
        ////        UserId = adminUserId,
        ////        RoleId = adminRoleId
        ////    }
        ////);
        //        }
    }
}

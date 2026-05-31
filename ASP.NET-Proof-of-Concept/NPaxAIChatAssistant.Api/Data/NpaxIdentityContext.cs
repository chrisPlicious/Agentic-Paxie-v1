using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NPaxAIChatAssistant.Api.EFModels;

namespace NPaxAIChatAssistant.Api.Data
{
    public class NpaxIdentityContext : IdentityDbContext<Admin, IdentityRole<int>, int>
    {
        public NpaxIdentityContext(DbContextOptions<NpaxIdentityContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }

    public class NpaxUserIdentityContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public NpaxUserIdentityContext(DbContextOptions<NpaxUserIdentityContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<User>().ToTable("AppUsers");
            builder.Entity<IdentityRole<int>>().ToTable("AppRoles");
            builder.Entity<IdentityUserRole<int>>().ToTable("AppUserRoles");
            builder.Entity<IdentityUserClaim<int>>().ToTable("AppUserClaims");
            builder.Entity<IdentityUserLogin<int>>().ToTable("AppUserLogins");
            builder.Entity<IdentityRoleClaim<int>>().ToTable("AppRoleClaims");
            builder.Entity<IdentityUserToken<int>>().ToTable("AppUserTokens");

            builder.Entity<IdentityRole<int>>()
                .HasIndex(r => r.NormalizedName)
                .HasDatabaseName("AppRoleNameIndex")
                .IsUnique();

            builder.Entity<User>()
                .HasIndex(u => u.NormalizedEmail)
                .HasDatabaseName("AppEmailIndex");

            builder.Entity<User>()
                .HasIndex(u => u.NormalizedUserName)
                .HasDatabaseName("AppUserNameIndex")
                .IsUnique();
        }
    }
}

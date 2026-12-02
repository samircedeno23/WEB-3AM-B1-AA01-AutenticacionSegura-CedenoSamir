using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Datos.Migrations;
[DbContext(typeof(AppDbContext))]
public sealed class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder b)
    {
        b.HasAnnotation("ProductVersion", "8.0.34").HasAnnotation("Relational:MaxIdentifierLength",128);
        b.UseIdentityColumns();
        b.Entity<ApplicationUser>(e=>{
            e.ToTable("AspNetUsers"); e.HasKey(x=>x.Id); e.Property(x=>x.Id).HasColumnType("nvarchar(450)");
            e.Property(x=>x.UserName).HasMaxLength(256); e.Property(x=>x.NormalizedUserName).HasMaxLength(256); e.Property(x=>x.Email).HasMaxLength(256); e.Property(x=>x.NormalizedEmail).HasMaxLength(256);
            e.Property(x=>x.FullName).HasMaxLength(120).IsRequired(); e.Property(x=>x.ConcurrencyStamp).IsConcurrencyToken();
            e.HasIndex(x=>x.NormalizedUserName).HasDatabaseName("UserNameIndex").IsUnique().HasFilter("[NormalizedUserName] IS NOT NULL");
            e.HasIndex(x=>x.NormalizedEmail).HasDatabaseName("EmailIndex").IsUnique().HasFilter("[NormalizedEmail] IS NOT NULL");
        });
        b.Entity<IdentityRole>(e=>{
            e.ToTable("AspNetRoles");e.HasKey(x=>x.Id);e.Property(x=>x.Id).HasColumnType("nvarchar(450)");e.Property(x=>x.Name).HasMaxLength(256);e.Property(x=>x.NormalizedName).HasMaxLength(256);e.Property(x=>x.ConcurrencyStamp).IsConcurrencyToken();e.HasIndex(x=>x.NormalizedName).HasDatabaseName("RoleNameIndex").IsUnique().HasFilter("[NormalizedName] IS NOT NULL");
        });
        b.Entity<IdentityUserRole<string>>(e=>{e.ToTable("AspNetUserRoles");e.HasKey(x=>new{x.UserId,x.RoleId});e.HasOne<ApplicationUser>().WithMany().HasForeignKey(x=>x.UserId).IsRequired();e.HasOne<IdentityRole>().WithMany().HasForeignKey(x=>x.RoleId).IsRequired();});
        b.Entity<IdentityUserClaim<string>>(e=>{e.ToTable("AspNetUserClaims");e.HasKey(x=>x.Id);e.HasOne<ApplicationUser>().WithMany().HasForeignKey(x=>x.UserId).IsRequired();});
        b.Entity<IdentityRoleClaim<string>>(e=>{e.ToTable("AspNetRoleClaims");e.HasKey(x=>x.Id);e.HasOne<IdentityRole>().WithMany().HasForeignKey(x=>x.RoleId).IsRequired();});
        b.Entity<IdentityUserLogin<string>>(e=>{e.ToTable("AspNetUserLogins");e.HasKey(x=>new{x.LoginProvider,x.ProviderKey});e.Property(x=>x.LoginProvider).HasMaxLength(128);e.Property(x=>x.ProviderKey).HasMaxLength(128);e.HasOne<ApplicationUser>().WithMany().HasForeignKey(x=>x.UserId).IsRequired();});
        b.Entity<IdentityUserToken<string>>(e=>{e.ToTable("AspNetUserTokens");e.HasKey(x=>new{x.UserId,x.LoginProvider,x.Name});e.Property(x=>x.LoginProvider).HasMaxLength(128);e.Property(x=>x.Name).HasMaxLength(128);e.HasOne<ApplicationUser>().WithMany().HasForeignKey(x=>x.UserId).IsRequired();});
    }
}

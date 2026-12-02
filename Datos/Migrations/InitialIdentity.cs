using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Datos.Migrations;
[DbContext(typeof(AppDbContext))]
[Migration("20261127000000_InitialIdentity")]
public sealed class InitialIdentity : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        using var stream = typeof(InitialIdentity).Assembly.GetManifestResourceStream("Datos.Migrations.InitialSchema.sql") ?? throw new InvalidOperationException("Falta InitialSchema.sql");
        using var reader = new StreamReader(stream);
        migrationBuilder.Sql(reader.ReadToEnd());
    }
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("DROP TABLE [AspNetUserTokens]; DROP TABLE [AspNetUserRoles]; DROP TABLE [AspNetUserLogins]; DROP TABLE [AspNetUserClaims]; DROP TABLE [AspNetRoleClaims]; DROP TABLE [AspNetUsers]; DROP TABLE [AspNetRoles];");
}

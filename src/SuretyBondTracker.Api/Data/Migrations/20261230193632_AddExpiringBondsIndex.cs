using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SuretyBondTracker.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddExpiringBondsIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Bonds_ExpiryDate_Open",
                table: "Bonds",
                column: "ExpiryDate",
                filter: "[Status] IN (N'Active', N'Expiring')")
                .Annotation("SqlServer:Include", new[] { "BondNumber", "Type", "PrincipalId", "Obligee", "BondAmount", "Premium", "EffectiveDate", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Bonds_ExpiryDate_Open",
                table: "Bonds");
        }
    }
}

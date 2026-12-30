using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SuretyBondTracker.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBondSummaryProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // CREATE PROCEDURE must be alone in its batch. EXEC gives it its own, so generated scripts work too.
            migrationBuilder.Sql(
                """
                EXEC(N'
                CREATE PROCEDURE dbo.usp_BondSummaryByType
                AS
                BEGIN
                    SET NOCOUNT ON;

                    SELECT
                        [Type],
                        COUNT(*) AS BondCount,
                        SUM(Premium) AS TotalPremium
                    FROM dbo.Bonds
                    WHERE [Status] <> N''Cancelled''
                    GROUP BY [Type]
                    ORDER BY [Type];
                END
                ');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE dbo.usp_BondSummaryByType;");
        }
    }
}

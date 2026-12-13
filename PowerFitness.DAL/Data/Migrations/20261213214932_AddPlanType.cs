using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PowerFitness.DAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPlanType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PlanType",
                table: "Plans",
                type: "int",
                nullable: false,
                defaultValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlanType",
                table: "Plans");
        }
    }
}

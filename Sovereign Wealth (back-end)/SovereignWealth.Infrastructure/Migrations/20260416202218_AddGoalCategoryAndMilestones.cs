using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SovereignWealth.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGoalCategoryAndMilestones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TargetAmount_Value",
                table: "FinancialGoals",
                newName: "TargetAmount");

            migrationBuilder.RenameColumn(
                name: "TargetAmount_Currency",
                table: "FinancialGoals",
                newName: "TargetCurrency");

            migrationBuilder.RenameColumn(
                name: "CurrentAmount_Value",
                table: "FinancialGoals",
                newName: "CurrentAmount");

            migrationBuilder.RenameColumn(
                name: "CurrentAmount_Currency",
                table: "FinancialGoals",
                newName: "CurrentCurrency");

            migrationBuilder.AddColumn<int>(
                name: "Category",
                table: "FinancialGoals",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "FinancialGoals",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "Milestone",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    TargetAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    Currency = table.Column<string>(type: "TEXT", nullable: false),
                    IsAchieved = table.Column<bool>(type: "INTEGER", nullable: false),
                    FinancialGoalId = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Milestone", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Milestone_FinancialGoals_FinancialGoalId",
                        column: x => x.FinancialGoalId,
                        principalTable: "FinancialGoals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Milestone_FinancialGoalId",
                table: "Milestone",
                column: "FinancialGoalId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Milestone");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "FinancialGoals");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "FinancialGoals");

            migrationBuilder.RenameColumn(
                name: "TargetCurrency",
                table: "FinancialGoals",
                newName: "TargetAmount_Currency");

            migrationBuilder.RenameColumn(
                name: "TargetAmount",
                table: "FinancialGoals",
                newName: "TargetAmount_Value");

            migrationBuilder.RenameColumn(
                name: "CurrentCurrency",
                table: "FinancialGoals",
                newName: "CurrentAmount_Currency");

            migrationBuilder.RenameColumn(
                name: "CurrentAmount",
                table: "FinancialGoals",
                newName: "CurrentAmount_Value");
        }
    }
}

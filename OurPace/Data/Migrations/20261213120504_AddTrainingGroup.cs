using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OurPace.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTrainingGroup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TrainingGroup",
                columns: table => new
                {
                    GroupId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    InviteCode = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    WeeklyGoalKm = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingGroup", x => x.GroupId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TrainingGroup_InviteCode",
                table: "TrainingGroup",
                column: "InviteCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TrainingGroup");
        }
    }
}

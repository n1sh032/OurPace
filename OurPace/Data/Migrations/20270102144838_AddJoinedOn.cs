using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OurPace.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddJoinedOn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "JoinedOn",
                table: "GroupMembership",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JoinedOn",
                table: "GroupMembership");
        }
    }
}

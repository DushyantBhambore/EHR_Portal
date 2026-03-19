using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infraastructure.Migrations
{
    /// <inheritdoc />
    public partial class office5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Appoinment",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Appoinment",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "Appoinment",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedOn",
                table: "Appoinment",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Appoinment",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeletd",
                table: "Appoinment",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "UpdateBy",
                table: "Appoinment",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedOn",
                table: "Appoinment",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Appoinment");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Appoinment");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "Appoinment");

            migrationBuilder.DropColumn(
                name: "DeletedOn",
                table: "Appoinment");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Appoinment");

            migrationBuilder.DropColumn(
                name: "IsDeletd",
                table: "Appoinment");

            migrationBuilder.DropColumn(
                name: "UpdateBy",
                table: "Appoinment");

            migrationBuilder.DropColumn(
                name: "UpdatedOn",
                table: "Appoinment");
        }
    }
}

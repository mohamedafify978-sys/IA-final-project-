using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Eventra.Migrations
{
    /// <inheritdoc />
    public partial class RestoreUserBlockingAndApproval : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BlockedAt",
                table: "Organizers");

            migrationBuilder.DropColumn(
                name: "BlockedReason",
                table: "Organizers");

            migrationBuilder.DropColumn(
                name: "IsBlocked",
                table: "Organizers");

            migrationBuilder.AddColumn<DateTime>(
                name: "BlockedAt",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BlockedReason",
                table: "Users",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsBlocked",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                columns: new[] { "BlockedAt", "BlockedReason", "PasswordHash" },
                values: new object[] { null, null, "$2a$11$K8IeVmHYypdL3EO5h9J59OMLeR5A9dLGFmk.uy5QPl/pnuo834iFu" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "BlockedAt", "BlockedReason", "PasswordHash" },
                values: new object[] { null, null, "$2a$11$bZDHe5UlL8ArZ/bvQ4Umqermex3fKr1LmKpQIZezLYM48VCiYchdy" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BlockedAt",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "BlockedReason",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsBlocked",
                table: "Users");

            migrationBuilder.AddColumn<DateTime>(
                name: "BlockedAt",
                table: "Organizers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BlockedReason",
                table: "Organizers",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsBlocked",
                table: "Organizers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Organizers",
                keyColumn: "UserId",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                columns: new[] { "BlockedAt", "BlockedReason" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                column: "PasswordHash",
                value: "$2a$11$Qc/Modsiole73K9Lc7K7Uugd/sSW0BBsGIho9gZBtCJmEhOAuwEjm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"),
                column: "PasswordHash",
                value: "$2a$11$U7A1qZhEOdHEqxOTbiSrH.fZUGF5fGDwHcUxJ0.KTrWCOQHY3fUGC");
        }
    }
}

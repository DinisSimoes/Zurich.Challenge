using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zurich.Challenge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeInsuredIdentifierToCpf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InsuredId",
                table: "insurances");

            migrationBuilder.AddColumn<string>(
                name: "InsuredCpf",
                table: "insurances",
                type: "character varying(11)",
                maxLength: 11,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InsuredCpf",
                table: "insurances");

            migrationBuilder.AddColumn<Guid>(
                name: "InsuredId",
                table: "insurances",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }
    }
}

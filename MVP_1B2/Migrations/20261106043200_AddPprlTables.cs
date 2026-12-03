using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVP_1B2.Migrations
{
    /// <inheritdoc />
    public partial class AddPprlTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PartnerClientRecords",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PartnerRecordCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartnerClientRecords", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PprlTokenRecords",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SourceSystem = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SourceRecordID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmailDobToken = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    PhoneDobToken = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    NameDobToken = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PprlTokenRecords", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PartnerClientRecords_PartnerRecordCode",
                table: "PartnerClientRecords",
                column: "PartnerRecordCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PprlTokenRecords_SourceSystem_SourceRecordID",
                table: "PprlTokenRecords",
                columns: new[] { "SourceSystem", "SourceRecordID" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PartnerClientRecords");

            migrationBuilder.DropTable(
                name: "PprlTokenRecords");
        }
    }
}

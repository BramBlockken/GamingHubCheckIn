using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GamingHubCheckIn.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261216170856_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Items",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Type = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Items", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Students",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                RegisteredAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                LastSeenAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Students", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "VolunteerShifts",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                VolunteerName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                StartedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                EndedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VolunteerShifts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Sessions",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                StudentId = table.Column<int>(type: "INTEGER", nullable: false),
                CheckedInAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                CheckedOutAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                WasForcedCheckOut = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Sessions", x => x.Id);
                table.ForeignKey(
                    name: "FK_Sessions_Students_StudentId",
                    column: x => x.StudentId,
                    principalTable: "Students",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ActivityEntries",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                OccurredAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ShiftId = table.Column<int>(type: "INTEGER", nullable: false),
                Action = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                StudentId = table.Column<int>(type: "INTEGER", nullable: true),
                ItemId = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ActivityEntries", x => x.Id);
                table.ForeignKey(
                    name: "FK_ActivityEntries_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ActivityEntries_Students_StudentId",
                    column: x => x.StudentId,
                    principalTable: "Students",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_ActivityEntries_VolunteerShifts_ShiftId",
                    column: x => x.ShiftId,
                    principalTable: "VolunteerShifts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Loan",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                SessionId = table.Column<int>(type: "INTEGER", nullable: false),
                ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                LoanedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ReturnedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Loan", x => x.Id);
                table.ForeignKey(
                    name: "FK_Loan_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Loan_Sessions_SessionId",
                    column: x => x.SessionId,
                    principalTable: "Sessions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ActivityEntries_ItemId",
            table: "ActivityEntries",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_ActivityEntries_OccurredAt",
            table: "ActivityEntries",
            column: "OccurredAt");

        migrationBuilder.CreateIndex(
            name: "IX_ActivityEntries_ShiftId",
            table: "ActivityEntries",
            column: "ShiftId");

        migrationBuilder.CreateIndex(
            name: "IX_ActivityEntries_StudentId",
            table: "ActivityEntries",
            column: "StudentId");

        migrationBuilder.CreateIndex(
            name: "IX_Loan_ItemId",
            table: "Loan",
            column: "ItemId",
            unique: true,
            filter: "ReturnedAt IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Loan_SessionId",
            table: "Loan",
            column: "SessionId");

        migrationBuilder.CreateIndex(
            name: "IX_Sessions_StudentId",
            table: "Sessions",
            column: "StudentId",
            unique: true,
            filter: "CheckedOutAt IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Students_FullName",
            table: "Students",
            column: "FullName");

        migrationBuilder.CreateIndex(
            name: "IX_Students_LastSeenAt",
            table: "Students",
            column: "LastSeenAt");

        migrationBuilder.CreateIndex(
            name: "IX_VolunteerShifts_EndedAt",
            table: "VolunteerShifts",
            column: "EndedAt");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ActivityEntries");

        migrationBuilder.DropTable(
            name: "Loan");

        migrationBuilder.DropTable(
            name: "VolunteerShifts");

        migrationBuilder.DropTable(
            name: "Items");

        migrationBuilder.DropTable(
            name: "Sessions");

        migrationBuilder.DropTable(
            name: "Students");
    }
}

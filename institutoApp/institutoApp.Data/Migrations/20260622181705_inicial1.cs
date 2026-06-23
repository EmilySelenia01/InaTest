using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace institutoApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class inicial1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbCourse",
                columns: table => new
                {
                    IdCourse = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MaximumCapacity = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbCourse", x => x.IdCourse);
                });

            migrationBuilder.CreateTable(
                name: "tbStudent",
                columns: table => new
                {
                    IdStudent = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Identification = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FirsttLastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SecondLastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbStudent", x => x.IdStudent);
                });

            migrationBuilder.CreateTable(
                name: "tbEnrollment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdStudent = table.Column<int>(type: "int", nullable: false),
                    IdCourse = table.Column<int>(type: "int", nullable: false),
                    EnrollmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbEnrollment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbEnrollment_tbCourse_IdCourse",
                        column: x => x.IdCourse,
                        principalTable: "tbCourse",
                        principalColumn: "IdCourse",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbEnrollment_tbStudent_IdStudent",
                        column: x => x.IdStudent,
                        principalTable: "tbStudent",
                        principalColumn: "IdStudent",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbCourse_Name",
                table: "tbCourse",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbEnrollment_IdCourse",
                table: "tbEnrollment",
                column: "IdCourse");

            migrationBuilder.CreateIndex(
                name: "IX_tbEnrollment_IdStudent",
                table: "tbEnrollment",
                column: "IdStudent");

            migrationBuilder.CreateIndex(
                name: "IX_tbStudent_Identification_Email",
                table: "tbStudent",
                columns: new[] { "Identification", "Email" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbEnrollment");

            migrationBuilder.DropTable(
                name: "tbCourse");

            migrationBuilder.DropTable(
                name: "tbStudent");
        }
    }
}

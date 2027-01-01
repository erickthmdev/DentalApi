using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DentalApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SoftDeleteFilters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Procedures_Code",
                table: "Procedures");

            migrationBuilder.DropIndex(
                name: "IX_Procedures_Name",
                table: "Procedures");

            migrationBuilder.DropIndex(
                name: "IX_Patients_CPF",
                table: "Patients");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_Dentist_DateTime",
                table: "Appointments");

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_Code",
                table: "Procedures",
                column: "Code",
                unique: true,
                filter: "\"Code\" IS NOT NULL AND \"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_Name",
                table: "Procedures",
                column: "Name",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_CPF",
                table: "Patients",
                column: "CPF",
                unique: true,
                filter: "\"CPF\" IS NOT NULL AND \"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_Dentist_DateTime",
                table: "Appointments",
                columns: new[] { "DentistId", "DateTime" },
                unique: true,
                filter: "\"Status\" != 'Cancelled' AND \"IsDeleted\" = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Procedures_Code",
                table: "Procedures");

            migrationBuilder.DropIndex(
                name: "IX_Procedures_Name",
                table: "Procedures");

            migrationBuilder.DropIndex(
                name: "IX_Patients_CPF",
                table: "Patients");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_Dentist_DateTime",
                table: "Appointments");

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_Code",
                table: "Procedures",
                column: "Code",
                unique: true,
                filter: "\"Code\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_Name",
                table: "Procedures",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Patients_CPF",
                table: "Patients",
                column: "CPF",
                unique: true,
                filter: "\"CPF\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_Dentist_DateTime",
                table: "Appointments",
                columns: new[] { "DentistId", "DateTime" },
                unique: true,
                filter: "\"Status\" != 'Cancelled'");
        }
    }
}

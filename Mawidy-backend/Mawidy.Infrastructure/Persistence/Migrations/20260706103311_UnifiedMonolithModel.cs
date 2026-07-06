using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mawidy.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UnifiedMonolithModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BankBranches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CityEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CityAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddressEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddressAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HoursEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HoursAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DistanceKm = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankBranches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BankServices",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Desc = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankServices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HospitalBedTypes",
                columns: table => new
                {
                    BedTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalBedTypes", x => x.BedTypeId);
                });

            migrationBuilder.CreateTable(
                name: "HospitalReports",
                columns: table => new
                {
                    ReportId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PatientPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HospitalName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Complaint = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalReports", x => x.ReportId);
                });

            migrationBuilder.CreateTable(
                name: "Hospitals",
                columns: table => new
                {
                    HospitalId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hospitals", x => x.HospitalId);
                });

            migrationBuilder.CreateTable(
                name: "BankUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsEmployee = table.Column<bool>(type: "bit", nullable: false),
                    BankBranchId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankUsers_BankBranches_BankBranchId",
                        column: x => x.BankBranchId,
                        principalTable: "BankBranches",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "HospitalBeds",
                columns: table => new
                {
                    BedId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BedNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HospitalId = table.Column<int>(type: "int", nullable: false),
                    BedTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalBeds", x => x.BedId);
                    table.ForeignKey(
                        name: "FK_HospitalBeds_HospitalBedTypes_BedTypeId",
                        column: x => x.BedTypeId,
                        principalTable: "HospitalBedTypes",
                        principalColumn: "BedTypeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HospitalBeds_Hospitals_HospitalId",
                        column: x => x.HospitalId,
                        principalTable: "Hospitals",
                        principalColumn: "HospitalId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HospitalBlockedPhones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HospitalId = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BlockedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalBlockedPhones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HospitalBlockedPhones_Hospitals_HospitalId",
                        column: x => x.HospitalId,
                        principalTable: "Hospitals",
                        principalColumn: "HospitalId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HospitalUsers",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HospitalId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalUsers", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_HospitalUsers_Hospitals_HospitalId",
                        column: x => x.HospitalId,
                        principalTable: "Hospitals",
                        principalColumn: "HospitalId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BankAppointments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Service = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BankBranchId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Time = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EmployeeRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankUserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankAppointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankAppointments_BankBranches_BankBranchId",
                        column: x => x.BankBranchId,
                        principalTable: "BankBranches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BankAppointments_BankUsers_BankUserId",
                        column: x => x.BankUserId,
                        principalTable: "BankUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HospitalReservations",
                columns: table => new
                {
                    ReservationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PatientPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CaseDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ETA = table.Column<int>(type: "int", nullable: false),
                    ReservedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HospitalId = table.Column<int>(type: "int", nullable: false),
                    BedTypeId = table.Column<int>(type: "int", nullable: false),
                    BedId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HospitalReservations", x => x.ReservationId);
                    table.ForeignKey(
                        name: "FK_HospitalReservations_HospitalBedTypes_BedTypeId",
                        column: x => x.BedTypeId,
                        principalTable: "HospitalBedTypes",
                        principalColumn: "BedTypeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HospitalReservations_HospitalBeds_BedId",
                        column: x => x.BedId,
                        principalTable: "HospitalBeds",
                        principalColumn: "BedId");
                    table.ForeignKey(
                        name: "FK_HospitalReservations_Hospitals_HospitalId",
                        column: x => x.HospitalId,
                        principalTable: "Hospitals",
                        principalColumn: "HospitalId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "BankBranches",
                columns: new[] { "Id", "AddressAr", "AddressEn", "CityAr", "CityEn", "DistanceKm", "HoursAr", "HoursEn", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, "شارع التسعين، بجوار أمريكانا بلازا", "90th Street, Beside Americana Plaza", "القاهرة الجديدة", "New Cairo", 1.2, "الأحد–الخميس · 8:30–15:00", "Sun–Thu · 8:30–15:00", "البنك الأهلي المصري - التجمع الخامس", "National Bank of Egypt - Fifth Settlement" },
                    { 2, "24 شارع الأهرام، روكسي", "24 El-Ahram Street, Roxy", "القاهرة", "Cairo", 3.3999999999999999, "الأحد–الخميس · 8:30–15:00", "Sun–Thu · 8:30–15:00", "بنك مصر - مصر الجديدة", "Banque Misr - Heliopolis" },
                    { 3, "77 طريق 9، بالقرب من محطة مترو المعادي", "77 Road 9, Near Maadi Metro Station", "القاهرة", "Cairo", 6.0999999999999996, "الأحد–الخميس · 8:30–15:00", "Sun–Thu · 8:30–15:00", "بنك قطر الوطني الأهلي - المعادي", "QNB Alahli - Maadi" },
                    { 4, "120 شارع التحرير", "120 Tahrir Street", "الجيزة", "Giza", 2.7999999999999998, "الأحد–الخميس · 8:30–15:00", "Sun–Thu · 8:30–15:00", "بنك الإسكندرية - الدقي", "Bank of Alexandria - Dokki" },
                    { 5, "الشيخ زايد، داخل كابيتال بيزنس بارك", "Sheikh Zayed, Inside Capital Business Park", "الجيزة", "Giza", 5.5, "الأحد–الخميس · 8:30–15:00", "Sun–Thu · 8:30–15:00", "بنك ناصر الاجتماعي - الشيخ زايد", "Nasser Social Bank - Sheikh Zayed" },
                    { 6, "ميدان فيكتور عمانويل، سموحة", "Victor Emmanuel Square, Smouha", "الإسكندرية", "Alexandria", 11.4, "الأحد–الخميس · 8:30–15:00", "Sun–Thu · 8:30–15:00", "البنك التجاري الدولي - سموحة", "Commercial International Bank (CIB) - Smouha" }
                });

            migrationBuilder.InsertData(
                table: "BankServices",
                columns: new[] { "Id", "Desc", "Icon", "Title" },
                values: new object[,]
                {
                    { "account", "Personal, joint or business accounts in minutes.", "wallet", "Open an Account" },
                    { "business", "Solutions that scale with your company.", "briefcase", "Business Banking" },
                    { "cards", "Black, Platinum and World Elite tiers.", "credit-card", "Premium Cards" },
                    { "loan", "Flexible financing tailored to your goals.", "hand-coins", "Personal Loan" },
                    { "mortgage", "Find your home with competitive rates.", "home", "Mortgage" },
                    { "wealth", "Bespoke advisory for long-term growth.", "trending-up", "Wealth Management" }
                });

            migrationBuilder.InsertData(
                table: "BankUsers",
                columns: new[] { "Id", "Address", "BankBranchId", "City", "Email", "IsEmployee", "Name", "Phone" },
                values: new object[] { 1, "53 شارع الثورة، مصر الجديدة", null, "New Cairo", "adham@mw3dy.com", false, "Adham Emad", "01012345678" });

            migrationBuilder.InsertData(
                table: "HospitalBedTypes",
                columns: new[] { "BedTypeId", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "General intensive care", "ICU" },
                    { 2, "Intensive care cardiac", "CICU" },
                    { 3, "Children’s nursery", "NICU" },
                    { 4, "Artificial respirator", "VENT" }
                });

            migrationBuilder.InsertData(
                table: "Hospitals",
                columns: new[] { "HospitalId", "Address", "City", "CreatedAt", "Description", "Email", "IsActive", "Latitude", "Longitude", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, "Haya El-Gamaa , Fayoum", "Fayoum", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Fayoum_University@gmail.com", true, 29.32141m, 30.83397m, "Fayoum University Hospital", "01012345678" },
                    { 2, "Dallah , Fayoum", "Fayoum", new DateTime(2026, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "El_Haya@gmail.com", true, 29.32343m, 30.85756m, "EL_Haya Hospital", "01098765432" },
                    { 3, "EL-Shader , Fayoum", "Fayoum", new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Al_Salam_Specialized@gmail.com", true, 29.31056m, 30.83940m, "Al Salam Specialized Hospital", "01111111111" }
                });

            migrationBuilder.InsertData(
                table: "BankUsers",
                columns: new[] { "Id", "Address", "BankBranchId", "City", "Email", "IsEmployee", "Name", "Phone" },
                values: new object[] { 2, "Roxy, Cairo", 2, "Heliopolis", "hazem@mw3dy.com", true, "Hazem Ahmed", "01087654321" });

            migrationBuilder.InsertData(
                table: "HospitalBeds",
                columns: new[] { "BedId", "BedNumber", "BedTypeId", "HospitalId", "Status" },
                values: new object[,]
                {
                    { 1, "ICU-01", 1, 1, "Available" },
                    { 2, "ICU-02", 1, 1, "Occupied" },
                    { 3, "CICU-01", 2, 1, "Available" },
                    { 4, "NICU-01", 3, 1, "Available" },
                    { 5, "VENT-01", 4, 1, "Occupied" },
                    { 6, "ICU-01", 1, 2, "Available" },
                    { 7, "ICU-02", 1, 2, "Available" },
                    { 8, "CICU-01", 2, 2, "Occupied" },
                    { 9, "NICU-01", 3, 2, "Available" },
                    { 10, "ICU-01", 1, 3, "Available" },
                    { 11, "CICU-01", 2, 3, "Occupied" },
                    { 12, "VENT-01", 4, 3, "Available" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BankAppointments_BankBranchId",
                table: "BankAppointments",
                column: "BankBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_BankAppointments_BankUserId",
                table: "BankAppointments",
                column: "BankUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BankUsers_BankBranchId",
                table: "BankUsers",
                column: "BankBranchId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalBeds_BedTypeId",
                table: "HospitalBeds",
                column: "BedTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalBeds_HospitalId",
                table: "HospitalBeds",
                column: "HospitalId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalBlockedPhones_HospitalId",
                table: "HospitalBlockedPhones",
                column: "HospitalId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalReservations_BedId",
                table: "HospitalReservations",
                column: "BedId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalReservations_BedTypeId",
                table: "HospitalReservations",
                column: "BedTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalReservations_HospitalId",
                table: "HospitalReservations",
                column: "HospitalId");

            migrationBuilder.CreateIndex(
                name: "IX_HospitalUsers_HospitalId",
                table: "HospitalUsers",
                column: "HospitalId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BankAppointments");

            migrationBuilder.DropTable(
                name: "BankServices");

            migrationBuilder.DropTable(
                name: "HospitalBlockedPhones");

            migrationBuilder.DropTable(
                name: "HospitalReports");

            migrationBuilder.DropTable(
                name: "HospitalReservations");

            migrationBuilder.DropTable(
                name: "HospitalUsers");

            migrationBuilder.DropTable(
                name: "BankUsers");

            migrationBuilder.DropTable(
                name: "HospitalBeds");

            migrationBuilder.DropTable(
                name: "BankBranches");

            migrationBuilder.DropTable(
                name: "HospitalBedTypes");

            migrationBuilder.DropTable(
                name: "Hospitals");
        }
    }
}

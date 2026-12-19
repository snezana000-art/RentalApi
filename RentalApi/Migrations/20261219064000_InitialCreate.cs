using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RentalApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Organization = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Equipment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PricePerDay = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Deposit = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Equipment_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Rentals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NeedsSetup = table.Column<bool>(type: "bit", nullable: false),
                    SetupPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    EquipmentId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rentals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rentals_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Rentals_Equipment_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Электро-, акустические и бас-гитары", "Гитары и басы" },
                    { 2, "Синтезаторы и цифровые пианино", "Клавишные" },
                    { 3, "Ударные установки и перкуссия", "Ударные" },
                    { 4, "Акустические системы, микшерные пульты, усилители", "Звуковое оборудование" },
                    { 5, "Микрофоны, стойки, студийное оборудование", "Микрофоны и студия" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Email", "FullName", "Organization", "Phone" },
                values: new object[,]
                {
                    { 1, "ivanov@example.com", "Иванов Иван Иванович", "Ивент-агентство «Праздник»", "+79001112233" },
                    { 2, "petrova@example.com", "Петрова Анна Сергеевна", "Киностудия «Кадр»", "+79002223344" },
                    { 3, "sidorov@example.com", "Сидоров Пётр Алексеевич", "Ресторан «Лофт»", "+79003334455" },
                    { 4, "kuznetsova@example.com", "Кузнецова Мария Олеговна", null, "+79004445566" },
                    { 5, "smirnov@example.com", "Смирнов Дмитрий Павлович", "Подкаст-студия «Эфир»", "+79005556677" }
                });

            migrationBuilder.InsertData(
                table: "Equipment",
                columns: new[] { "Id", "Brand", "CategoryId", "Deposit", "Description", "IsAvailable", "Name", "PricePerDay" },
                values: new object[,]
                {
                    { 1, "Fender", 1, 30000m, "Американская серия, в комплекте чехол и кабель", true, "Электрогитара Stratocaster", 1200m },
                    { 2, "Yamaha", 2, 40000m, "88 клавиш, стойка и педаль", true, "Цифровое пианино P-125", 1500m },
                    { 3, "Pearl", 3, 50000m, "5 барабанов, тарелки и стойки", true, "Ударная установка Export", 2000m },
                    { 4, "JBL", 4, 45000m, "EON615, 1000 Вт, со стойками", false, "Активная акустическая система (пара)", 2500m },
                    { 5, "Shure", 5, 25000m, "Динамический, с микрофонной стойкой", false, "Студийный микрофон SM7B", 800m }
                });

            migrationBuilder.InsertData(
                table: "Rentals",
                columns: new[] { "Id", "CustomerId", "EndDate", "EquipmentId", "NeedsSetup", "Purpose", "SetupPrice", "StartDate", "Status", "TotalPrice" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), 1, false, "Event", 0m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Completed", 2400m },
                    { 2, 2, new DateTime(2026, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), 2, true, "Filming", 1000m, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Completed", 2500m },
                    { 3, 3, new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Utc), 4, true, "Event", 2000m, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Active", 9500m },
                    { 4, 4, new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Utc), 3, false, "Rehearsal", 0m, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Cancelled", 4000m },
                    { 5, 5, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc), 5, true, "Filming", 500m, new DateTime(2026, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), "Active", 2900m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Email",
                table: "Customers",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_CategoryId",
                table: "Equipment",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Rentals_CustomerId",
                table: "Rentals",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Rentals_EquipmentId",
                table: "Rentals",
                column: "EquipmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rentals");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Equipment");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}

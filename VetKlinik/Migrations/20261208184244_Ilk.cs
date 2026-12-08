using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VetKlinik.Migrations
{
    /// <inheritdoc />
    public partial class Ilk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hizmetler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", nullable: false),
                    SureDakika = table.Column<int>(type: "INTEGER", nullable: false),
                    Ucret = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hizmetler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KlinikCalismaSaatleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Gun = table.Column<int>(type: "INTEGER", nullable: false),
                    Acilis = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    Kapanis = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    KapaliMi = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KlinikCalismaSaatleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    AdSoyad = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Rol = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UzmanlikAlanlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UzmanlikAlanlari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EvcilHayvanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SahipId = table.Column<string>(type: "TEXT", nullable: false),
                    Ad = table.Column<string>(type: "TEXT", nullable: false),
                    Tur = table.Column<int>(type: "INTEGER", nullable: false),
                    Irk = table.Column<string>(type: "TEXT", nullable: true),
                    DogumTarihi = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Kilo = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvcilHayvanlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvcilHayvanlar_Kullanicilar_SahipId",
                        column: x => x.SahipId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Veterinerler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KullaniciId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Veterinerler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Veterinerler_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AsiKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EvcilHayvanId = table.Column<int>(type: "INTEGER", nullable: false),
                    AsiAdi = table.Column<string>(type: "TEXT", nullable: false),
                    YapildigiTarih = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    SonrakiDozTarihi = table.Column<DateOnly>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsiKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsiKayitlari_EvcilHayvanlar_EvcilHayvanId",
                        column: x => x.EvcilHayvanId,
                        principalTable: "EvcilHayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HizmetVeteriner",
                columns: table => new
                {
                    HizmetlerId = table.Column<int>(type: "INTEGER", nullable: false),
                    VeterinerlerId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HizmetVeteriner", x => new { x.HizmetlerId, x.VeterinerlerId });
                    table.ForeignKey(
                        name: "FK_HizmetVeteriner_Hizmetler_HizmetlerId",
                        column: x => x.HizmetlerId,
                        principalTable: "Hizmetler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HizmetVeteriner_Veterinerler_VeterinerlerId",
                        column: x => x.VeterinerlerId,
                        principalTable: "Veterinerler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MusaitlikSaatleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VeterinerId = table.Column<int>(type: "INTEGER", nullable: false),
                    Gun = table.Column<int>(type: "INTEGER", nullable: false),
                    Baslangic = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    Bitis = table.Column<TimeOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusaitlikSaatleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MusaitlikSaatleri_Veterinerler_VeterinerId",
                        column: x => x.VeterinerId,
                        principalTable: "Veterinerler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Randevular",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EvcilHayvanId = table.Column<int>(type: "INTEGER", nullable: false),
                    VeterinerId = table.Column<int>(type: "INTEGER", nullable: false),
                    HizmetId = table.Column<int>(type: "INTEGER", nullable: false),
                    Baslangic = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SureDakika = table.Column<int>(type: "INTEGER", nullable: false),
                    Ucret = table.Column<decimal>(type: "TEXT", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Randevular", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Randevular_EvcilHayvanlar_EvcilHayvanId",
                        column: x => x.EvcilHayvanId,
                        principalTable: "EvcilHayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Hizmetler_HizmetId",
                        column: x => x.HizmetId,
                        principalTable: "Hizmetler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Veterinerler_VeterinerId",
                        column: x => x.VeterinerId,
                        principalTable: "Veterinerler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UzmanlikAlaniVeteriner",
                columns: table => new
                {
                    UzmanlikAlanlariId = table.Column<int>(type: "INTEGER", nullable: false),
                    VeterinerlerId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UzmanlikAlaniVeteriner", x => new { x.UzmanlikAlanlariId, x.VeterinerlerId });
                    table.ForeignKey(
                        name: "FK_UzmanlikAlaniVeteriner_UzmanlikAlanlari_UzmanlikAlanlariId",
                        column: x => x.UzmanlikAlanlariId,
                        principalTable: "UzmanlikAlanlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UzmanlikAlaniVeteriner_Veterinerler_VeterinerlerId",
                        column: x => x.VeterinerlerId,
                        principalTable: "Veterinerler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MuayeneNotlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RandevuId = table.Column<int>(type: "INTEGER", nullable: false),
                    Teshis = table.Column<string>(type: "TEXT", nullable: false),
                    Tedavi = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuayeneNotlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MuayeneNotlari_Randevular_RandevuId",
                        column: x => x.RandevuId,
                        principalTable: "Randevular",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Hizmetler",
                columns: new[] { "Id", "Ad", "SureDakika", "Ucret" },
                values: new object[,]
                {
                    { 1, "Genel muayene", 30, 500m },
                    { 2, "Aşı uygulaması", 15, 350m },
                    { 3, "Kısırlaştırma", 90, 3000m },
                    { 4, "Diş temizliği", 60, 1500m },
                    { 5, "Tıraş ve bakım", 45, 800m },
                    { 6, "Deri muayenesi", 30, 650m }
                });

            migrationBuilder.InsertData(
                table: "KlinikCalismaSaatleri",
                columns: new[] { "Id", "Acilis", "Gun", "KapaliMi", "Kapanis" },
                values: new object[,]
                {
                    { 1, new TimeOnly(9, 0, 0), 0, true, new TimeOnly(18, 0, 0) },
                    { 2, new TimeOnly(9, 0, 0), 1, false, new TimeOnly(18, 0, 0) },
                    { 3, new TimeOnly(9, 0, 0), 2, false, new TimeOnly(18, 0, 0) },
                    { 4, new TimeOnly(9, 0, 0), 3, false, new TimeOnly(18, 0, 0) },
                    { 5, new TimeOnly(9, 0, 0), 4, false, new TimeOnly(18, 0, 0) },
                    { 6, new TimeOnly(9, 0, 0), 5, false, new TimeOnly(18, 0, 0) },
                    { 7, new TimeOnly(10, 0, 0), 6, false, new TimeOnly(14, 0, 0) }
                });

            migrationBuilder.InsertData(
                table: "Kullanicilar",
                columns: new[] { "Id", "AdSoyad", "Email", "Rol" },
                values: new object[,]
                {
                    { "admin", "Klinik Yöneticisi", "G231210552@sakarya.edu.tr", "Admin" },
                    { "uye-ali", "Ali Yılmaz", "ali@ornek.com", "Uye" },
                    { "uye-elif", "Elif Şahin", "elif@ornek.com", "Uye" },
                    { "vet-ayse", "Ayşe Kaya", "ayse.kaya@vetklinik.com", "Veteriner" },
                    { "vet-mehmet", "Mehmet Demir", "mehmet.demir@vetklinik.com", "Veteriner" },
                    { "vet-zeynep", "Zeynep Arslan", "zeynep.arslan@vetklinik.com", "Veteriner" }
                });

            migrationBuilder.InsertData(
                table: "UzmanlikAlanlari",
                columns: new[] { "Id", "Ad" },
                values: new object[,]
                {
                    { 1, "Küçük hayvan" },
                    { 2, "Egzotik hayvan" },
                    { 3, "Cerrahi" },
                    { 4, "Dermatoloji" }
                });

            migrationBuilder.InsertData(
                table: "EvcilHayvanlar",
                columns: new[] { "Id", "Ad", "DogumTarihi", "Irk", "Kilo", "SahipId", "Tur" },
                values: new object[,]
                {
                    { 1, "Pamuk", new DateOnly(2021, 4, 12), "Van kedisi", 4.2m, "uye-ali", 1 },
                    { 2, "Karabaş", new DateOnly(2019, 8, 1), "Kangal", 38.5m, "uye-ali", 2 },
                    { 3, "Limon", new DateOnly(2023, 2, 20), "Muhabbet kuşu", 0.04m, "uye-elif", 3 }
                });

            migrationBuilder.InsertData(
                table: "Veterinerler",
                columns: new[] { "Id", "KullaniciId" },
                values: new object[,]
                {
                    { 1, "vet-ayse" },
                    { 2, "vet-mehmet" },
                    { 3, "vet-zeynep" }
                });

            migrationBuilder.InsertData(
                table: "AsiKayitlari",
                columns: new[] { "Id", "AsiAdi", "EvcilHayvanId", "SonrakiDozTarihi", "YapildigiTarih" },
                values: new object[,]
                {
                    { 1, "Karma aşı (FVRCP)", 1, new DateOnly(2027, 1, 20), new DateOnly(2026, 1, 20) },
                    { 2, "Kuduz", 1, new DateOnly(2027, 5, 20), new DateOnly(2026, 5, 20) },
                    { 3, "Kuduz", 2, new DateOnly(2027, 11, 10), new DateOnly(2026, 11, 10) },
                    { 4, "Karma aşı (DHPPi)", 2, new DateOnly(2026, 11, 5), new DateOnly(2025, 11, 5) },
                    { 5, "Polyomavirüs", 3, null, new DateOnly(2026, 10, 10) }
                });

            migrationBuilder.InsertData(
                table: "HizmetVeteriner",
                columns: new[] { "HizmetlerId", "VeterinerlerId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 1, 3 },
                    { 2, 1 },
                    { 2, 2 },
                    { 2, 3 },
                    { 3, 2 },
                    { 4, 2 },
                    { 5, 3 },
                    { 6, 1 }
                });

            migrationBuilder.InsertData(
                table: "MusaitlikSaatleri",
                columns: new[] { "Id", "Baslangic", "Bitis", "Gun", "VeterinerId" },
                values: new object[,]
                {
                    { 1, new TimeOnly(9, 0, 0), new TimeOnly(17, 0, 0), 1, 1 },
                    { 2, new TimeOnly(9, 0, 0), new TimeOnly(17, 0, 0), 3, 1 },
                    { 3, new TimeOnly(9, 0, 0), new TimeOnly(17, 0, 0), 5, 1 },
                    { 4, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 2, 2 },
                    { 5, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 4, 2 },
                    { 6, new TimeOnly(10, 0, 0), new TimeOnly(14, 0, 0), 6, 2 },
                    { 7, new TimeOnly(13, 0, 0), new TimeOnly(18, 0, 0), 1, 3 },
                    { 8, new TimeOnly(13, 0, 0), new TimeOnly(18, 0, 0), 2, 3 },
                    { 9, new TimeOnly(13, 0, 0), new TimeOnly(18, 0, 0), 3, 3 },
                    { 10, new TimeOnly(13, 0, 0), new TimeOnly(18, 0, 0), 4, 3 },
                    { 11, new TimeOnly(13, 0, 0), new TimeOnly(18, 0, 0), 5, 3 }
                });

            migrationBuilder.InsertData(
                table: "Randevular",
                columns: new[] { "Id", "Baslangic", "Durum", "EvcilHayvanId", "HizmetId", "SureDakika", "Ucret", "VeterinerId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 23, 9, 30, 0, 0, DateTimeKind.Unspecified), 4, 1, 2, 15, 350m, 1 },
                    { 2, new DateTime(2027, 1, 11, 10, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, 1, 30, 500m, 1 },
                    { 3, new DateTime(2027, 1, 12, 14, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, 4, 60, 1500m, 2 },
                    { 4, new DateTime(2027, 1, 13, 15, 0, 0, 0, DateTimeKind.Unspecified), 1, 3, 1, 30, 500m, 3 }
                });

            migrationBuilder.InsertData(
                table: "UzmanlikAlaniVeteriner",
                columns: new[] { "UzmanlikAlanlariId", "VeterinerlerId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 2, 3 },
                    { 3, 2 },
                    { 4, 1 }
                });

            migrationBuilder.InsertData(
                table: "MuayeneNotlari",
                columns: new[] { "Id", "RandevuId", "Tedavi", "Teshis" },
                values: new object[] { 1, 1, "Karma aşının ikinci dozu uygulandı.", "Genel durumu iyi." });

            migrationBuilder.CreateIndex(
                name: "IX_AsiKayitlari_EvcilHayvanId",
                table: "AsiKayitlari",
                column: "EvcilHayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_EvcilHayvanlar_SahipId",
                table: "EvcilHayvanlar",
                column: "SahipId");

            migrationBuilder.CreateIndex(
                name: "IX_HizmetVeteriner_VeterinerlerId",
                table: "HizmetVeteriner",
                column: "VeterinerlerId");

            migrationBuilder.CreateIndex(
                name: "IX_MuayeneNotlari_RandevuId",
                table: "MuayeneNotlari",
                column: "RandevuId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MusaitlikSaatleri_VeterinerId",
                table: "MusaitlikSaatleri",
                column: "VeterinerId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_EvcilHayvanId",
                table: "Randevular",
                column: "EvcilHayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_HizmetId",
                table: "Randevular",
                column: "HizmetId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_VeterinerId",
                table: "Randevular",
                column: "VeterinerId");

            migrationBuilder.CreateIndex(
                name: "IX_UzmanlikAlaniVeteriner_VeterinerlerId",
                table: "UzmanlikAlaniVeteriner",
                column: "VeterinerlerId");

            migrationBuilder.CreateIndex(
                name: "IX_Veterinerler_KullaniciId",
                table: "Veterinerler",
                column: "KullaniciId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsiKayitlari");

            migrationBuilder.DropTable(
                name: "HizmetVeteriner");

            migrationBuilder.DropTable(
                name: "KlinikCalismaSaatleri");

            migrationBuilder.DropTable(
                name: "MuayeneNotlari");

            migrationBuilder.DropTable(
                name: "MusaitlikSaatleri");

            migrationBuilder.DropTable(
                name: "UzmanlikAlaniVeteriner");

            migrationBuilder.DropTable(
                name: "Randevular");

            migrationBuilder.DropTable(
                name: "UzmanlikAlanlari");

            migrationBuilder.DropTable(
                name: "EvcilHayvanlar");

            migrationBuilder.DropTable(
                name: "Hizmetler");

            migrationBuilder.DropTable(
                name: "Veterinerler");

            migrationBuilder.DropTable(
                name: "Kullanicilar");
        }
    }
}

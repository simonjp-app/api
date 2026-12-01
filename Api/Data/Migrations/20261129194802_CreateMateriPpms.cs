using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261129194802_CreateMateriPpms : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "materi_ppms",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                uuid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                nomor_surat = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                nama_pemateri = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                materi_pengembangan = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                tanggal_pelaksanaan = table.Column<DateOnly>(type: "date", nullable: false),
                link_materi = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                link_dokumentasi = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_materi_ppms", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_materi_ppms_uuid",
            table: "materi_ppms",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "materi_ppms");
    }
}

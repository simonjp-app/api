using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261129194710_CreateBelajarMandiris : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "belajar_mandiris",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                uuid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                pegawai_id = table.Column<long>(type: "bigint", nullable: false),
                materi_pengembangan = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                tanggal_pelaksanaan = table.Column<DateOnly>(type: "date", nullable: false),
                jumlah_jam = table.Column<int>(type: "integer", nullable: false),
                filename = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_belajar_mandiris", x => x.id);
                table.CheckConstraint("belajar_mandiris_jumlah_jam_check", "jumlah_jam >= 1");
                table.ForeignKey(
                    name: "FK_belajar_mandiris_pegawais_pegawai_id",
                    column: x => x.pegawai_id,
                    principalTable: "pegawais",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_belajar_mandiris_pegawai_id",
            table: "belajar_mandiris",
            column: "pegawai_id");

        migrationBuilder.CreateIndex(
            name: "IX_belajar_mandiris_uuid",
            table: "belajar_mandiris",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "belajar_mandiris");
    }
}

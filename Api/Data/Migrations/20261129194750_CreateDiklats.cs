using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261129194750_CreateDiklats : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "diklats",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                uuid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                pegawai_id = table.Column<long>(type: "bigint", nullable: false),
                jenis_pelatihan_id = table.Column<long>(type: "bigint", nullable: false),
                nomor_surat = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                materi_pengembangan = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                dari_tanggal_pelaksanaan = table.Column<DateOnly>(type: "date", nullable: false),
                sampai_tanggal_pelaksanaan = table.Column<DateOnly>(type: "date", nullable: false),
                jumlah_jam_pelatihan = table.Column<int>(type: "integer", nullable: false),
                filename = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_diklats", x => x.id);
                table.CheckConstraint("diklats_tanggal_check", "sampai_tanggal_pelaksanaan >= dari_tanggal_pelaksanaan");
                table.ForeignKey(
                    name: "FK_diklats_jenis_pelatihans_jenis_pelatihan_id",
                    column: x => x.jenis_pelatihan_id,
                    principalTable: "jenis_pelatihans",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_diklats_pegawais_pegawai_id",
                    column: x => x.pegawai_id,
                    principalTable: "pegawais",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_diklats_jenis_pelatihan_id",
            table: "diklats",
            column: "jenis_pelatihan_id");

        migrationBuilder.CreateIndex(
            name: "IX_diklats_pegawai_id",
            table: "diklats",
            column: "pegawai_id");

        migrationBuilder.CreateIndex(
            name: "IX_diklats_uuid",
            table: "diklats",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "diklats");
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Api.Migrations;

/// <inheritdoc />
public partial class _20261129193818_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "bidangs",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                uuid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                bidang = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_bidangs", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "jenis_pelatihans",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                uuid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                jenis_pelatihan = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_jenis_pelatihans", x => x.id);
            });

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

        migrationBuilder.CreateTable(
            name: "pangkat_golongans",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                uuid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                jenjang = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                pangkat = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                golongan = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                ruang = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_pangkat_golongans", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "pegawais",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                uuid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                nip = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                nama = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_pegawais", x => x.id);
            });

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

        migrationBuilder.CreateTable(
            name: "coachings",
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
                table.PrimaryKey("PK_coachings", x => x.id);
                table.CheckConstraint("coachings_jumlah_jam_check", "jumlah_jam >= 1");
                table.ForeignKey(
                    name: "FK_coachings_pegawais_pegawai_id",
                    column: x => x.pegawai_id,
                    principalTable: "pegawais",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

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

        migrationBuilder.CreateTable(
            name: "lcs",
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
                table.PrimaryKey("PK_lcs", x => x.id);
                table.CheckConstraint("lcs_jumlah_jam_check", "jumlah_jam >= 1");
                table.ForeignKey(
                    name: "FK_lcs_pegawais_pegawai_id",
                    column: x => x.pegawai_id,
                    principalTable: "pegawais",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "mentorings",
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
                table.PrimaryKey("PK_mentorings", x => x.id);
                table.CheckConstraint("mentorings_jumlah_jam_check", "jumlah_jam >= 1");
                table.ForeignKey(
                    name: "FK_mentorings_pegawais_pegawai_id",
                    column: x => x.pegawai_id,
                    principalTable: "pegawais",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ppms",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                uuid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                pegawai_id = table.Column<long>(type: "bigint", nullable: false),
                nomor_surat = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                materi_pengembangan = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                tanggal_pelaksanaan = table.Column<DateOnly>(type: "date", nullable: false),
                jumlah_jam_pelatihan = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ppms", x => x.id);
                table.CheckConstraint("ppms_jumlah_jam_pelatihan_check", "jumlah_jam_pelatihan >= 1");
                table.ForeignKey(
                    name: "FK_ppms_pegawais_pegawai_id",
                    column: x => x.pegawai_id,
                    principalTable: "pegawais",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "seminars",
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
                table.PrimaryKey("PK_seminars", x => x.id);
                table.CheckConstraint("seminars_jumlah_jam_check", "jumlah_jam >= 1");
                table.ForeignKey(
                    name: "FK_seminars_pegawais_pegawai_id",
                    column: x => x.pegawai_id,
                    principalTable: "pegawais",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "webinars",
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
                table.PrimaryKey("PK_webinars", x => x.id);
                table.CheckConstraint("webinars_jumlah_jam_check", "jumlah_jam >= 1");
                table.ForeignKey(
                    name: "FK_webinars_pegawais_pegawai_id",
                    column: x => x.pegawai_id,
                    principalTable: "pegawais",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "workshops",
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
                table.PrimaryKey("PK_workshops", x => x.id);
                table.CheckConstraint("workshops_jumlah_jam_check", "jumlah_jam >= 1");
                table.ForeignKey(
                    name: "FK_workshops_pegawais_pegawai_id",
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

        migrationBuilder.CreateIndex(
            name: "IX_bidangs_uuid",
            table: "bidangs",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");

        migrationBuilder.CreateIndex(
            name: "IX_coachings_pegawai_id",
            table: "coachings",
            column: "pegawai_id");

        migrationBuilder.CreateIndex(
            name: "IX_coachings_uuid",
            table: "coachings",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");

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

        migrationBuilder.CreateIndex(
            name: "IX_jenis_pelatihans_uuid",
            table: "jenis_pelatihans",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");

        migrationBuilder.CreateIndex(
            name: "IX_lcs_pegawai_id",
            table: "lcs",
            column: "pegawai_id");

        migrationBuilder.CreateIndex(
            name: "IX_lcs_uuid",
            table: "lcs",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");

        migrationBuilder.CreateIndex(
            name: "IX_materi_ppms_uuid",
            table: "materi_ppms",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");

        migrationBuilder.CreateIndex(
            name: "IX_mentorings_pegawai_id",
            table: "mentorings",
            column: "pegawai_id");

        migrationBuilder.CreateIndex(
            name: "IX_mentorings_uuid",
            table: "mentorings",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");

        migrationBuilder.CreateIndex(
            name: "IX_pangkat_golongans_uuid",
            table: "pangkat_golongans",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");

        migrationBuilder.CreateIndex(
            name: "IX_pegawais_nip",
            table: "pegawais",
            column: "nip",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_pegawais_uuid",
            table: "pegawais",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");

        migrationBuilder.CreateIndex(
            name: "IX_ppms_pegawai_id",
            table: "ppms",
            column: "pegawai_id");

        migrationBuilder.CreateIndex(
            name: "IX_ppms_uuid",
            table: "ppms",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");

        migrationBuilder.CreateIndex(
            name: "IX_seminars_pegawai_id",
            table: "seminars",
            column: "pegawai_id");

        migrationBuilder.CreateIndex(
            name: "IX_seminars_uuid",
            table: "seminars",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");

        migrationBuilder.CreateIndex(
            name: "IX_webinars_pegawai_id",
            table: "webinars",
            column: "pegawai_id");

        migrationBuilder.CreateIndex(
            name: "IX_webinars_uuid",
            table: "webinars",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");

        migrationBuilder.CreateIndex(
            name: "IX_workshops_pegawai_id",
            table: "workshops",
            column: "pegawai_id");

        migrationBuilder.CreateIndex(
            name: "IX_workshops_uuid",
            table: "workshops",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "belajar_mandiris");

        migrationBuilder.DropTable(
            name: "bidangs");

        migrationBuilder.DropTable(
            name: "coachings");

        migrationBuilder.DropTable(
            name: "diklats");

        migrationBuilder.DropTable(
            name: "lcs");

        migrationBuilder.DropTable(
            name: "materi_ppms");

        migrationBuilder.DropTable(
            name: "mentorings");

        migrationBuilder.DropTable(
            name: "pangkat_golongans");

        migrationBuilder.DropTable(
            name: "ppms");

        migrationBuilder.DropTable(
            name: "seminars");

        migrationBuilder.DropTable(
            name: "webinars");

        migrationBuilder.DropTable(
            name: "workshops");

        migrationBuilder.DropTable(
            name: "jenis_pelatihans");

        migrationBuilder.DropTable(
            name: "pegawais");
    }
}

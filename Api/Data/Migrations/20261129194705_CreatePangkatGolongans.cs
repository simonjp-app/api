using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261129194705_CreatePangkatGolongans : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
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

        migrationBuilder.CreateIndex(
            name: "IX_pangkat_golongans_uuid",
            table: "pangkat_golongans",
            column: "uuid")
            .Annotation("Npgsql:IndexMethod", "hash");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "pangkat_golongans");
    }
}

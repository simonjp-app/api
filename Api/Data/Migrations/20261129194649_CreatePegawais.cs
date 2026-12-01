using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261129194649_CreatePegawais : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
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
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "pegawais");
    }
}

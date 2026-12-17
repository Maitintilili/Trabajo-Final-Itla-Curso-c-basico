using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ProyectoFinalCsBasico.Infrastructure.Persistence;

#nullable disable

namespace ProyectoFinalCsBasico.Infrastructure.Persistence.Migrations;

public partial class ParteDReportesYAnulacion : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(name: "Anulada", table: "Ventas", type: "bit", nullable: false, defaultValue: false);
        migrationBuilder.AddColumn<DateTime>(name: "FechaAnulacion", table: "Ventas", type: "datetime2", nullable: true);
        migrationBuilder.AddColumn<bool>(name: "Anulada", table: "Facturas", type: "bit", nullable: false, defaultValue: false);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "Anulada", table: "Ventas");
        migrationBuilder.DropColumn(name: "FechaAnulacion", table: "Ventas");
        migrationBuilder.DropColumn(name: "Anulada", table: "Facturas");
    }
}

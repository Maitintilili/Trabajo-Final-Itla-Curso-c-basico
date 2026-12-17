using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoFinalCsBasico.Infrastructure.Persistence.Migrations;

public partial class NumeroFacturaUnico : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Reasigna cualquier número repetido antes de aplicar la restricción única.
        migrationBuilder.Sql("""
            ;WITH Repetidas AS
            (
                SELECT [id], ROW_NUMBER() OVER (PARTITION BY [Numero] ORDER BY [id]) AS [Fila]
                FROM [Facturas]
            ), Base AS
            (
                SELECT COALESCE(MAX([Numero]), 0) AS [Ultimo]
                FROM [Facturas]
            )
            UPDATE Factura
            SET [Numero] = Base.[Ultimo] + Repetidas.[Fila]
            FROM [Facturas] AS Factura
            INNER JOIN Repetidas ON Repetidas.[id] = Factura.[id]
            CROSS JOIN Base
            WHERE Repetidas.[Fila] > 1;
            """);

        migrationBuilder.CreateIndex(
            name: "IX_Facturas_Numero",
            table: "Facturas",
            column: "Numero",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "IX_Facturas_Numero", table: "Facturas");
    }
}

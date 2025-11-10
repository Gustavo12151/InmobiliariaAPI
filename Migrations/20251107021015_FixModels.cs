using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InmobiliariaAPI.Migrations
{
    /// <inheritdoc />
    public partial class FixModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inmuebles_Propietarios_IdPropietario",
                table: "Inmuebles");

            migrationBuilder.RenameColumn(
                name: "IdPropietario",
                table: "Propietarios",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "IdPropietario",
                table: "Inmuebles",
                newName: "PropietarioId");

            migrationBuilder.RenameColumn(
                name: "IdInmueble",
                table: "Inmuebles",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Inmuebles_IdPropietario",
                table: "Inmuebles",
                newName: "IX_Inmuebles_PropietarioId");

            migrationBuilder.UpdateData(
                table: "Propietarios",
                keyColumn: "Telefono",
                keyValue: null,
                column: "Telefono",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Propietarios",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Avatar",
                table: "Propietarios",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Dni",
                table: "Propietarios",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Inmuebles",
                keyColumn: "Uso",
                keyValue: null,
                column: "Uso",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Uso",
                table: "Inmuebles",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Inmuebles",
                keyColumn: "Tipo",
                keyValue: null,
                column: "Tipo",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "Inmuebles",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "Ambientes",
                table: "Inmuebles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Inmuebles_Propietarios_PropietarioId",
                table: "Inmuebles",
                column: "PropietarioId",
                principalTable: "Propietarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Inmuebles_Propietarios_PropietarioId",
                table: "Inmuebles");

            migrationBuilder.DropColumn(
                name: "Avatar",
                table: "Propietarios");

            migrationBuilder.DropColumn(
                name: "Dni",
                table: "Propietarios");

            migrationBuilder.DropColumn(
                name: "Ambientes",
                table: "Inmuebles");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Propietarios",
                newName: "IdPropietario");

            migrationBuilder.RenameColumn(
                name: "PropietarioId",
                table: "Inmuebles",
                newName: "IdPropietario");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Inmuebles",
                newName: "IdInmueble");

            migrationBuilder.RenameIndex(
                name: "IX_Inmuebles_PropietarioId",
                table: "Inmuebles",
                newName: "IX_Inmuebles_IdPropietario");

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Propietarios",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Uso",
                table: "Inmuebles",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "Inmuebles",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddForeignKey(
                name: "FK_Inmuebles_Propietarios_IdPropietario",
                table: "Inmuebles",
                column: "IdPropietario",
                principalTable: "Propietarios",
                principalColumn: "IdPropietario",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

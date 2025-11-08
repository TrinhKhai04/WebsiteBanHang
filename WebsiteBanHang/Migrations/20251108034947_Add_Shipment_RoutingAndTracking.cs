using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteBanHang.Migrations
{
    /// <inheritdoc />
    public partial class Add_Shipment_RoutingAndTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Shipments",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<double>(
                name: "FromLat",
                table: "Shipments",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "FromLng",
                table: "Shipments",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "RouteDistanceKm",
                table: "Shipments",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RouteEtaMin",
                table: "Shipments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ToLat",
                table: "Shipments",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ToLng",
                table: "Shipments",
                type: "float",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FromLat",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "FromLng",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "RouteDistanceKm",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "RouteEtaMin",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "ToLat",
                table: "Shipments");

            migrationBuilder.DropColumn(
                name: "ToLng",
                table: "Shipments");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Shipments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(40)",
                oldMaxLength: 40);
        }
    }
}

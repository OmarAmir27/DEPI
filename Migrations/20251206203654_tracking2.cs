using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce_Project.Migrations
{
    /// <inheritdoc />
    public partial class tracking2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrackingDetails_Orders",
                table: "TrackingDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_TrackingDetails_Orders_OrderId1",
                table: "TrackingDetails");

            migrationBuilder.DropIndex(
                name: "IX_Tracking_OrderId",
                table: "TrackingDetails");

            migrationBuilder.DropIndex(
                name: "IX_TrackingDetails_OrderId1",
                table: "TrackingDetails");

            migrationBuilder.DropColumn(
                name: "OrderId1",
                table: "TrackingDetails");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "TrackingDetails",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(80)",
                oldMaxLength: 80);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "TrackingDetails",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "(sysutcdatetime())");

            migrationBuilder.AddForeignKey(
                name: "FK_TrackingDetails_Orders_OrderId",
                table: "TrackingDetails",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "OrderId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrackingDetails_Orders_OrderId",
                table: "TrackingDetails");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "TrackingDetails",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "TrackingDetails",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "(sysutcdatetime())",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "OrderId1",
                table: "TrackingDetails",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tracking_OrderId",
                table: "TrackingDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_TrackingDetails_OrderId1",
                table: "TrackingDetails",
                column: "OrderId1",
                unique: true,
                filter: "[OrderId1] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_TrackingDetails_Orders",
                table: "TrackingDetails",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "OrderId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrackingDetails_Orders_OrderId1",
                table: "TrackingDetails",
                column: "OrderId1",
                principalTable: "Orders",
                principalColumn: "OrderId");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wkdaventures_mirror.Migrations
{
    /// <inheritdoc />
    public partial class RestrictParentDeletes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attraction_AdventurePark_park_id",
                table: "Attraction");

            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Attraction_attraction_id",
                table: "Booking");

            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Customer_customer_id",
                table: "Booking");

            migrationBuilder.CreateIndex(
                name: "IX_Booking_park_id",
                table: "Booking",
                column: "park_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attraction_AdventurePark_park_id",
                table: "Attraction",
                column: "park_id",
                principalTable: "AdventurePark",
                principalColumn: "park_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_AdventurePark_park_id",
                table: "Booking",
                column: "park_id",
                principalTable: "AdventurePark",
                principalColumn: "park_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Attraction_attraction_id",
                table: "Booking",
                column: "attraction_id",
                principalTable: "Attraction",
                principalColumn: "attraction_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Customer_customer_id",
                table: "Booking",
                column: "customer_id",
                principalTable: "Customer",
                principalColumn: "customer_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attraction_AdventurePark_park_id",
                table: "Attraction");

            migrationBuilder.DropForeignKey(
                name: "FK_Booking_AdventurePark_park_id",
                table: "Booking");

            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Attraction_attraction_id",
                table: "Booking");

            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Customer_customer_id",
                table: "Booking");

            migrationBuilder.DropIndex(
                name: "IX_Booking_park_id",
                table: "Booking");

            migrationBuilder.AddForeignKey(
                name: "FK_Attraction_AdventurePark_park_id",
                table: "Attraction",
                column: "park_id",
                principalTable: "AdventurePark",
                principalColumn: "park_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Attraction_attraction_id",
                table: "Booking",
                column: "attraction_id",
                principalTable: "Attraction",
                principalColumn: "attraction_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Customer_customer_id",
                table: "Booking",
                column: "customer_id",
                principalTable: "Customer",
                principalColumn: "customer_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

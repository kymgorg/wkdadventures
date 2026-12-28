using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wkdaventures_mirror.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerBookingsView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW [dbo].[vw_CustomerBookings]
                AS
                SELECT
                    AdventurePark.park_name,
                    AdventurePark.location,
                    Attraction.attraction_name,
                    Attraction.price,
                    Attraction.description,
                    Booking.booking_id,
                    Booking.customer_id,
                    Booking.attraction_id,
                    Booking.booking_date,
                    Booking.status,
                    Booking.created_at,
                    Booking.total_price,
                    Customer.first_name,
                    Customer.last_name,
                    Customer.email,
                    Customer.phone
                FROM Attraction
                INNER JOIN Booking
                    ON Attraction.attraction_id = Booking.attraction_id
                INNER JOIN Customer
                    ON Booking.customer_id = Customer.customer_id
                INNER JOIN AdventurePark
                    ON Attraction.park_id = AdventurePark.park_id;
            ");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DROP VIEW IF EXISTS [dbo].[vw_CustomerBookings];
            ");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wkdaventures_mirror.Migrations
{
    /// <inheritdoc />
    public partial class AddParkIdToCustomerBookingsView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql(@"
        CREATE OR ALTER VIEW [dbo].[vw_AttractionParks]
        AS
        SELECT
            Attraction.attraction_id,
            Attraction.attraction_name,
            Attraction.description AS attraction_description,
            Attraction.price,
            AdventurePark.park_id,
            AdventurePark.park_name,
            AdventurePark.location,
            AdventurePark.description AS park_description
        FROM Attraction
        INNER JOIN AdventurePark
            ON Attraction.park_id = AdventurePark.park_id;
    ");


        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
        DROP VIEW IF EXISTS [dbo].[vw_AttractionParks];
    ");

        }
    }
}

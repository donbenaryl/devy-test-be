using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace be.Migrations
{
    /// <inheritdoc />
    public partial class AddLocationsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "locations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_locations", x => x.Id);
                });

            var locations = new[]
            {
                "Auckland, NZ", "Amsterdam, NL", "Athens, GR", "Austin, US", "Barcelona, ES", "Berlin, DE", "Bangkok, TH", "Beijing, CN", "Boston, US", "Brisbane, AU",
                "Brussels, BE", "Budapest, HU", "Buenos Aires, AR", "Cairo, EG", "Cape Town, ZA", "Chicago, US", "Copenhagen, DK", "Dallas, US", "Delhi, IN", "Denver, US",
                "Dubai, AE", "Dublin, IE", "Edinburgh, GB", "Florence, IT", "Frankfurt, DE", "Geneva, CH", "Glasgow, GB", "Hamburg, DE", "Helsinki, FI", "Hong Kong, HK",
                "Houston, US", "Istanbul, TR", "Jakarta, ID", "Johannesburg, ZA", "Kuala Lumpur, MY", "Lisbon, PT", "Liverpool, GB", "London, GB", "Los Angeles, US", "Luxembourg, LU",
                "Madrid, ES", "Manchester, GB", "Manila, PH", "Melbourne, AU", "Mexico City, MX", "Miami, US", "Milan, IT", "Montreal, CA", "Moscow, RU", "Mumbai, IN",
                "Munich, DE", "Nairobi, KE", "Naples, IT", "New York, US", "Nice, FR", "Oslo, NO", "Ottawa, CA", "Paris, FR", "Perth, AU", "Philadelphia, US",
                "Prague, CZ", "Quebec City, CA", "Reykjavik, IS", "Rio de Janeiro, BR", "Rome, IT", "San Francisco, US", "Santiago, CL", "Sao Paulo, BR", "Seattle, US", "Seoul, KR",
                "Shanghai, CN", "Singapore, SG", "Stockholm, SE", "Sydney, AU", "Taipei, TW", "Tel Aviv, IL", "Tokyo, JP", "Toronto, CA", "Vancouver, CA", "Venice, IT",
                "Vienna, AT", "Warsaw, PL", "Washington, US", "Wellington, NZ", "Zurich, CH", "Abu Dhabi, AE", "Adelaide, AU", "Antwerp, BE", "Baku, AZ", "Belfast, GB",
                "Belgrade, RS", "Bratislava, SK", "Bremen, DE", "Bucharest, RO", "Calgary, CA", "Cardiff, GB", "Casablanca, MA", "Cologne, DE", "Doha, QA", "Durban, ZA"
            };

            foreach (var location in locations)
            {
                migrationBuilder.InsertData(
                    table: "locations",
                    columns: new[] { "Name" },
                    values: new object[] { location });
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "locations");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Task_Session_02_EFCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateAndAddTablesOrganizerAndOrganizerProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Organizers",
                columns: table => new
                {
                    OrganizerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VerifiedStatus = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organizers", x => x.OrganizerId);
                });

            migrationBuilder.CreateTable(
                name: "OrganizerProfile",
                columns: table => new
                {
                    OrganizerProfileId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BIO = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    WebsiteLink = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    LogoLink = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OrganizerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizerProfile", x => x.OrganizerProfileId);
                    table.ForeignKey(
                        name: "FK_OrganizerProfile_Organizers_OrganizerId",
                        column: x => x.OrganizerId,
                        principalTable: "Organizers",
                        principalColumn: "OrganizerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrganizerProfile_OrganizerId",
                table: "OrganizerProfile",
                column: "OrganizerId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrganizerProfile");

            migrationBuilder.DropTable(
                name: "Organizers");
        }
    }
}

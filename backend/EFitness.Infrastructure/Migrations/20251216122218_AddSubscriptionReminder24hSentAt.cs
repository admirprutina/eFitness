using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFitness.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSubscriptionReminder24hSentAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Reminder24hSentAt",
                table: "Subscriptions",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Reminder24hSentAt",
                table: "Subscriptions");
        }
    }
}

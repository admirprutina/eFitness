using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EFitness.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TrainingUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_TrainingPlans_TrainingPlanId",
                table: "TrainingSessions");

            migrationBuilder.DropIndex(
                name: "IX_TrainingSessions_TrainingPlanId",
                table: "TrainingSessions");

            migrationBuilder.DropColumn(
                name: "Date",
                table: "TrainingSessions");

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "TrainingSessions");

            migrationBuilder.RenameColumn(
                name: "TrainingPlanId",
                table: "TrainingSessions",
                newName: "DefaultDurationMinutes");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "TrainingSessions",
                newName: "Name");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "TrainingSessions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "TrainingPlans",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "TrainerId",
                table: "TrainingPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "TrainingPlanSessions",
                columns: table => new
                {
                    TrainingPlanSessionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrainingPlanId = table.Column<int>(type: "int", nullable: false),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    DayOrder = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingPlanSessions", x => x.TrainingPlanSessionId);
                    table.ForeignKey(
                        name: "FK_TrainingPlanSessions_TrainingPlans_TrainingPlanId",
                        column: x => x.TrainingPlanId,
                        principalTable: "TrainingPlans",
                        principalColumn: "TrainingPlanId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrainingPlanSessions_TrainingSessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "TrainingSessions",
                        principalColumn: "SessionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "TrainingSessions",
                columns: new[] { "SessionId", "DefaultDurationMinutes", "Description", "Name" },
                values: new object[,]
                {
                    { 1, 60, "Bench Press - 4x8; Incline Dumbbell Press - 3x10; Overhead Press - 4x8; Lateral Raises - 3x12; Triceps Pushdown - 3x12; Overhead Triceps Extension - 3x10", "Push" },
                    { 2, 60, "Lat Pulldown - 4x10; Barbell Row - 4x8; Seated Cable Row - 3x10; Face Pull - 3x12; Barbell Curl - 3x10; Hammer Curl - 3x12", "Pull" },
                    { 3, 75, "Barbell Squat - 4x8; Romanian Deadlift - 4x10; Leg Press - 3x12; Walking Lunges - 3x12 each leg; Leg Curl - 3x12; Standing Calf Raise - 4x15", "Legs" },
                    { 4, 65, "Bench Press - 4x8; Pull-Ups or Lat Pulldown - 4x10; Seated Dumbbell Shoulder Press - 3x10; Barbell Row - 3x8; Lateral Raises - 3x12; Cable Curl - 3x12; Triceps Pushdown - 3x12", "Upper Body" },
                    { 5, 70, "Back Squat - 4x8; Romanian Deadlift - 4x10; Bulgarian Split Squat - 3x10 each leg; Leg Extension - 3x12; Leg Curl - 3x12; Seated Calf Raise - 4x15", "Lower Body" },
                    { 6, 75, "Barbell Squat - 4x8; Bench Press - 4x8; Bent Over Row - 4x8; Romanian Deadlift - 3x10; Shoulder Press - 3x10; Plank - 3x45 sec", "Full Body" },
                    { 7, 55, "Flat Bench Press - 4x8; Incline Dumbbell Press - 4x10; Cable Fly - 3x12; Machine Chest Press - 3x10; Push-Ups - 3x15", "Chest" },
                    { 8, 60, "Deadlift - 4x6; Lat Pulldown - 4x10; Barbell Row - 4x8; Single Arm Dumbbell Row - 3x10 each side; Face Pull - 3x12; Hyperextensions - 3x15", "Back" },
                    { 9, 50, "Barbell Curl - 4x10; Hammer Curl - 3x12; Preacher Curl - 3x10; Close-Grip Bench Press - 4x8; Triceps Pushdown - 3x12; Skull Crushers - 3x10", "Arms" },
                    { 10, 50, "Seated Dumbbell Shoulder Press - 4x8; Arnold Press - 3x10; Lateral Raises - 4x12; Front Raises - 3x12; Rear Delt Fly - 3x12; Shrugs - 4x15", "Shoulders" },
                    { 11, 35, "Plank - 3x45 sec; Hanging Knee Raises - 3x15; Cable Crunch - 3x15; Russian Twists - 3x20; Leg Raises - 3x15; Mountain Climbers - 3x30 sec", "Core" },
                    { 12, 40, "Treadmill Walk - 10 min; Jogging - 15 min; Cycling - 15 min; Jump Rope - 5x1 min; Burpees - 3x12; Cool Down Walk - 5 min", "Cardio" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlans_TrainerId",
                table: "TrainingPlans",
                column: "TrainerId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlanSessions_SessionId",
                table: "TrainingPlanSessions",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingPlanSessions_TrainingPlanId",
                table: "TrainingPlanSessions",
                column: "TrainingPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingPlans_Trainers_TrainerId",
                table: "TrainingPlans",
                column: "TrainerId",
                principalTable: "Trainers",
                principalColumn: "TrainerId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrainingPlans_Trainers_TrainerId",
                table: "TrainingPlans");

            migrationBuilder.DropTable(
                name: "TrainingPlanSessions");

            migrationBuilder.DropIndex(
                name: "IX_TrainingPlans_TrainerId",
                table: "TrainingPlans");

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "SessionId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "SessionId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "SessionId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "SessionId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "SessionId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "SessionId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "SessionId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "SessionId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "SessionId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "SessionId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "SessionId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TrainingSessions",
                keyColumn: "SessionId",
                keyValue: 12);

            migrationBuilder.DropColumn(
                name: "Description",
                table: "TrainingSessions");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "TrainingPlans");

            migrationBuilder.DropColumn(
                name: "TrainerId",
                table: "TrainingPlans");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "TrainingSessions",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "DefaultDurationMinutes",
                table: "TrainingSessions",
                newName: "TrainingPlanId");

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "TrainingSessions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<TimeSpan>(
                name: "Duration",
                table: "TrainingSessions",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.CreateIndex(
                name: "IX_TrainingSessions_TrainingPlanId",
                table: "TrainingSessions",
                column: "TrainingPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_TrainingPlans_TrainingPlanId",
                table: "TrainingSessions",
                column: "TrainingPlanId",
                principalTable: "TrainingPlans",
                principalColumn: "TrainingPlanId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

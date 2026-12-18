using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddRolesAndStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey("tickets_site_id_fkey", "tickets");
            migrationBuilder.DropForeignKey("tickets_assignee_user_id_fkey", "tickets");
            migrationBuilder.DropForeignKey("tickets_created_by_user_id_fkey", "tickets");

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_roles", x => x.id));

            migrationBuilder.CreateTable(
                name: "statuses",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_statuses", x => x.id));

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "code", "name" },
                values: new object[,]
                {
                    { 1, "Admin", "Администратор" },
                    { 2, "Teacher", "Преподаватель" },
                    { 3, "Operator", "Оператор" }
                });

            migrationBuilder.InsertData(
                table: "statuses",
                columns: new[] { "id", "code", "name" },
                values: new object[,]
                {
                    { 1, "New", "Новая" },
                    { 2, "InProgress", "В работе" },
                    { 3, "Closed", "Закрыта" },
                    { 4, "Cancelled", "Отменена" }
                });

            migrationBuilder.AddColumn<int>(
                name: "role_id", table: "users",
                type: "integer", nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "status_id", table: "tickets",
                type: "integer", nullable: true);

            migrationBuilder.Sql(
                "UPDATE users SET role_id = 3 WHERE role_id IS NULL;");

            migrationBuilder.Sql("""
                UPDATE tickets AS t
                SET status_id = s.id
                FROM statuses AS s
                WHERE s.code = t.status;
                """);

            migrationBuilder.Sql("""
                UPDATE tickets
                SET status_id = 1
                WHERE status_id IS NULL;
                """);

            migrationBuilder.AlterColumn<int>(
                name: "role_id", table: "users",
                type: "integer", nullable: false,
                oldClrType: typeof(int), oldType: "integer", oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "status_id", table: "tickets",
                type: "integer", nullable: false,
                oldClrType: typeof(int), oldType: "integer", oldNullable: true);

            migrationBuilder.DropIndex("tickets_status_idx", "tickets");
            migrationBuilder.DropCheckConstraint("tickets_status_check", "tickets");
            migrationBuilder.DropColumn("status", "tickets");

            migrationBuilder.CreateIndex("IX_users_role_id", "users", "role_id");
            migrationBuilder.CreateIndex("tickets_status_id_idx", "tickets", "status_id");
            migrationBuilder.CreateIndex("IX_roles_code", "roles", "code", unique: true);
            migrationBuilder.CreateIndex("IX_statuses_code", "statuses", "code", unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_users_roles_role_id", table: "users",
                column: "role_id", principalTable: "roles",
                principalColumn: "id", onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tickets_statuses_status_id", table: "tickets",
                column: "status_id", principalTable: "statuses",
                principalColumn: "id", onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tickets_sites_site_id", table: "tickets",
                column: "site_id", principalTable: "sites",
                principalColumn: "id", onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tickets_users_assignee_user_id", table: "tickets",
                column: "assignee_user_id", principalTable: "users",
                principalColumn: "id", onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tickets_users_created_by_user_id", table: "tickets",
                column: "created_by_user_id", principalTable: "users",
                principalColumn: "id", onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tickets_sites_site_id",
                table: "tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_tickets_statuses_status_id",
                table: "tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_tickets_users_assignee_user_id",
                table: "tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_tickets_users_created_by_user_id",
                table: "tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_users_roles_role_id",
                table: "users");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "statuses");

            migrationBuilder.DropIndex(
                name: "IX_users_role_id",
                table: "users");

            migrationBuilder.DropIndex(
                name: "tickets_status_id_idx",
                table: "tickets");

            migrationBuilder.DropColumn(
                name: "role_id",
                table: "users");

            migrationBuilder.DropColumn(
                name: "status_id",
                table: "tickets");

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "tickets",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "New");

            migrationBuilder.CreateIndex(
                name: "tickets_status_idx",
                table: "tickets",
                column: "status");

            migrationBuilder.AddCheckConstraint(
                name: "tickets_status_check",
                table: "tickets",
                sql: "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");

            migrationBuilder.AddForeignKey(
                name: "FK_tickets_sites_site_id",
                table: "tickets",
                column: "site_id",
                principalTable: "sites",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tickets_users_assignee_user_id",
                table: "tickets",
                column: "assignee_user_id",
                principalTable: "users",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_tickets_users_created_by_user_id",
                table: "tickets",
                column: "created_by_user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

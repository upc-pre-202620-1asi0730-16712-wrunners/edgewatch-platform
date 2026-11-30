using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class AddBillingNotificationsFieldReturnsAndControllerTags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "occurrences_in_period",
                table: "fault_cases",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "recurrence_period_days",
                table: "fault_cases",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "recurring",
                table: "fault_cases",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "alerts",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    organization_id = table.Column<int>(type: "int", nullable: false),
                    type = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    severity = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    target_role = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false),
                    title = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false),
                    message = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    source_type = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    source_id = table.Column<int>(type: "int", nullable: false),
                    reference = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                    status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    email_delivery = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    generated_at = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    attended_by_user_id = table.Column<int>(type: "int", nullable: true),
                    attended_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_alerts", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "controller_tags",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    controller_id = table.Column<int>(type: "int", nullable: false),
                    tag_name = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                    data_type = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    description = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    role = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    proposed_subsystem_type = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    subsystem_id = table.Column<int>(type: "int", nullable: true),
                    parameter = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: true),
                    mapping_status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    confirmed_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_controller_tags", x => x.id);
                    table.ForeignKey(
                        name: "f_k_controller_tags_controllers_controller_id",
                        column: x => x.controller_id,
                        principalTable: "controllers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "field_returns",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    component_id = table.Column<int>(type: "int", nullable: false),
                    customer_id = table.Column<int>(type: "int", nullable: false),
                    supplier_organization_id = table.Column<int>(type: "int", nullable: false),
                    origin_recuperation_id = table.Column<int>(type: "int", nullable: false),
                    registered_by_user_id = table.Column<int>(type: "int", nullable: false),
                    registered_by_organization_id = table.Column<int>(type: "int", nullable: false),
                    hourmeter_at_delivery = table.Column<int>(type: "int", nullable: false),
                    hourmeter_at_return = table.Column<int>(type: "int", nullable: false),
                    returned_at = table.Column<DateTime>(type: "date", nullable: false),
                    reason = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: false),
                    pcr_target_hours = table.Column<int>(type: "int", nullable: false),
                    service_life_hours = table.Column<int>(type: "int", nullable: false),
                    outcome = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_field_returns", x => x.id);
                    table.ForeignKey(
                        name: "f_k_field_returns_components_component_id",
                        column: x => x.component_id,
                        principalTable: "components",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "newsletter_subscriptions",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    email = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: false),
                    source = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false),
                    status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    subscribed_at = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    mailchimp_member_id = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_newsletter_subscriptions", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "notification_preferences",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    organization_id = table.Column<int>(type: "int", nullable: false),
                    in_app_enabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    email_enabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    minimum_email_severity = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    parameter_deviations = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    critical_faults = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    recurring_patterns = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    premature_failures = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_notification_preferences", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "plans",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false),
                    plan_type = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    monthly_price_amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    monthly_price_currency = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false),
                    max_monitored_systems = table.Column<int>(type: "int", nullable: false),
                    max_tracked_components = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_plans", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "field_return_origin_sessions",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    session_id = table.Column<int>(type: "int", nullable: false),
                    field_return_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_field_return_origin_sessions", x => x.id);
                    table.ForeignKey(
                        name: "f_k_field_return_origin_sessions_field_returns_field_return_id",
                        column: x => x.field_return_id,
                        principalTable: "field_returns",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "subscriptions",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    organization_id = table.Column<int>(type: "int", nullable: false),
                    plan_id = table.Column<int>(type: "int", nullable: false),
                    start_date = table.Column<DateTime>(type: "date", nullable: false),
                    end_date = table.Column<DateTime>(type: "date", nullable: false),
                    status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_subscriptions", x => x.id);
                    table.ForeignKey(
                        name: "f_k_subscriptions_plans_plan_id",
                        column: x => x.plan_id,
                        principalTable: "plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "i_x_fault_cases_hvof_system_id_parameter_band_epoch_millis",
                table: "fault_cases",
                columns: new[] { "hvof_system_id", "parameter", "band", "epoch_millis" });

            migrationBuilder.CreateIndex(
                name: "i_x_alerts_organization_id_status",
                table: "alerts",
                columns: new[] { "organization_id", "status" });

            migrationBuilder.CreateIndex(
                name: "i_x_alerts_source_type_source_id_reference_generated_at",
                table: "alerts",
                columns: new[] { "source_type", "source_id", "reference", "generated_at" });

            migrationBuilder.CreateIndex(
                name: "i_x_controller_tags_controller_id_tag_name",
                table: "controller_tags",
                columns: new[] { "controller_id", "tag_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "i_x_field_return_origin_sessions_field_return_id",
                table: "field_return_origin_sessions",
                column: "field_return_id");

            migrationBuilder.CreateIndex(
                name: "i_x_field_returns_component_id_returned_at",
                table: "field_returns",
                columns: new[] { "component_id", "returned_at" });

            migrationBuilder.CreateIndex(
                name: "i_x_field_returns_supplier_organization_id_returned_at",
                table: "field_returns",
                columns: new[] { "supplier_organization_id", "returned_at" });

            migrationBuilder.CreateIndex(
                name: "i_x_newsletter_subscriptions_email",
                table: "newsletter_subscriptions",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "i_x_notification_preferences_user_id",
                table: "notification_preferences",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "i_x_plans_name",
                table: "plans",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "i_x_subscriptions_organization_id_status",
                table: "subscriptions",
                columns: new[] { "organization_id", "status" });

            migrationBuilder.CreateIndex(
                name: "i_x_subscriptions_plan_id",
                table: "subscriptions",
                column: "plan_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "alerts");

            migrationBuilder.DropTable(
                name: "controller_tags");

            migrationBuilder.DropTable(
                name: "field_return_origin_sessions");

            migrationBuilder.DropTable(
                name: "newsletter_subscriptions");

            migrationBuilder.DropTable(
                name: "notification_preferences");

            migrationBuilder.DropTable(
                name: "subscriptions");

            migrationBuilder.DropTable(
                name: "field_returns");

            migrationBuilder.DropTable(
                name: "plans");

            migrationBuilder.DropIndex(
                name: "i_x_fault_cases_hvof_system_id_parameter_band_epoch_millis",
                table: "fault_cases");

            migrationBuilder.DropColumn(
                name: "occurrences_in_period",
                table: "fault_cases");

            migrationBuilder.DropColumn(
                name: "recurrence_period_days",
                table: "fault_cases");

            migrationBuilder.DropColumn(
                name: "recurring",
                table: "fault_cases");
        }
    }
}

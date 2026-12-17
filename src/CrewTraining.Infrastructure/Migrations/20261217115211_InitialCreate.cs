using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrewTraining.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "department_types",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_department_types", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "enrollment_statuses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_enrollment_statuses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "module_categories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    parent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    icon = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_module_categories", x => x.id);
                    table.ForeignKey(
                        name: "FK_module_categories_module_categories_parent_id",
                        column: x => x.parent_id,
                        principalTable: "module_categories",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "prompts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    system_prompt = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prompts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "scenario_templates",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    scenario_context = table.Column<string>(type: "jsonb", nullable: false),
                    variation_parameters = table.Column<string>(type: "jsonb", nullable: false),
                    system_prompt = table.Column<string>(type: "text", nullable: false),
                    ai_temperature = table.Column<double>(type: "double precision", nullable: false),
                    ai_top_p = table.Column<double>(type: "double precision", nullable: false),
                    ai_frequency_penalty = table.Column<double>(type: "double precision", nullable: false),
                    ai_presence_penalty = table.Column<double>(type: "double precision", nullable: false),
                    difficulty_level = table.Column<short>(type: "smallint", nullable: false),
                    estimated_time = table.Column<int>(type: "integer", nullable: true),
                    passing_score = table.Column<short>(type: "smallint", nullable: false),
                    required_modules = table.Column<Guid[]>(type: "uuid[]", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_scenario_templates", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "schedule_statuses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_schedule_statuses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "training_rules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    content = table.Column<string>(type: "text", nullable: false),
                    category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_training_rules", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "training_topics",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    difficulty_level = table.Column<short>(type: "smallint", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    prompt = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_training_topics", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "departments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    department_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_departments", x => x.id);
                    table.ForeignKey(
                        name: "FK_departments_department_types_department_type_id",
                        column: x => x.department_type_id,
                        principalTable: "department_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    login = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    last_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    middle_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    instructor_id = table.Column<Guid>(type: "uuid", nullable: true),
                    years_of_experience = table.Column<int>(type: "integer", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    last_training_date = table.Column<DateTime>(type: "date", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                    table.ForeignKey(
                        name: "FK_users_departments_department_id",
                        column: x => x.department_id,
                        principalTable: "departments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_users_roles_role_id",
                        column: x => x.role_id,
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_users_users_instructor_id",
                        column: x => x.instructor_id,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "speech_modules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    situation_description = table.Column<string>(type: "text", nullable: false),
                    passenger_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    example_dialogue = table.Column<string>(type: "jsonb", nullable: false),
                    communication_techniques = table.Column<string>(type: "jsonb", nullable: false),
                    prohibited_phrases = table.Column<string>(type: "jsonb", nullable: false),
                    mandatory_elements = table.Column<string>(type: "jsonb", nullable: false),
                    difficulty_level = table.Column<short>(type: "smallint", nullable: false),
                    duration_minutes = table.Column<int>(type: "integer", nullable: true),
                    language = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    tags = table.Column<string[]>(type: "text[]", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_speech_modules", x => x.id);
                    table.ForeignKey(
                        name: "FK_speech_modules_module_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "module_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_speech_modules_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "technical_lessons",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    content = table.Column<string>(type: "text", nullable: true),
                    duration_minutes = table.Column<int>(type: "integer", nullable: true),
                    passing_score = table.Column<short>(type: "smallint", nullable: false),
                    max_attempts = table.Column<short>(type: "smallint", nullable: false),
                    target_department_ids = table.Column<Guid[]>(type: "uuid[]", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_technical_lessons", x => x.id);
                    table.ForeignKey(
                        name: "FK_technical_lessons_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "training_sessions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scenario_template_id = table.Column<Guid>(type: "uuid", nullable: true),
                    topic_id = table.Column<Guid>(type: "uuid", nullable: true),
                    generated_situation = table.Column<string>(type: "jsonb", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    current_step = table.Column<int>(type: "integer", nullable: false),
                    total_steps = table.Column<int>(type: "integer", nullable: true),
                    score = table.Column<short>(type: "smallint", nullable: true),
                    max_score = table.Column<short>(type: "smallint", nullable: false),
                    completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ai_model_used = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ai_tokens_used = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_training_sessions", x => x.id);
                    table.ForeignKey(
                        name: "FK_training_sessions_scenario_templates_scenario_template_id",
                        column: x => x.scenario_template_id,
                        principalTable: "scenario_templates",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_training_sessions_training_topics_topic_id",
                        column: x => x.topic_id,
                        principalTable: "training_topics",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_training_sessions_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "lesson_periods",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    lesson_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_start = table.Column<DateOnly>(type: "date", nullable: false),
                    period_end = table.Column<DateOnly>(type: "date", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lesson_periods", x => x.id);
                    table.ForeignKey(
                        name: "FK_lesson_periods_technical_lessons_lesson_id",
                        column: x => x.lesson_id,
                        principalTable: "technical_lessons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "lesson_questions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    lesson_id = table.Column<Guid>(type: "uuid", nullable: false),
                    question = table.Column<string>(type: "text", nullable: false),
                    question_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    order_index = table.Column<int>(type: "integer", nullable: false),
                    points = table.Column<short>(type: "smallint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lesson_questions", x => x.id);
                    table.ForeignKey(
                        name: "FK_lesson_questions_technical_lessons_lesson_id",
                        column: x => x.lesson_id,
                        principalTable: "technical_lessons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "lesson_schedules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    lesson_id = table.Column<Guid>(type: "uuid", nullable: false),
                    instructor_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scheduled_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    location = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    max_participants = table.Column<int>(type: "integer", nullable: true),
                    status_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lesson_schedules", x => x.id);
                    table.ForeignKey(
                        name: "FK_lesson_schedules_schedule_statuses_status_id",
                        column: x => x.status_id,
                        principalTable: "schedule_statuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lesson_schedules_technical_lessons_lesson_id",
                        column: x => x.lesson_id,
                        principalTable: "technical_lessons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lesson_schedules_users_instructor_id",
                        column: x => x.instructor_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "session_messages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    content = table.Column<string>(type: "text", nullable: false),
                    audio_url = table.Column<string>(type: "text", nullable: true),
                    step_number = table.Column<int>(type: "integer", nullable: false),
                    ai_analysis = table.Column<string>(type: "jsonb", nullable: true),
                    response_time_ms = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_session_messages", x => x.id);
                    table.ForeignKey(
                        name: "FK_session_messages_training_sessions_session_id",
                        column: x => x.session_id,
                        principalTable: "training_sessions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "lesson_question_options",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    question_id = table.Column<Guid>(type: "uuid", nullable: false),
                    option_text = table.Column<string>(type: "text", nullable: false),
                    is_correct = table.Column<bool>(type: "boolean", nullable: false),
                    order_index = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lesson_question_options", x => x.id);
                    table.ForeignKey(
                        name: "FK_lesson_question_options_lesson_questions_question_id",
                        column: x => x.question_id,
                        principalTable: "lesson_questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "lesson_enrollments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    schedule_id = table.Column<Guid>(type: "uuid", nullable: false),
                    crew_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status_id = table.Column<Guid>(type: "uuid", nullable: false),
                    test_score = table.Column<short>(type: "smallint", nullable: true),
                    test_max_score = table.Column<short>(type: "smallint", nullable: true),
                    test_passed = table.Column<bool>(type: "boolean", nullable: true),
                    test_attempts = table.Column<int>(type: "integer", nullable: false),
                    test_completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lesson_enrollments", x => x.id);
                    table.ForeignKey(
                        name: "FK_lesson_enrollments_enrollment_statuses_status_id",
                        column: x => x.status_id,
                        principalTable: "enrollment_statuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lesson_enrollments_lesson_schedules_schedule_id",
                        column: x => x.schedule_id,
                        principalTable: "lesson_schedules",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lesson_enrollments_users_crew_member_id",
                        column: x => x.crew_member_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ai_interactions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: true),
                    message_id = table.Column<Guid>(type: "uuid", nullable: true),
                    prompt_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    system_prompt = table.Column<string>(type: "text", nullable: false),
                    user_prompt = table.Column<string>(type: "text", nullable: true),
                    ai_response = table.Column<string>(type: "jsonb", nullable: false),
                    tokens_used = table.Column<int>(type: "integer", nullable: true),
                    cost_estimate = table.Column<decimal>(type: "numeric(10,6)", nullable: true),
                    latency_ms = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ai_interactions", x => x.id);
                    table.ForeignKey(
                        name: "FK_ai_interactions_session_messages_message_id",
                        column: x => x.message_id,
                        principalTable: "session_messages",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_ai_interactions_training_sessions_session_id",
                        column: x => x.session_id,
                        principalTable: "training_sessions",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "lesson_answers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "uuid_generate_v4()"),
                    enrollment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    question_id = table.Column<Guid>(type: "uuid", nullable: false),
                    selected_option_ids = table.Column<Guid[]>(type: "uuid[]", nullable: false),
                    is_correct = table.Column<bool>(type: "boolean", nullable: true),
                    points_awarded = table.Column<short>(type: "smallint", nullable: false),
                    answered_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lesson_answers", x => x.id);
                    table.ForeignKey(
                        name: "FK_lesson_answers_lesson_enrollments_enrollment_id",
                        column: x => x.enrollment_id,
                        principalTable: "lesson_enrollments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lesson_answers_lesson_questions_question_id",
                        column: x => x.question_id,
                        principalTable: "lesson_questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ai_interactions_message_id",
                table: "ai_interactions",
                column: "message_id");

            migrationBuilder.CreateIndex(
                name: "IX_ai_interactions_session_id",
                table: "ai_interactions",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "IX_departments_department_type_id",
                table: "departments",
                column: "department_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_enrollment_statuses_code",
                table: "enrollment_statuses",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_answers_enrollment",
                table: "lesson_answers",
                column: "enrollment_id");

            migrationBuilder.CreateIndex(
                name: "IX_lesson_answers_enrollment_id_question_id",
                table: "lesson_answers",
                columns: new[] { "enrollment_id", "question_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lesson_answers_question_id",
                table: "lesson_answers",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "idx_enrollments_crew",
                table: "lesson_enrollments",
                column: "crew_member_id");

            migrationBuilder.CreateIndex(
                name: "idx_enrollments_schedule",
                table: "lesson_enrollments",
                column: "schedule_id");

            migrationBuilder.CreateIndex(
                name: "idx_enrollments_status",
                table: "lesson_enrollments",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_lesson_enrollments_schedule_id_crew_member_id",
                table: "lesson_enrollments",
                columns: new[] { "schedule_id", "crew_member_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_lesson_periods_dates",
                table: "lesson_periods",
                columns: new[] { "period_start", "period_end" });

            migrationBuilder.CreateIndex(
                name: "idx_lesson_periods_lesson",
                table: "lesson_periods",
                column: "lesson_id");

            migrationBuilder.CreateIndex(
                name: "idx_options_question",
                table: "lesson_question_options",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "idx_questions_lesson",
                table: "lesson_questions",
                column: "lesson_id");

            migrationBuilder.CreateIndex(
                name: "idx_schedules_datetime",
                table: "lesson_schedules",
                column: "scheduled_at");

            migrationBuilder.CreateIndex(
                name: "idx_schedules_instructor",
                table: "lesson_schedules",
                column: "instructor_id");

            migrationBuilder.CreateIndex(
                name: "idx_schedules_lesson",
                table: "lesson_schedules",
                column: "lesson_id");

            migrationBuilder.CreateIndex(
                name: "IX_lesson_schedules_status_id",
                table: "lesson_schedules",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_module_categories_parent_id",
                table: "module_categories",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "IX_schedule_statuses_code",
                table: "schedule_statuses",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_session_messages_session_id",
                table: "session_messages",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "IX_speech_modules_category_id",
                table: "speech_modules",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_speech_modules_created_by",
                table: "speech_modules",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_technical_lessons_created_by",
                table: "technical_lessons",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_training_sessions_scenario_template_id",
                table: "training_sessions",
                column: "scenario_template_id");

            migrationBuilder.CreateIndex(
                name: "IX_training_sessions_topic_id",
                table: "training_sessions",
                column: "topic_id");

            migrationBuilder.CreateIndex(
                name: "IX_training_sessions_user_id",
                table: "training_sessions",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_users_department_id",
                table: "users",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "IX_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_instructor_id",
                table: "users",
                column: "instructor_id");

            migrationBuilder.CreateIndex(
                name: "IX_users_login",
                table: "users",
                column: "login",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_role_id",
                table: "users",
                column: "role_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ai_interactions");

            migrationBuilder.DropTable(
                name: "lesson_answers");

            migrationBuilder.DropTable(
                name: "lesson_periods");

            migrationBuilder.DropTable(
                name: "lesson_question_options");

            migrationBuilder.DropTable(
                name: "prompts");

            migrationBuilder.DropTable(
                name: "speech_modules");

            migrationBuilder.DropTable(
                name: "training_rules");

            migrationBuilder.DropTable(
                name: "session_messages");

            migrationBuilder.DropTable(
                name: "lesson_enrollments");

            migrationBuilder.DropTable(
                name: "lesson_questions");

            migrationBuilder.DropTable(
                name: "module_categories");

            migrationBuilder.DropTable(
                name: "training_sessions");

            migrationBuilder.DropTable(
                name: "enrollment_statuses");

            migrationBuilder.DropTable(
                name: "lesson_schedules");

            migrationBuilder.DropTable(
                name: "scenario_templates");

            migrationBuilder.DropTable(
                name: "training_topics");

            migrationBuilder.DropTable(
                name: "schedule_statuses");

            migrationBuilder.DropTable(
                name: "technical_lessons");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "departments");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "department_types");
        }
    }
}

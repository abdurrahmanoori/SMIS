using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SMIS.Infrastructure.Server.PostgreSqlMigrations
{
    /// <inheritdoc />
    public partial class InitialPostgreSql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ApplicationComponents",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    ShowInMenu = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationComponents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Languages",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Languages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocalizedText",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    DefaultValue = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocalizedText", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationTasks",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Key = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ComponentId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationTasks_ApplicationComponents_ComponentId",
                        column: x => x.ComponentId,
                        principalTable: "ApplicationComponents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleComponentPermissions",
                columns: table => new
                {
                    RoleId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ComponentId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CanView = table.Column<bool>(type: "boolean", nullable: false),
                    CanRead = table.Column<bool>(type: "boolean", nullable: false),
                    CanCreate = table.Column<bool>(type: "boolean", nullable: false),
                    CanUpdate = table.Column<bool>(type: "boolean", nullable: false),
                    CanDelete = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleComponentPermissions", x => new { x.RoleId, x.ComponentId });
                    table.ForeignKey(
                        name: "FK_RoleComponentPermissions_ApplicationComponents_ComponentId",
                        column: x => x.ComponentId,
                        principalTable: "ApplicationComponents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleComponentPermissions_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LocalizedTextTranslation",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    LocalizedTextId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    LanguageId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Value = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocalizedTextTranslation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocalizedTextTranslation_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LocalizedTextTranslation_LocalizedText_LocalizedTextId",
                        column: x => x.LocalizedTextId,
                        principalTable: "LocalizedText",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoleTaskPermissions",
                columns: table => new
                {
                    RoleId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    TaskId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    IsAllowed = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleTaskPermissions", x => new { x.RoleId, x.TaskId });
                    table.ForeignKey(
                        name: "FK_RoleTaskPermissions_ApplicationTasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "ApplicationTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleTaskPermissions_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationRefreshTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    TokenHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    SecurityVersion = table.Column<int>(type: "integer", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RevokedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReplacedByTokenHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationRefreshTokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppLogs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Level = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Message = table.Column<string>(type: "text", nullable: false),
                    Exception = table.Column<string>(type: "text", nullable: true),
                    Properties = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    RoleId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    RoleName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    LanguageId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false, defaultValue: "22222222-0000-0000-0000-000000000001"),
                    ShopName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    SecurityVersion = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IdempotencyRecord",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ActorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Scope = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Key = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RequestHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    ResponseJson = table.Column<string>(type: "text", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IdempotencyRecord", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IdempotencyRecord_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IdempotencyRecord_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Provinces",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Provinces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Provinces_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Provinces_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Shop",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ShopType = table.Column<string>(type: "text", nullable: false),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    TaxNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClientModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shop", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Shop_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Shop_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UnitOfMeasure",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Symbol = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClientModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnitOfMeasure", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UnitOfMeasure_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UnitOfMeasure_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Districts",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ProvinceId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Districts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Districts_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Districts_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Districts_Provinces_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Provinces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProvinceTranslations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ProvinceId = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    LanguageCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    LanguageId = table.Column<string>(type: "text", nullable: false),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProvinceTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProvinceTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProvinceTranslations_Provinces_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Provinces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClientModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Category_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Category_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Category_Shop_ShopId",
                        column: x => x.ShopId,
                        principalTable: "Shop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockCountSession",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    StartedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockCountSession", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockCountSession_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockCountSession_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockCountSession_Shop_ShopId",
                        column: x => x.ShopId,
                        principalTable: "Shop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Supplier",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PhoneNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClientModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supplier", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Supplier_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Supplier_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Supplier_Shop_ShopId",
                        column: x => x.ShopId,
                        principalTable: "Shop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ShopName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CustomerType = table.Column<string>(type: "text", nullable: false),
                    FatherName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    TaxNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    ProvinceId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    DistrictId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Customers_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Customers_AspNetUsers_DeletedBy",
                        column: x => x.DeletedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Customers_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Customers_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Customers_Provinces_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Provinces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Customers_Shop_ShopId",
                        column: x => x.ShopId,
                        principalTable: "Shop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ShopOwner",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ShopName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    NationalIdCardNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    OwnershipPercentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    ProvinceId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    DistrictId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShopOwner", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShopOwner_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ShopOwner_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ShopOwner_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ShopOwner_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ShopOwner_Provinces_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Provinces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ShopOwner_Shop_ShopId",
                        column: x => x.ShopId,
                        principalTable: "Shop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    BaseUnitId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    BaseUnitName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    SKU = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Barcode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ReorderPointBase = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    ReorderQuantityBase = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    CategoryId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CategoryName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ShopName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClientModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.Id);
                    table.UniqueConstraint("AK_Product_Id_ShopId", x => new { x.Id, x.ShopId });
                    table.ForeignKey(
                        name: "FK_Product_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Product_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Product_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Product_Shop_ShopId",
                        column: x => x.ShopId,
                        principalTable: "Shop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Product_UnitOfMeasure_BaseUnitId",
                        column: x => x.BaseUnitId,
                        principalTable: "UnitOfMeasure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrder",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SupplierId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ReferenceNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    OrderedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseOrder_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrder_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrder_Shop_ShopId",
                        column: x => x.ShopId,
                        principalTable: "Shop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrder_Supplier_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Supplier",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SupplierPayment",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SupplierId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Amount = table.Column<long>(type: "bigint", nullable: false),
                    PaidAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PaymentMethod = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ReferenceNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierPayment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupplierPayment_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierPayment_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierPayment_Supplier_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Supplier",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sale",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CustomerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    SaleDateUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PaymentType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    TotalAmount = table.Column<long>(type: "bigint", nullable: false),
                    ReturnedAmount = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sale", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sale_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sale_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sale_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sale_Shop_ShopId",
                        column: x => x.ShopId,
                        principalTable: "Shop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductUnit",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ProductId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    UnitOfMeasureId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    BaseUnitQuantity = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ProductName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    UnitName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClientModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductUnit", x => x.Id);
                    table.UniqueConstraint("AK_ProductUnit_Id_ProductId", x => new { x.Id, x.ProductId });
                    table.UniqueConstraint("AK_ProductUnit_ProductId_UnitOfMeasureId", x => new { x.ProductId, x.UnitOfMeasureId });
                    table.ForeignKey(
                        name: "FK_ProductUnit_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductUnit_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductUnit_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductUnit_UnitOfMeasure_UnitOfMeasureId",
                        column: x => x.UnitOfMeasureId,
                        principalTable: "UnitOfMeasure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SupplierPayable",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SupplierId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    PurchaseOrderId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    TotalAmount = table.Column<long>(type: "bigint", nullable: false),
                    CreditAmount = table.Column<long>(type: "bigint", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierPayable", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupplierPayable_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierPayable_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierPayable_PurchaseOrder_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierPayable_Supplier_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Supplier",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LoanAccount",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    SaleId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CustomerId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CustomerName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ShopName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    TotalAmount = table.Column<long>(type: "bigint", nullable: false),
                    CreditAmount = table.Column<long>(type: "bigint", nullable: false),
                    LoanDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoanAccount", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoanAccount_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LoanAccount_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LoanAccount_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LoanAccount_Sale_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sale",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LoanAccount_Shop_ShopId",
                        column: x => x.ShopId,
                        principalTable: "Shop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductPrice",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ProductUnitId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SellPrice = table.Column<long>(type: "bigint", nullable: false),
                    EffectiveDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClientModifiedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductPrice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductPrice_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductPrice_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductPrice_ProductUnit_ProductUnitId",
                        column: x => x.ProductUnitId,
                        principalTable: "ProductUnit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrderLine",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    PurchaseOrderId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ProductId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ProductUnitId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    OrderedQuantityEntered = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    ReceivedQuantityEntered = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    ReturnedQuantityEntered = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    UnitCostBase = table.Column<long>(type: "bigint", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrderLine", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderLine_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderLine_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderLine_ProductUnit_ProductUnitId_ProductId",
                        columns: x => new { x.ProductUnitId, x.ProductId },
                        principalTable: "ProductUnit",
                        principalColumns: new[] { "Id", "ProductId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderLine_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderLine_PurchaseOrder_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SaleLine",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    SaleId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ProductId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ProductUnitId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    QuantityEntered = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    ReturnedQuantityEntered = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    UnitPrice = table.Column<long>(type: "bigint", nullable: false),
                    LineTotal = table.Column<long>(type: "bigint", nullable: false),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleLine", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaleLine_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleLine_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleLine_ProductUnit_ProductUnitId_ProductId",
                        columns: x => new { x.ProductUnitId, x.ProductId },
                        principalTable: "ProductUnit",
                        principalColumns: new[] { "Id", "ProductId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleLine_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleLine_Sale_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sale",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockBatch",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ProductId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ReceivedProductUnitId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ReceivedQuantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    ReceivedQuantityBase = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    RemainingQuantityBase = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    UnitCostBase = table.Column<long>(type: "bigint", nullable: false),
                    BatchNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ReceivedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "text", nullable: false),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockBatch", x => x.Id);
                    table.UniqueConstraint("AK_StockBatch_Id_ShopId", x => new { x.Id, x.ShopId });
                    table.ForeignKey(
                        name: "FK_StockBatch_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockBatch_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockBatch_ProductUnit_ReceivedProductUnitId_ProductId",
                        columns: x => new { x.ReceivedProductUnitId, x.ProductId },
                        principalTable: "ProductUnit",
                        principalColumns: new[] { "Id", "ProductId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockBatch_Product_ProductId_ShopId",
                        columns: x => new { x.ProductId, x.ShopId },
                        principalTable: "Product",
                        principalColumns: new[] { "Id", "ShopId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockBatch_Shop_ShopId",
                        column: x => x.ShopId,
                        principalTable: "Shop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SupplierPayableEntry",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SupplierPayableId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    OperationId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Kind = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Amount = table.Column<long>(type: "bigint", nullable: false),
                    OccurredAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierPayableEntry", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupplierPayableEntry_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierPayableEntry_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierPayableEntry_SupplierPayable_SupplierPayableId",
                        column: x => x.SupplierPayableId,
                        principalTable: "SupplierPayable",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SupplierPaymentAllocation",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SupplierPaymentId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    SupplierPayableId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Amount = table.Column<long>(type: "bigint", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierPaymentAllocation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupplierPaymentAllocation_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierPaymentAllocation_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierPaymentAllocation_SupplierPayable_SupplierPayableId",
                        column: x => x.SupplierPayableId,
                        principalTable: "SupplierPayable",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierPaymentAllocation_SupplierPayment_SupplierPaymentId",
                        column: x => x.SupplierPaymentId,
                        principalTable: "SupplierPayment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LoanAccountPayment",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    LoanAccountId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Amount = table.Column<long>(type: "bigint", nullable: false),
                    PaymentStatus = table.Column<int>(type: "integer", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PaymentMethod = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoanAccountPayment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoanAccountPayment_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LoanAccountPayment_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LoanAccountPayment_LoanAccount_LoanAccountId",
                        column: x => x.LoanAccountId,
                        principalTable: "LoanAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockCountLine",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    StockCountSessionId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    StockBatchId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ExpectedQuantityBase = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    CountedQuantityBase = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    DifferenceBase = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockCountLine", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockCountLine_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockCountLine_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockCountLine_StockBatch_StockBatchId",
                        column: x => x.StockBatchId,
                        principalTable: "StockBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockCountLine_StockCountSession_StockCountSessionId",
                        column: x => x.StockCountSessionId,
                        principalTable: "StockCountSession",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockMovement",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ShopId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    OperationId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    StockBatchId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    ProductUnitId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    QuantityEntered = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    QuantityBase = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    Direction = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Reason = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    OccurredAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReferenceType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ReferenceId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    LastModifiedUtc = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockMovement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockMovement_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockMovement_AspNetUsers_UpdatedBy",
                        column: x => x.UpdatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockMovement_ProductUnit_ProductUnitId",
                        column: x => x.ProductUnitId,
                        principalTable: "ProductUnit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockMovement_Shop_ShopId",
                        column: x => x.ShopId,
                        principalTable: "Shop",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockMovement_StockBatch_StockBatchId_ShopId",
                        columns: x => new { x.StockBatchId, x.ShopId },
                        principalTable: "StockBatch",
                        principalColumns: new[] { "Id", "ShopId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ApplicationComponents",
                columns: new[] { "Id", "DisplayOrder", "IsActive", "Key", "Name", "ShowInMenu" },
                values: new object[,]
                {
                    { "55555555-0000-0000-0000-000000000001", 1, true, "Shops", "Shops", true },
                    { "55555555-0000-0000-0000-000000000002", 2, true, "UnitsOfMeasure", "Units of measure", true },
                    { "55555555-0000-0000-0000-000000000003", 3, true, "Categories", "Categories", true },
                    { "55555555-0000-0000-0000-000000000004", 4, true, "Products", "Products", true },
                    { "55555555-0000-0000-0000-000000000005", 5, true, "ProductUnits", "Product units", true },
                    { "55555555-0000-0000-0000-000000000006", 6, true, "ProductPrices", "Product prices", true },
                    { "55555555-0000-0000-0000-000000000007", 7, true, "Inventory", "Inventory", true },
                    { "55555555-0000-0000-0000-000000000008", 8, true, "Customers", "Customers", true },
                    { "55555555-0000-0000-0000-000000000009", 9, true, "Suppliers", "Suppliers", true },
                    { "55555555-0000-0000-0000-000000000010", 10, true, "Purchasing", "Purchasing", true },
                    { "55555555-0000-0000-0000-000000000011", 11, true, "Sales", "Sales", true },
                    { "55555555-0000-0000-0000-000000000012", 12, true, "Receivables", "Receivables", true },
                    { "55555555-0000-0000-0000-000000000013", 13, true, "ShopOwners", "Shop owners", true }
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "LastModifiedUtc", "Name", "NormalizedName", "Version" },
                values: new object[,]
                {
                    { "33333333-0000-0000-0000-000000000001", null, "0001-01-01 00:00:00.000000", "SuperAdmin", "SUPERADMIN", 0 },
                    { "33333333-0000-0000-0000-000000000002", null, "0001-01-01 00:00:00.000000", "ShopAdmin", "SHOPADMIN", 0 },
                    { "33333333-0000-0000-0000-000000000003", null, "0001-01-01 00:00:00.000000", "InventoryManager", "INVENTORYMANAGER", 0 },
                    { "33333333-0000-0000-0000-000000000004", null, "0001-01-01 00:00:00.000000", "Manager", "MANAGER", 0 },
                    { "33333333-0000-0000-0000-000000000005", null, "0001-01-01 00:00:00.000000", "Staff", "STAFF", 0 },
                    { "33333333-0000-0000-0000-000000000006", null, "0001-01-01 00:00:00.000000", "Viewer", "VIEWER", 0 },
                    { "33333333-0000-0000-0000-000000000007", null, "0001-01-01 00:00:00.000000", "SalesManager", "SALESMANAGER", 0 },
                    { "33333333-0000-0000-0000-000000000008", null, "0001-01-01 00:00:00.000000", "Cashier", "CASHIER", 0 }
                });

            migrationBuilder.InsertData(
                table: "Languages",
                columns: new[] { "Id", "Code", "IsActive", "LastModifiedUtc", "Name", "Version" },
                values: new object[,]
                {
                    { "22222222-0000-0000-0000-000000000001", "en", true, "2026-01-01 00:00:00.000000", "English", 0 },
                    { "22222222-0000-0000-0000-000000000002", "ps", true, "2026-01-01 00:00:00.000000", "Pashto", 0 },
                    { "22222222-0000-0000-0000-000000000003", "fa", true, "2026-01-01 00:00:00.000000", "Farsi", 0 }
                });

            migrationBuilder.InsertData(
                table: "LocalizedText",
                columns: new[] { "Id", "DefaultValue", "LastModifiedUtc", "Version" },
                values: new object[,]
                {
                    { "abababab-0000-0000-0000-000000000001", "Beverages", "2026-01-01 00:00:00.000000", 0 },
                    { "abababab-0000-0000-0000-000000000002", "Food Items", "2026-01-01 00:00:00.000000", 0 },
                    { "abababab-0000-0000-0000-000000000003", "Stationery", "2026-01-01 00:00:00.000000", 0 },
                    { "abababab-0000-0000-0000-000000000004", "Grocery", "2026-01-01 00:00:00.000000", 0 },
                    { "abababab-0000-0000-0000-000000000005", "Personal Care", "2026-01-01 00:00:00.000000", 0 },
                    { "abababab-0000-0000-0000-000000000006", "Electronics", "2026-01-01 00:00:00.000000", 0 }
                });

            migrationBuilder.InsertData(
                table: "Provinces",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "DeletedAt", "IsDeleted", "LastModifiedUtc", "Name", "UpdatedBy", "UpdatedDate", "Version" },
                values: new object[,]
                {
                    { "77777777-0000-0000-0000-000000000001", null, null, null, false, "2026-01-01 00:00:00.000000", "Kabul", null, null, 0 },
                    { "77777777-0000-0000-0000-000000000002", null, null, null, false, "2026-01-01 00:00:00.000000", "Herat", null, null, 0 },
                    { "77777777-0000-0000-0000-000000000003", null, null, null, false, "2026-01-01 00:00:00.000000", "Kandahar", null, null, 0 },
                    { "77777777-0000-0000-0000-000000000004", null, null, null, false, "2026-01-01 00:00:00.000000", "Balkh", null, null, 0 }
                });

            migrationBuilder.InsertData(
                table: "Shop",
                columns: new[] { "Id", "Address", "ClientModifiedDate", "CreatedBy", "CreatedDate", "DeletedAt", "Email", "IsActive", "IsDeleted", "LastModifiedUtc", "Name", "PhoneNumber", "ShopType", "TaxNumber", "UpdatedBy", "UpdatedDate", "Version" },
                values: new object[,]
                {
                    { "11111111-0000-0000-0000-000000000001", "Kabul Center", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "main@store.local", true, false, "2026-01-01 00:00:00.000000", "Main Store", "0700000001", "RetailShop", "TAX001", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "11111111-0000-0000-0000-000000000002", "Herat Center", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "branch@store.local", true, false, "2026-01-01 00:00:00.000000", "Branch Store", "0700000002", "WholesaleShop", "TAX002", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "11111111-0000-0000-0000-000000000003", "Kandahar Center", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "warehouse@store.local", true, false, "2026-01-01 00:00:00.000000", "Warehouse", "0700000003", "RetailShop", "TAX003", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "11111111-0000-0000-0000-000000000004", "Kabul Center", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "wasil@wasilshop.com", true, false, "2026-01-01 00:00:00.000000", "Wasil Shop", "0700000004", "RetailShop", "TAX004", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 }
                });

            migrationBuilder.InsertData(
                table: "UnitOfMeasure",
                columns: new[] { "Id", "ClientModifiedDate", "CreatedBy", "CreatedDate", "DeletedAt", "Description", "IsDeleted", "LastModifiedUtc", "Name", "Symbol", "UpdatedBy", "UpdatedDate", "Version" },
                values: new object[,]
                {
                    { "aaaaaaaa-0000-0000-0000-000000000001", null, null, null, null, "Individual items", false, "2026-01-01 00:00:00.000000", "Piece", "pcs", null, null, 0 },
                    { "aaaaaaaa-0000-0000-0000-000000000002", null, null, null, null, "Liquid containers", false, "2026-01-01 00:00:00.000000", "Bottle", "btl", null, null, 0 },
                    { "aaaaaaaa-0000-0000-0000-000000000003", null, null, null, null, "Small packages", false, "2026-01-01 00:00:00.000000", "Pack", "pk", null, null, 0 },
                    { "aaaaaaaa-0000-0000-0000-000000000004", null, null, null, null, "Medium containers", false, "2026-01-01 00:00:00.000000", "Box", "box", null, null, 0 },
                    { "aaaaaaaa-0000-0000-0000-000000000005", null, null, null, null, "Large containers", false, "2026-01-01 00:00:00.000000", "Carton", "ctn", null, null, 0 },
                    { "aaaaaaaa-0000-0000-0000-000000000006", null, null, null, null, "Volume measurement", false, "2026-01-01 00:00:00.000000", "Liter", "L", null, null, 0 },
                    { "aaaaaaaa-0000-0000-0000-000000000007", null, null, null, null, "Weight measurement", false, "2026-01-01 00:00:00.000000", "Kilogram", "kg", null, null, 0 },
                    { "aaaaaaaa-0000-0000-0000-000000000008", null, null, null, null, "Small weight measurement", false, "2026-01-01 00:00:00.000000", "Gram", "g", null, null, 0 },
                    { "aaaaaaaa-0000-0000-0000-000000000009", null, null, null, null, "Small volume measurement", false, "2026-01-01 00:00:00.000000", "Milliliter", "ml", null, null, 0 },
                    { "aaaaaaaa-0000-0000-0000-000000000010", null, null, null, null, "12 pieces", false, "2026-01-01 00:00:00.000000", "Dozen", "dz", null, null, 0 }
                });

            migrationBuilder.InsertData(
                table: "ApplicationTasks",
                columns: new[] { "Id", "ComponentId", "IsActive", "Key", "Name" },
                values: new object[,]
                {
                    { "66666666-0000-0000-0000-000000000001", "55555555-0000-0000-0000-000000000007", true, "Inventory.ReceiveStock", "Receive stock" },
                    { "66666666-0000-0000-0000-000000000002", "55555555-0000-0000-0000-000000000007", true, "Inventory.ProcessCustomerReturn", "Process customer return" },
                    { "66666666-0000-0000-0000-000000000003", "55555555-0000-0000-0000-000000000007", true, "Inventory.ProcessSupplierReturn", "Process supplier return" },
                    { "66666666-0000-0000-0000-000000000004", "55555555-0000-0000-0000-000000000007", true, "Inventory.MarkDamagedStock", "Mark damaged stock" },
                    { "66666666-0000-0000-0000-000000000005", "55555555-0000-0000-0000-000000000007", true, "Inventory.MarkExpiredStock", "Mark expired stock" },
                    { "66666666-0000-0000-0000-000000000006", "55555555-0000-0000-0000-000000000007", true, "Inventory.AdjustStock", "Adjust stock" },
                    { "66666666-0000-0000-0000-000000000007", "55555555-0000-0000-0000-000000000007", true, "Inventory.TransferStock", "Transfer stock" },
                    { "66666666-0000-0000-0000-000000000008", "55555555-0000-0000-0000-000000000007", true, "Inventory.StartStockCount", "Start stock count" },
                    { "66666666-0000-0000-0000-000000000009", "55555555-0000-0000-0000-000000000007", true, "Inventory.CompleteStockCount", "Complete stock count" },
                    { "66666666-0000-0000-0000-000000000010", "55555555-0000-0000-0000-000000000007", true, "Inventory.CancelStockCount", "Cancel stock count" },
                    { "66666666-0000-0000-0000-000000000011", "55555555-0000-0000-0000-000000000007", true, "Inventory.ReverseStockMovement", "Reverse stock movement" },
                    { "66666666-0000-0000-0000-000000000012", "55555555-0000-0000-0000-000000000010", true, "Purchasing.ReceivePurchaseOrder", "Receive purchase order" },
                    { "66666666-0000-0000-0000-000000000013", "55555555-0000-0000-0000-000000000010", true, "Purchasing.ProcessSupplierReturn", "Process purchase-order supplier return" },
                    { "66666666-0000-0000-0000-000000000014", "55555555-0000-0000-0000-000000000010", true, "Purchasing.CancelPurchaseOrder", "Cancel purchase order" },
                    { "66666666-0000-0000-0000-000000000015", "55555555-0000-0000-0000-000000000011", true, "Sales.ProcessReturn", "Process sale return" },
                    { "66666666-0000-0000-0000-000000000016", "55555555-0000-0000-0000-000000000011", true, "Sales.VoidSale", "Void sale" },
                    { "66666666-0000-0000-0000-000000000017", "55555555-0000-0000-0000-000000000012", true, "Receivables.ProcessCustomerPayment", "Process customer payment" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "IsActive", "LanguageId", "LastModifiedUtc", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "ShopId", "ShopName", "TwoFactorEnabled", "UserName", "Version" },
                values: new object[,]
                {
                    { "44444444-0000-0000-0000-000000000001", 0, "44444444-0000-0000-0000-000000000001", "superadmin@mainstore.com", true, "Main Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "SuperAdmin", false, null, "SUPERADMIN@MAINSTORE.COM", "SUPERADMIN@MAINSTORE.COM", "AQAAAAIAAYagAAAAEKlhy7lx1/qM3NGtL0ETO5AXxyobVtC66UBBAmw+bxawQIYCLg/C7sxqZ3YZ7gtibw==", null, true, "44444444-0000-0000-0000-000000000001", "11111111-0000-0000-0000-000000000001", "Main Store", false, "superadmin@mainstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000002", 0, "44444444-0000-0000-0000-000000000002", "shopadmin@mainstore.com", true, "Main Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "ShopAdmin", false, null, "SHOPADMIN@MAINSTORE.COM", "SHOPADMIN@MAINSTORE.COM", "AQAAAAIAAYagAAAAEAFyC/O4IYX4EqJ6uemvh6qLpM+RL+BzKde7gcjIZ+EeBVHOMYioelyn63fO2B6l4Q==", null, true, "44444444-0000-0000-0000-000000000002", "11111111-0000-0000-0000-000000000001", "Main Store", false, "shopadmin@mainstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000003", 0, "44444444-0000-0000-0000-000000000003", "inventorymanager@mainstore.com", true, "Main Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "InventoryManager", false, null, "INVENTORYMANAGER@MAINSTORE.COM", "INVENTORYMANAGER@MAINSTORE.COM", "AQAAAAIAAYagAAAAEEqFdgkYefuwPNEn1jTrnNDT2cXrDJjRORjUibCLxCbqp+d/Kr5OMbAlYu4ecVLJCw==", null, true, "44444444-0000-0000-0000-000000000003", "11111111-0000-0000-0000-000000000001", "Main Store", false, "inventorymanager@mainstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000004", 0, "44444444-0000-0000-0000-000000000004", "manager@mainstore.com", true, "Main Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "Manager", false, null, "MANAGER@MAINSTORE.COM", "MANAGER@MAINSTORE.COM", "AQAAAAIAAYagAAAAEACWFVheXXg44bF1SnLnHmLMlQio+gXK/CewFdlElgv/87pZMNXarSylYHHQM9TDzw==", null, true, "44444444-0000-0000-0000-000000000004", "11111111-0000-0000-0000-000000000001", "Main Store", false, "manager@mainstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000005", 0, "44444444-0000-0000-0000-000000000005", "staff@mainstore.com", true, "Main Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "Staff", false, null, "STAFF@MAINSTORE.COM", "STAFF@MAINSTORE.COM", "AQAAAAIAAYagAAAAEDmcAaC68oLRPp7N62uOQxou38wJStu0PDnRTX7dYoBbT8wnkzWzn2Fzm7FDRCDRzw==", null, true, "44444444-0000-0000-0000-000000000005", "11111111-0000-0000-0000-000000000001", "Main Store", false, "staff@mainstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000006", 0, "44444444-0000-0000-0000-000000000006", "viewer@mainstore.com", true, "Main Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "Viewer", false, null, "VIEWER@MAINSTORE.COM", "VIEWER@MAINSTORE.COM", "AQAAAAIAAYagAAAAEB7prP7koVE/OUlR9s4TSx0GR+FdUNWA27pdMMmjDqKs6M7hBNN8p4/i/xKH6NPLug==", null, true, "44444444-0000-0000-0000-000000000006", "11111111-0000-0000-0000-000000000001", "Main Store", false, "viewer@mainstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000007", 0, "44444444-0000-0000-0000-000000000007", "salesmanager@mainstore.com", true, "Main Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "SalesManager", false, null, "SALESMANAGER@MAINSTORE.COM", "SALESMANAGER@MAINSTORE.COM", "AQAAAAIAAYagAAAAEO1n88zJKKBvI/cGAfFb7BVkPvG1N5u7XG3fLVxfrTyKxpdaLJzpsdiPt6TBWNtFtQ==", null, true, "44444444-0000-0000-0000-000000000007", "11111111-0000-0000-0000-000000000001", "Main Store", false, "salesmanager@mainstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000008", 0, "44444444-0000-0000-0000-000000000008", "cashier@mainstore.com", true, "Main Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "Cashier", false, null, "CASHIER@MAINSTORE.COM", "CASHIER@MAINSTORE.COM", "AQAAAAIAAYagAAAAED9+2xjrPAaZ+O1VQQy0sIgJ0EplJ5KrJspahcT6o3VFNrdy0SvSC6oqfg2lVAmtug==", null, true, "44444444-0000-0000-0000-000000000008", "11111111-0000-0000-0000-000000000001", "Main Store", false, "cashier@mainstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000009", 0, "44444444-0000-0000-0000-000000000009", "shopadmin@branchstore.com", true, "Branch Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "ShopAdmin", false, null, "SHOPADMIN@BRANCHSTORE.COM", "SHOPADMIN@BRANCHSTORE.COM", "AQAAAAIAAYagAAAAED0yMSW4bbZ6Wgcrk1YnSidOV95fGUDyNIQ4L4hB4b5pVdp2NN/RInGrFcwCIFRcFg==", null, true, "44444444-0000-0000-0000-000000000009", "11111111-0000-0000-0000-000000000002", "Branch Store", false, "shopadmin@branchstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000010", 0, "44444444-0000-0000-0000-000000000010", "inventorymanager@branchstore.com", true, "Branch Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "InventoryManager", false, null, "INVENTORYMANAGER@BRANCHSTORE.COM", "INVENTORYMANAGER@BRANCHSTORE.COM", "AQAAAAIAAYagAAAAEP2Dxp0S7KUBx6SLgPX0gGv5eBzRIhYkQUuP+FL1OUD8X34glIKrFNRnqMgsgvtEnQ==", null, true, "44444444-0000-0000-0000-000000000010", "11111111-0000-0000-0000-000000000002", "Branch Store", false, "inventorymanager@branchstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000011", 0, "44444444-0000-0000-0000-000000000011", "manager@branchstore.com", true, "Branch Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "Manager", false, null, "MANAGER@BRANCHSTORE.COM", "MANAGER@BRANCHSTORE.COM", "AQAAAAIAAYagAAAAEPtblkwvX2iBlaKTmNy5Es40KZ04OXcOKC0Y0J2ZAHrbhbg8AChjPMIG2KI/Caq0nA==", null, true, "44444444-0000-0000-0000-000000000011", "11111111-0000-0000-0000-000000000002", "Branch Store", false, "manager@branchstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000012", 0, "44444444-0000-0000-0000-000000000012", "staff@branchstore.com", true, "Branch Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "Staff", false, null, "STAFF@BRANCHSTORE.COM", "STAFF@BRANCHSTORE.COM", "AQAAAAIAAYagAAAAECbKJmJ0XQ08tMqwegOAlUNXOVYOfcFTRZ/bvegWVIDBLAwked7Mt1piJlMWzVusjw==", null, true, "44444444-0000-0000-0000-000000000012", "11111111-0000-0000-0000-000000000002", "Branch Store", false, "staff@branchstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000013", 0, "44444444-0000-0000-0000-000000000013", "viewer@branchstore.com", true, "Branch Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "Viewer", false, null, "VIEWER@BRANCHSTORE.COM", "VIEWER@BRANCHSTORE.COM", "AQAAAAIAAYagAAAAEOXSRj3/KMViNcF6fj3Z2pE5+MWC7CEBL3uziK5Pg+pvt44SYOn5L+ZrqH5tBehhDg==", null, true, "44444444-0000-0000-0000-000000000013", "11111111-0000-0000-0000-000000000002", "Branch Store", false, "viewer@branchstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000014", 0, "44444444-0000-0000-0000-000000000014", "salesmanager@branchstore.com", true, "Branch Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "SalesManager", false, null, "SALESMANAGER@BRANCHSTORE.COM", "SALESMANAGER@BRANCHSTORE.COM", "AQAAAAIAAYagAAAAEIxjMnDpe8QRnCOUl5C5oxwfF4A48n+oSX4yqe6nUhfGgASCAZlnqD0mVh/FrDOIsA==", null, true, "44444444-0000-0000-0000-000000000014", "11111111-0000-0000-0000-000000000002", "Branch Store", false, "salesmanager@branchstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000015", 0, "44444444-0000-0000-0000-000000000015", "cashier@branchstore.com", true, "Branch Store", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "Cashier", false, null, "CASHIER@BRANCHSTORE.COM", "CASHIER@BRANCHSTORE.COM", "AQAAAAIAAYagAAAAEIoxjwiSMSqM3gzeKFCKj5vPuGOl/5qjBMCmV1j3YT1FXFVc6GHZiArNXc3kZ8VBOw==", null, true, "44444444-0000-0000-0000-000000000015", "11111111-0000-0000-0000-000000000002", "Branch Store", false, "cashier@branchstore.com", 0 },
                    { "44444444-0000-0000-0000-000000000016", 0, "44444444-0000-0000-0000-000000000016", "shopadmin@wasilshop.com", true, "Wasil Shop", true, "22222222-0000-0000-0000-000000000001", "0001-01-01 00:00:00.000000", "ShopAdmin", false, null, "SHOPADMIN@WASILSHOP.COM", "SHOPADMIN@WASILSHOP.COM", "AQAAAAIAAYagAAAAEJOEjUXSHxHnUnYrH7jcO97NRqThEvOEb7hL5hWacH9PLNP1VHRAPfLih3PUZc1utQ==", null, true, "44444444-0000-0000-0000-000000000016", "11111111-0000-0000-0000-000000000004", "Wasil Shop", false, "shopadmin@wasilshop.com", 0 }
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "ClientModifiedDate", "Code", "CreatedBy", "CreatedDate", "DeletedAt", "Description", "IsActive", "IsDeleted", "LastModifiedUtc", "Name", "ShopId", "UpdatedBy", "UpdatedDate", "Version" },
                values: new object[,]
                {
                    { "bbbbbbbb-0000-0000-0000-000000000001", null, "BEV", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Drinks and beverages", true, false, "2026-01-01 00:00:00.000000", "Beverages", "11111111-0000-0000-0000-000000000001", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "bbbbbbbb-0000-0000-0000-000000000002", null, "FOOD", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Edible products and snacks", true, false, "2026-01-01 00:00:00.000000", "Food Items", "11111111-0000-0000-0000-000000000001", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "bbbbbbbb-0000-0000-0000-000000000003", null, "STAT", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Office and school supplies", true, false, "2026-01-01 00:00:00.000000", "Stationery", "11111111-0000-0000-0000-000000000002", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "bbbbbbbb-0000-0000-0000-000000000004", null, "GROC", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Daily household items", true, false, "2026-01-01 00:00:00.000000", "Grocery", "11111111-0000-0000-0000-000000000002", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "bbbbbbbb-0000-0000-0000-000000000005", null, "CARE", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Health and hygiene products", true, false, "2026-01-01 00:00:00.000000", "Personal Care", "11111111-0000-0000-0000-000000000003", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "bbbbbbbb-0000-0000-0000-000000000006", null, "ELEC", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Electronic devices and accessories", true, false, "2026-01-01 00:00:00.000000", "Electronics", "11111111-0000-0000-0000-000000000003", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 }
                });

            migrationBuilder.InsertData(
                table: "Districts",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "DeletedAt", "IsDeleted", "LastModifiedUtc", "Name", "ProvinceId", "UpdatedBy", "UpdatedDate", "Version" },
                values: new object[,]
                {
                    { "99999999-0000-0000-0000-000000000001", null, null, null, false, "2026-01-01 00:00:00.000000", "Kabul Center", "77777777-0000-0000-0000-000000000001", null, null, 0 },
                    { "99999999-0000-0000-0000-000000000002", null, null, null, false, "2026-01-01 00:00:00.000000", "Kabul North", "77777777-0000-0000-0000-000000000001", null, null, 0 },
                    { "99999999-0000-0000-0000-000000000003", null, null, null, false, "2026-01-01 00:00:00.000000", "Herat Center", "77777777-0000-0000-0000-000000000002", null, null, 0 }
                });

            migrationBuilder.InsertData(
                table: "LocalizedTextTranslation",
                columns: new[] { "Id", "LanguageId", "LastModifiedUtc", "LocalizedTextId", "Value", "Version" },
                values: new object[,]
                {
                    { "acacacac-0000-0000-0000-000000000001", "22222222-0000-0000-0000-000000000001", "2026-01-01 00:00:00.000000", "abababab-0000-0000-0000-000000000001", "Beverages", 0 },
                    { "acacacac-0000-0000-0000-000000000002", "22222222-0000-0000-0000-000000000001", "2026-01-01 00:00:00.000000", "abababab-0000-0000-0000-000000000002", "Food Items", 0 },
                    { "acacacac-0000-0000-0000-000000000003", "22222222-0000-0000-0000-000000000001", "2026-01-01 00:00:00.000000", "abababab-0000-0000-0000-000000000003", "Stationery", 0 },
                    { "acacacac-0000-0000-0000-000000000004", "22222222-0000-0000-0000-000000000001", "2026-01-01 00:00:00.000000", "abababab-0000-0000-0000-000000000004", "Grocery", 0 },
                    { "acacacac-0000-0000-0000-000000000005", "22222222-0000-0000-0000-000000000001", "2026-01-01 00:00:00.000000", "abababab-0000-0000-0000-000000000005", "Personal Care", 0 },
                    { "acacacac-0000-0000-0000-000000000006", "22222222-0000-0000-0000-000000000001", "2026-01-01 00:00:00.000000", "abababab-0000-0000-0000-000000000006", "Electronics", 0 },
                    { "acacacac-0000-0000-0000-000000000007", "22222222-0000-0000-0000-000000000003", "2026-01-01 00:00:00.000000", "abababab-0000-0000-0000-000000000001", "نوشیدنی‌ها", 0 },
                    { "acacacac-0000-0000-0000-000000000008", "22222222-0000-0000-0000-000000000003", "2026-01-01 00:00:00.000000", "abababab-0000-0000-0000-000000000002", "مواد غذایی", 0 },
                    { "acacacac-0000-0000-0000-000000000009", "22222222-0000-0000-0000-000000000003", "2026-01-01 00:00:00.000000", "abababab-0000-0000-0000-000000000003", "لوازم تحریر", 0 },
                    { "acacacac-0000-0000-0000-000000000010", "22222222-0000-0000-0000-000000000003", "2026-01-01 00:00:00.000000", "abababab-0000-0000-0000-000000000004", "مواد خوراکی", 0 },
                    { "acacacac-0000-0000-0000-000000000011", "22222222-0000-0000-0000-000000000003", "2026-01-01 00:00:00.000000", "abababab-0000-0000-0000-000000000005", "مراقبت شخصی", 0 },
                    { "acacacac-0000-0000-0000-000000000012", "22222222-0000-0000-0000-000000000003", "2026-01-01 00:00:00.000000", "abababab-0000-0000-0000-000000000006", "وسایل الکترونیکی", 0 }
                });

            migrationBuilder.InsertData(
                table: "ProvinceTranslations",
                columns: new[] { "Id", "IsDefault", "LanguageCode", "LanguageId", "LastModifiedUtc", "Name", "ProvinceId", "Version" },
                values: new object[,]
                {
                    { "88888888-0000-0000-0000-000000000001", true, "en", "22222222-0000-0000-0000-000000000001", "2026-01-01 00:00:00.000000", "Kabul", "77777777-0000-0000-0000-000000000001", 0 },
                    { "88888888-0000-0000-0000-000000000002", false, "ps", "22222222-0000-0000-0000-000000000002", "2026-01-01 00:00:00.000000", "کابل", "77777777-0000-0000-0000-000000000001", 0 },
                    { "88888888-0000-0000-0000-000000000003", false, "fa", "22222222-0000-0000-0000-000000000003", "2026-01-01 00:00:00.000000", "کابل", "77777777-0000-0000-0000-000000000001", 0 },
                    { "88888888-0000-0000-0000-000000000004", true, "en", "22222222-0000-0000-0000-000000000001", "2026-01-01 00:00:00.000000", "Herat", "77777777-0000-0000-0000-000000000002", 0 },
                    { "88888888-0000-0000-0000-000000000005", false, "ps", "22222222-0000-0000-0000-000000000002", "2026-01-01 00:00:00.000000", "هرات", "77777777-0000-0000-0000-000000000002", 0 },
                    { "88888888-0000-0000-0000-000000000006", false, "fa", "22222222-0000-0000-0000-000000000003", "2026-01-01 00:00:00.000000", "هرات", "77777777-0000-0000-0000-000000000002", 0 },
                    { "88888888-0000-0000-0000-000000000007", true, "en", "22222222-0000-0000-0000-000000000001", "2026-01-01 00:00:00.000000", "Kandahar", "77777777-0000-0000-0000-000000000003", 0 },
                    { "88888888-0000-0000-0000-000000000008", false, "ps", "22222222-0000-0000-0000-000000000002", "2026-01-01 00:00:00.000000", "کندهار", "77777777-0000-0000-0000-000000000003", 0 },
                    { "88888888-0000-0000-0000-000000000009", false, "fa", "22222222-0000-0000-0000-000000000003", "2026-01-01 00:00:00.000000", "قندهار", "77777777-0000-0000-0000-000000000003", 0 },
                    { "88888888-0000-0000-0000-000000000010", true, "en", "22222222-0000-0000-0000-000000000001", "2026-01-01 00:00:00.000000", "Balkh", "77777777-0000-0000-0000-000000000004", 0 },
                    { "88888888-0000-0000-0000-000000000011", false, "ps", "22222222-0000-0000-0000-000000000002", "2026-01-01 00:00:00.000000", "بلخ", "77777777-0000-0000-0000-000000000004", 0 },
                    { "88888888-0000-0000-0000-000000000012", false, "fa", "22222222-0000-0000-0000-000000000003", "2026-01-01 00:00:00.000000", "بلخ", "77777777-0000-0000-0000-000000000004", 0 }
                });

            migrationBuilder.InsertData(
                table: "RoleComponentPermissions",
                columns: new[] { "ComponentId", "RoleId", "CanCreate", "CanDelete", "CanRead", "CanUpdate", "CanView" },
                values: new object[,]
                {
                    { "55555555-0000-0000-0000-000000000001", "33333333-0000-0000-0000-000000000001", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000002", "33333333-0000-0000-0000-000000000001", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000003", "33333333-0000-0000-0000-000000000001", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000004", "33333333-0000-0000-0000-000000000001", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000005", "33333333-0000-0000-0000-000000000001", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000006", "33333333-0000-0000-0000-000000000001", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000007", "33333333-0000-0000-0000-000000000001", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000008", "33333333-0000-0000-0000-000000000001", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000009", "33333333-0000-0000-0000-000000000001", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000010", "33333333-0000-0000-0000-000000000001", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000011", "33333333-0000-0000-0000-000000000001", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000012", "33333333-0000-0000-0000-000000000001", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000013", "33333333-0000-0000-0000-000000000001", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000001", "33333333-0000-0000-0000-000000000002", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000002", "33333333-0000-0000-0000-000000000002", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000003", "33333333-0000-0000-0000-000000000002", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000004", "33333333-0000-0000-0000-000000000002", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000005", "33333333-0000-0000-0000-000000000002", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000006", "33333333-0000-0000-0000-000000000002", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000007", "33333333-0000-0000-0000-000000000002", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000008", "33333333-0000-0000-0000-000000000002", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000009", "33333333-0000-0000-0000-000000000002", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000010", "33333333-0000-0000-0000-000000000002", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000011", "33333333-0000-0000-0000-000000000002", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000012", "33333333-0000-0000-0000-000000000002", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000013", "33333333-0000-0000-0000-000000000002", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000001", "33333333-0000-0000-0000-000000000003", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000002", "33333333-0000-0000-0000-000000000003", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000003", "33333333-0000-0000-0000-000000000003", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000004", "33333333-0000-0000-0000-000000000003", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000005", "33333333-0000-0000-0000-000000000003", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000006", "33333333-0000-0000-0000-000000000003", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000007", "33333333-0000-0000-0000-000000000003", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000008", "33333333-0000-0000-0000-000000000003", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000009", "33333333-0000-0000-0000-000000000003", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000010", "33333333-0000-0000-0000-000000000003", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000011", "33333333-0000-0000-0000-000000000003", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000012", "33333333-0000-0000-0000-000000000003", false, false, false, false, false },
                    { "55555555-0000-0000-0000-000000000013", "33333333-0000-0000-0000-000000000003", false, false, false, false, false },
                    { "55555555-0000-0000-0000-000000000001", "33333333-0000-0000-0000-000000000004", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000002", "33333333-0000-0000-0000-000000000004", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000003", "33333333-0000-0000-0000-000000000004", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000004", "33333333-0000-0000-0000-000000000004", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000005", "33333333-0000-0000-0000-000000000004", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000006", "33333333-0000-0000-0000-000000000004", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000007", "33333333-0000-0000-0000-000000000004", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000008", "33333333-0000-0000-0000-000000000004", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000009", "33333333-0000-0000-0000-000000000004", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000010", "33333333-0000-0000-0000-000000000004", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000011", "33333333-0000-0000-0000-000000000004", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000012", "33333333-0000-0000-0000-000000000004", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000013", "33333333-0000-0000-0000-000000000004", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000001", "33333333-0000-0000-0000-000000000005", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000002", "33333333-0000-0000-0000-000000000005", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000003", "33333333-0000-0000-0000-000000000005", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000004", "33333333-0000-0000-0000-000000000005", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000005", "33333333-0000-0000-0000-000000000005", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000006", "33333333-0000-0000-0000-000000000005", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000007", "33333333-0000-0000-0000-000000000005", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000008", "33333333-0000-0000-0000-000000000005", true, false, true, true, true },
                    { "55555555-0000-0000-0000-000000000009", "33333333-0000-0000-0000-000000000005", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000010", "33333333-0000-0000-0000-000000000005", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000011", "33333333-0000-0000-0000-000000000005", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000012", "33333333-0000-0000-0000-000000000005", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000013", "33333333-0000-0000-0000-000000000005", false, false, false, false, false },
                    { "55555555-0000-0000-0000-000000000001", "33333333-0000-0000-0000-000000000006", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000002", "33333333-0000-0000-0000-000000000006", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000003", "33333333-0000-0000-0000-000000000006", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000004", "33333333-0000-0000-0000-000000000006", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000005", "33333333-0000-0000-0000-000000000006", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000006", "33333333-0000-0000-0000-000000000006", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000007", "33333333-0000-0000-0000-000000000006", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000008", "33333333-0000-0000-0000-000000000006", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000009", "33333333-0000-0000-0000-000000000006", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000010", "33333333-0000-0000-0000-000000000006", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000011", "33333333-0000-0000-0000-000000000006", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000012", "33333333-0000-0000-0000-000000000006", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000013", "33333333-0000-0000-0000-000000000006", false, false, false, false, false },
                    { "55555555-0000-0000-0000-000000000001", "33333333-0000-0000-0000-000000000007", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000002", "33333333-0000-0000-0000-000000000007", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000003", "33333333-0000-0000-0000-000000000007", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000004", "33333333-0000-0000-0000-000000000007", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000005", "33333333-0000-0000-0000-000000000007", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000006", "33333333-0000-0000-0000-000000000007", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000007", "33333333-0000-0000-0000-000000000007", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000008", "33333333-0000-0000-0000-000000000007", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000009", "33333333-0000-0000-0000-000000000007", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000010", "33333333-0000-0000-0000-000000000007", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000011", "33333333-0000-0000-0000-000000000007", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000012", "33333333-0000-0000-0000-000000000007", true, true, true, true, true },
                    { "55555555-0000-0000-0000-000000000013", "33333333-0000-0000-0000-000000000007", false, false, false, false, false },
                    { "55555555-0000-0000-0000-000000000001", "33333333-0000-0000-0000-000000000008", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000002", "33333333-0000-0000-0000-000000000008", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000003", "33333333-0000-0000-0000-000000000008", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000004", "33333333-0000-0000-0000-000000000008", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000005", "33333333-0000-0000-0000-000000000008", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000006", "33333333-0000-0000-0000-000000000008", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000007", "33333333-0000-0000-0000-000000000008", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000008", "33333333-0000-0000-0000-000000000008", true, false, true, true, true },
                    { "55555555-0000-0000-0000-000000000009", "33333333-0000-0000-0000-000000000008", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000010", "33333333-0000-0000-0000-000000000008", false, false, true, false, true },
                    { "55555555-0000-0000-0000-000000000011", "33333333-0000-0000-0000-000000000008", true, false, true, true, true },
                    { "55555555-0000-0000-0000-000000000012", "33333333-0000-0000-0000-000000000008", false, false, true, true, true },
                    { "55555555-0000-0000-0000-000000000013", "33333333-0000-0000-0000-000000000008", false, false, false, false, false }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId", "RoleName", "UserName" },
                values: new object[,]
                {
                    { "33333333-0000-0000-0000-000000000001", "44444444-0000-0000-0000-000000000001", "SuperAdmin", "superadmin@mainstore.com" },
                    { "33333333-0000-0000-0000-000000000002", "44444444-0000-0000-0000-000000000002", "ShopAdmin", "shopadmin@mainstore.com" },
                    { "33333333-0000-0000-0000-000000000003", "44444444-0000-0000-0000-000000000003", "InventoryManager", "inventorymanager@mainstore.com" },
                    { "33333333-0000-0000-0000-000000000004", "44444444-0000-0000-0000-000000000004", "Manager", "manager@mainstore.com" },
                    { "33333333-0000-0000-0000-000000000005", "44444444-0000-0000-0000-000000000005", "Staff", "staff@mainstore.com" },
                    { "33333333-0000-0000-0000-000000000006", "44444444-0000-0000-0000-000000000006", "Viewer", "viewer@mainstore.com" },
                    { "33333333-0000-0000-0000-000000000007", "44444444-0000-0000-0000-000000000007", "SalesManager", "salesmanager@mainstore.com" },
                    { "33333333-0000-0000-0000-000000000008", "44444444-0000-0000-0000-000000000008", "Cashier", "cashier@mainstore.com" },
                    { "33333333-0000-0000-0000-000000000002", "44444444-0000-0000-0000-000000000009", "ShopAdmin", "shopadmin@branchstore.com" },
                    { "33333333-0000-0000-0000-000000000003", "44444444-0000-0000-0000-000000000010", "InventoryManager", "inventorymanager@branchstore.com" },
                    { "33333333-0000-0000-0000-000000000004", "44444444-0000-0000-0000-000000000011", "Manager", "manager@branchstore.com" },
                    { "33333333-0000-0000-0000-000000000005", "44444444-0000-0000-0000-000000000012", "Staff", "staff@branchstore.com" },
                    { "33333333-0000-0000-0000-000000000006", "44444444-0000-0000-0000-000000000013", "Viewer", "viewer@branchstore.com" },
                    { "33333333-0000-0000-0000-000000000007", "44444444-0000-0000-0000-000000000014", "SalesManager", "salesmanager@branchstore.com" },
                    { "33333333-0000-0000-0000-000000000008", "44444444-0000-0000-0000-000000000015", "Cashier", "cashier@branchstore.com" },
                    { "33333333-0000-0000-0000-000000000002", "44444444-0000-0000-0000-000000000016", "ShopAdmin", "shopadmin@wasilshop.com" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address", "CreatedBy", "CreatedDate", "CustomerType", "DeletedAt", "DeletedBy", "DistrictId", "Email", "FatherName", "FirstName", "IsActive", "IsDeleted", "LastModifiedUtc", "LastName", "PhoneNumber", "ProvinceId", "ShopId", "ShopName", "TaxNumber", "UpdatedBy", "UpdatedDate", "Version" },
                values: new object[,]
                {
                    { "eeeeeeee-0000-0000-0000-000000000001", "123 Main St, Phnom Penh", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Individual", null, null, "99999999-0000-0000-0000-000000000001", "john.doe@email.com", "Smith", "John", true, false, "2026-01-01 00:00:00.000000", "Doe", "+855123456789", "77777777-0000-0000-0000-000000000001", "11111111-0000-0000-0000-000000000001", "Main Store", "TAX001", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "eeeeeeee-0000-0000-0000-000000000002", "456 Oak Ave, Phnom Penh", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Individual", null, null, "99999999-0000-0000-0000-000000000002", "jane.smith@email.com", "Johnson", "Jane", true, false, "2026-01-01 00:00:00.000000", "Smith", "+855987654321", "77777777-0000-0000-0000-000000000001", "11111111-0000-0000-0000-000000000001", "Main Store", "TAX002", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "eeeeeeee-0000-0000-0000-000000000003", "789 Pine Rd, Phnom Penh", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Enterprise", null, null, "99999999-0000-0000-0000-000000000003", "michael.brown@email.com", "Davis", "Michael", true, false, "2026-01-01 00:00:00.000000", "Brown", "+855555123456", "77777777-0000-0000-0000-000000000002", "11111111-0000-0000-0000-000000000001", "Main Store", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "eeeeeeee-0000-0000-0000-000000000004", "321 Elm St, Siem Reap", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Individual", null, null, "99999999-0000-0000-0000-000000000001", "sarah.wilson@email.com", "Miller", "Sarah", true, false, "2026-01-01 00:00:00.000000", "Wilson", "+855444987654", "77777777-0000-0000-0000-000000000003", "11111111-0000-0000-0000-000000000002", "Branch Store", "TAX003", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "eeeeeeee-0000-0000-0000-000000000005", "654 Maple Dr, Siem Reap", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Individual", null, null, "99999999-0000-0000-0000-000000000002", "david.taylor@email.com", "Anderson", "David", true, false, "2026-01-01 00:00:00.000000", "Taylor", "+855333456789", "77777777-0000-0000-0000-000000000003", "11111111-0000-0000-0000-000000000002", "Branch Store", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "eeeeeeee-0000-0000-0000-000000000006", "987 Cedar Ln, Siem Reap", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Enterprise", null, null, "99999999-0000-0000-0000-000000000003", "lisa.garcia@email.com", "Martinez", "Lisa", true, false, "2026-01-01 00:00:00.000000", "Garcia", "+855222123456", "77777777-0000-0000-0000-000000000004", "11111111-0000-0000-0000-000000000002", "Branch Store", "TAX004", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "eeeeeeee-0000-0000-0000-000000000007", "147 Birch St, Battambang", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Individual", null, null, "99999999-0000-0000-0000-000000000001", "robert.martinez@email.com", "Rodriguez", "Robert", true, false, "2026-01-01 00:00:00.000000", "Martinez", "+855111987654", "77777777-0000-0000-0000-000000000001", "11111111-0000-0000-0000-000000000003", "Warehouse", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "eeeeeeee-0000-0000-0000-000000000008", "258 Spruce Ave, Battambang", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Individual", null, null, "99999999-0000-0000-0000-000000000002", "emily.lopez@email.com", "Hernandez", "Emily", true, false, "2026-01-01 00:00:00.000000", "Lopez", "+855666456789", "77777777-0000-0000-0000-000000000002", "11111111-0000-0000-0000-000000000003", "Warehouse", "TAX005", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "eeeeeeee-0000-0000-0000-000000000009", "369 Fir Rd, Battambang", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Enterprise", null, null, "99999999-0000-0000-0000-000000000003", "james.gonzalez@email.com", "Perez", "James", true, false, "2026-01-01 00:00:00.000000", "Gonzalez", "+855777123456", "77777777-0000-0000-0000-000000000003", "11111111-0000-0000-0000-000000000003", "Warehouse", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "eeeeeeee-0000-0000-0000-000000000010", "741 Ash Dr, Battambang", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Individual", null, null, "99999999-0000-0000-0000-000000000001", "maria.rodriguez@email.com", "Sanchez", "Maria", true, false, "2026-01-01 00:00:00.000000", "Rodriguez", "+855888987654", "77777777-0000-0000-0000-000000000004", "11111111-0000-0000-0000-000000000003", "Warehouse", "TAX006", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 }
                });

            migrationBuilder.InsertData(
                table: "Product",
                columns: new[] { "Id", "Barcode", "BaseUnitId", "BaseUnitName", "CategoryId", "CategoryName", "ClientModifiedDate", "CreatedBy", "CreatedDate", "DeletedAt", "Description", "ImageUrl", "IsActive", "IsDeleted", "LastModifiedUtc", "Name", "ReorderPointBase", "ReorderQuantityBase", "SKU", "ShopId", "ShopName", "UpdatedBy", "UpdatedDate", "Version" },
                values: new object[,]
                {
                    { "cccccccc-0000-0000-0000-000000000001", "1234567890001", "aaaaaaaa-0000-0000-0000-000000000002", "Bottle", "bbbbbbbb-0000-0000-0000-000000000001", "Beverages", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Classic cola drink", null, true, false, "2026-01-01 00:00:00.000000", "Coca Cola 500ml", 0m, 0m, "COKE-500ML-001", "11111111-0000-0000-0000-000000000001", "Main Store", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000002", "1234567890002", "aaaaaaaa-0000-0000-0000-000000000002", "Bottle", "bbbbbbbb-0000-0000-0000-000000000001", "Beverages", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Cola soft drink", null, true, false, "2026-01-01 00:00:00.000000", "Pepsi 500ml", 0m, 0m, "PEPSI-500ML-002", "11111111-0000-0000-0000-000000000001", "Main Store", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000003", "1234567890003", "aaaaaaaa-0000-0000-0000-000000000002", "Bottle", "bbbbbbbb-0000-0000-0000-000000000001", "Beverages", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Pure drinking water", null, true, false, "2026-01-01 00:00:00.000000", "Mineral Water 1L", 0m, 0m, "WATER-1L-003", "11111111-0000-0000-0000-000000000002", "Branch Store", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000004", "1234567890004", "aaaaaaaa-0000-0000-0000-000000000003", "Pack", "bbbbbbbb-0000-0000-0000-000000000002", "Food Items", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Chocolate sandwich cookies", null, true, false, "2026-01-01 00:00:00.000000", "Oreo Biscuits", 0m, 0m, "OREO-PACK-004", "11111111-0000-0000-0000-000000000001", "Main Store", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000005", "1234567890005", "aaaaaaaa-0000-0000-0000-000000000003", "Pack", "bbbbbbbb-0000-0000-0000-000000000002", "Food Items", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Potato chips", null, true, false, "2026-01-01 00:00:00.000000", "Lay's Chips", 0m, 0m, "LAYS-PACK-005", "11111111-0000-0000-0000-000000000002", "Branch Store", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000006", "1234567890006", "aaaaaaaa-0000-0000-0000-000000000003", "Pack", "bbbbbbbb-0000-0000-0000-000000000002", "Food Items", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Quick meal noodles", null, true, false, "2026-01-01 00:00:00.000000", "Instant Noodles", 0m, 0m, "NOODLE-PACK-006", "11111111-0000-0000-0000-000000000003", "Warehouse", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000007", "1234567890007", "aaaaaaaa-0000-0000-0000-000000000001", "Piece", "bbbbbbbb-0000-0000-0000-000000000003", "Stationery", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "200 pages ruled notebook", null, true, false, "2026-01-01 00:00:00.000000", "A4 Notebook", 0m, 0m, "NOTE-A4-007", "11111111-0000-0000-0000-000000000001", "Main Store", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000008", "1234567890008", "aaaaaaaa-0000-0000-0000-000000000001", "Piece", "bbbbbbbb-0000-0000-0000-000000000003", "Stationery", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Ballpoint pen", null, true, false, "2026-01-01 00:00:00.000000", "Blue Pen", 0m, 0m, "PEN-BLUE-008", "11111111-0000-0000-0000-000000000002", "Branch Store", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000009", "1234567890009", "aaaaaaaa-0000-0000-0000-000000000004", "Box", "bbbbbbbb-0000-0000-0000-000000000003", "Stationery", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "12 pencils per box", null, true, false, "2026-01-01 00:00:00.000000", "Pencil Set", 0m, 0m, "PENCIL-BOX-009", "11111111-0000-0000-0000-000000000003", "Warehouse", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000010", "1234567890010", "aaaaaaaa-0000-0000-0000-000000000002", "Bottle", "bbbbbbbb-0000-0000-0000-000000000004", "Grocery", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Sunflower cooking oil", null, true, false, "2026-01-01 00:00:00.000000", "Cooking Oil 1L", 0m, 0m, "OIL-1L-010", "11111111-0000-0000-0000-000000000001", "Main Store", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000011", "1234567890011", "aaaaaaaa-0000-0000-0000-000000000007", "Kilogram", "bbbbbbbb-0000-0000-0000-000000000004", "Grocery", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Basmati rice", null, true, false, "2026-01-01 00:00:00.000000", "Rice 1kg", 0m, 0m, "RICE-1KG-011", "11111111-0000-0000-0000-000000000002", "Branch Store", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000012", "1234567890012", "aaaaaaaa-0000-0000-0000-000000000007", "Kilogram", "bbbbbbbb-0000-0000-0000-000000000004", "Grocery", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "White granulated sugar", null, true, false, "2026-01-01 00:00:00.000000", "Sugar 1kg", 0m, 0m, "SUGAR-1KG-012", "11111111-0000-0000-0000-000000000003", "Warehouse", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000013", "1234567890013", "aaaaaaaa-0000-0000-0000-000000000002", "Bottle", "bbbbbbbb-0000-0000-0000-000000000005", "Personal Care", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Hair care shampoo", null, true, false, "2026-01-01 00:00:00.000000", "Shampoo 400ml", 0m, 0m, "SHAMP-400ML-013", "11111111-0000-0000-0000-000000000001", "Main Store", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000014", "1234567890014", "aaaaaaaa-0000-0000-0000-000000000001", "Piece", "bbbbbbbb-0000-0000-0000-000000000005", "Personal Care", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Dental care paste", null, true, false, "2026-01-01 00:00:00.000000", "Toothpaste", 0m, 0m, "TOOTH-PASTE-014", "11111111-0000-0000-0000-000000000002", "Branch Store", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000015", "1234567890015", "aaaaaaaa-0000-0000-0000-000000000001", "Piece", "bbbbbbbb-0000-0000-0000-000000000006", "Electronics", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Type-C charging cable", null, true, false, "2026-01-01 00:00:00.000000", "USB Cable", 0m, 0m, "USB-CABLE-015", "11111111-0000-0000-0000-000000000001", "Main Store", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "cccccccc-0000-0000-0000-000000000016", "1234567890016", "aaaaaaaa-0000-0000-0000-000000000001", "Piece", "bbbbbbbb-0000-0000-0000-000000000006", "Electronics", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Fast charging adapter", null, true, false, "2026-01-01 00:00:00.000000", "Phone Charger", 0m, 0m, "CHARGER-016", "11111111-0000-0000-0000-000000000003", "Warehouse", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 }
                });

            migrationBuilder.InsertData(
                table: "RoleTaskPermissions",
                columns: new[] { "RoleId", "TaskId", "IsAllowed" },
                values: new object[,]
                {
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000001", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000002", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000003", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000004", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000005", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000006", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000007", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000008", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000009", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000010", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000011", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000012", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000013", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000014", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000015", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000016", true },
                    { "33333333-0000-0000-0000-000000000001", "66666666-0000-0000-0000-000000000017", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000001", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000002", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000003", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000004", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000005", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000006", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000007", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000008", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000009", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000010", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000011", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000012", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000013", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000014", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000015", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000016", true },
                    { "33333333-0000-0000-0000-000000000002", "66666666-0000-0000-0000-000000000017", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000001", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000002", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000003", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000004", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000005", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000006", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000007", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000008", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000009", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000010", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000011", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000012", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000013", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000014", true },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000015", false },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000016", false },
                    { "33333333-0000-0000-0000-000000000003", "66666666-0000-0000-0000-000000000017", false },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000001", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000002", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000003", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000004", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000005", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000006", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000007", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000008", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000009", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000010", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000011", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000012", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000013", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000014", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000015", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000016", true },
                    { "33333333-0000-0000-0000-000000000004", "66666666-0000-0000-0000-000000000017", true },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000001", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000002", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000003", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000004", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000005", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000006", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000007", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000008", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000009", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000010", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000011", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000012", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000013", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000014", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000015", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000016", false },
                    { "33333333-0000-0000-0000-000000000005", "66666666-0000-0000-0000-000000000017", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000001", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000002", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000003", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000004", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000005", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000006", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000007", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000008", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000009", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000010", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000011", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000012", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000013", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000014", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000015", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000016", false },
                    { "33333333-0000-0000-0000-000000000006", "66666666-0000-0000-0000-000000000017", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000001", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000002", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000003", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000004", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000005", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000006", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000007", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000008", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000009", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000010", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000011", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000012", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000013", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000014", false },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000015", true },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000016", true },
                    { "33333333-0000-0000-0000-000000000007", "66666666-0000-0000-0000-000000000017", true },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000001", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000002", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000003", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000004", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000005", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000006", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000007", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000008", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000009", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000010", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000011", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000012", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000013", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000014", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000015", true },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000016", false },
                    { "33333333-0000-0000-0000-000000000008", "66666666-0000-0000-0000-000000000017", true }
                });

            migrationBuilder.InsertData(
                table: "ShopOwner",
                columns: new[] { "Id", "Address", "ApplicationUserId", "CreatedBy", "CreatedDate", "DeletedAt", "DistrictId", "Email", "EndDate", "FirstName", "IsActive", "IsDeleted", "LastModifiedUtc", "LastName", "NationalIdCardNumber", "OwnershipPercentage", "PhoneNumber", "ProvinceId", "ShopId", "ShopName", "StartDate", "UpdatedBy", "UpdatedDate", "Version" },
                values: new object[,]
                {
                    { "ffffffff-0000-0000-0000-000000000001", "123 Main St", "44444444-0000-0000-0000-000000000001", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "john.doe@example.com", null, "John", true, false, "2026-01-01 00:00:00.000000", "Doe", "123456789", 100.0m, "+1234567890", null, "11111111-0000-0000-0000-000000000001", "Main Store", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "ffffffff-0000-0000-0000-000000000002", "456 Oak Ave", "44444444-0000-0000-0000-000000000002", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "jane.smith@example.com", null, "Jane", true, false, "2026-01-01 00:00:00.000000", "Smith", "987654321", 75.0m, "+0987654321", null, "11111111-0000-0000-0000-000000000002", "Branch Store", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "ffffffff-0000-0000-0000-000000000003", "789 Pine Rd", "44444444-0000-0000-0000-000000000004", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "bob.johnson@example.com", null, "Bob", true, false, "2026-01-01 00:00:00.000000", "Johnson", "555666777", 50.0m, "+1555666777", null, "11111111-0000-0000-0000-000000000003", "Warehouse", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "ffffffff-0000-0000-0000-000000000004", "Kabul Center", "44444444-0000-0000-0000-000000000016", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "wasil@wasilshop.com", null, "Wasil", true, false, "2026-01-01 00:00:00.000000", "Admin", "123456789", 100.0m, "+1234567890", null, "11111111-0000-0000-0000-000000000004", "Wasil Shop", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 }
                });

            migrationBuilder.InsertData(
                table: "ProductUnit",
                columns: new[] { "Id", "BaseUnitQuantity", "ClientModifiedDate", "CreatedBy", "CreatedDate", "DeletedAt", "IsDeleted", "LastModifiedUtc", "ProductId", "ProductName", "UnitName", "UnitOfMeasureId", "UpdatedBy", "UpdatedDate", "Version" },
                values: new object[,]
                {
                    { "dddddddd-0000-0000-0000-000000000001", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000001", "Coca Cola 500ml", "Bottle", "aaaaaaaa-0000-0000-0000-000000000002", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000002", 12m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000001", "Coca Cola 500ml", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000003", 24m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000001", "Coca Cola 500ml", "Carton", "aaaaaaaa-0000-0000-0000-000000000005", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000004", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000002", "Pepsi 500ml", "Bottle", "aaaaaaaa-0000-0000-0000-000000000002", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000005", 12m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000002", "Pepsi 500ml", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000006", 24m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000002", "Pepsi 500ml", "Carton", "aaaaaaaa-0000-0000-0000-000000000005", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000007", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000003", "Mineral Water 1L", "Bottle", "aaaaaaaa-0000-0000-0000-000000000002", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000008", 6m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000003", "Mineral Water 1L", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000009", 12m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000003", "Mineral Water 1L", "Carton", "aaaaaaaa-0000-0000-0000-000000000005", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000010", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000004", "Oreo Biscuits", "Pack", "aaaaaaaa-0000-0000-0000-000000000003", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000011", 12m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000004", "Oreo Biscuits", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000012", 48m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000004", "Oreo Biscuits", "Carton", "aaaaaaaa-0000-0000-0000-000000000005", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000013", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000005", "Lay's Chips", "Pack", "aaaaaaaa-0000-0000-0000-000000000003", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000014", 20m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000005", "Lay's Chips", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000015", 60m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000005", "Lay's Chips", "Carton", "aaaaaaaa-0000-0000-0000-000000000005", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000016", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000006", "Instant Noodles", "Pack", "aaaaaaaa-0000-0000-0000-000000000003", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000017", 24m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000006", "Instant Noodles", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000018", 72m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000006", "Instant Noodles", "Carton", "aaaaaaaa-0000-0000-0000-000000000005", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000019", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000007", "A4 Notebook", "Piece", "aaaaaaaa-0000-0000-0000-000000000001", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000020", 12m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000007", "A4 Notebook", "Dozen", "aaaaaaaa-0000-0000-0000-000000000010", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000021", 50m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000007", "A4 Notebook", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000022", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000008", "Blue Pen", "Piece", "aaaaaaaa-0000-0000-0000-000000000001", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000023", 12m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000008", "Blue Pen", "Dozen", "aaaaaaaa-0000-0000-0000-000000000010", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000024", 144m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000008", "Blue Pen", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000025", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000009", "Pencil Set", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000026", 20m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000009", "Pencil Set", "Carton", "aaaaaaaa-0000-0000-0000-000000000005", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000027", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000010", "Cooking Oil 1L", "Bottle", "aaaaaaaa-0000-0000-0000-000000000002", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000028", 12m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000010", "Cooking Oil 1L", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000029", 24m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000010", "Cooking Oil 1L", "Carton", "aaaaaaaa-0000-0000-0000-000000000005", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000030", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000011", "Rice 1kg", "Kilogram", "aaaaaaaa-0000-0000-0000-000000000007", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000031", 10m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000011", "Rice 1kg", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000032", 25m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000011", "Rice 1kg", "Carton", "aaaaaaaa-0000-0000-0000-000000000005", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000033", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000012", "Sugar 1kg", "Kilogram", "aaaaaaaa-0000-0000-0000-000000000007", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000034", 20m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000012", "Sugar 1kg", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000035", 50m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000012", "Sugar 1kg", "Carton", "aaaaaaaa-0000-0000-0000-000000000005", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000036", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000013", "Shampoo 400ml", "Bottle", "aaaaaaaa-0000-0000-0000-000000000002", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000037", 12m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000013", "Shampoo 400ml", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000038", 24m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000013", "Shampoo 400ml", "Carton", "aaaaaaaa-0000-0000-0000-000000000005", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000039", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000014", "Toothpaste", "Piece", "aaaaaaaa-0000-0000-0000-000000000001", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000040", 24m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000014", "Toothpaste", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000041", 72m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000014", "Toothpaste", "Carton", "aaaaaaaa-0000-0000-0000-000000000005", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000042", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000015", "USB Cable", "Piece", "aaaaaaaa-0000-0000-0000-000000000001", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000043", 50m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000015", "USB Cable", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000044", 200m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000015", "USB Cable", "Carton", "aaaaaaaa-0000-0000-0000-000000000005", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000045", 1m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000016", "Phone Charger", "Piece", "aaaaaaaa-0000-0000-0000-000000000001", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000046", 20m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000016", "Phone Charger", "Box", "aaaaaaaa-0000-0000-0000-000000000004", null, null, 0 },
                    { "dddddddd-0000-0000-0000-000000000047", 100m, null, null, null, null, false, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000016", "Phone Charger", "Carton", "aaaaaaaa-0000-0000-0000-000000000005", null, null, 0 }
                });

            migrationBuilder.InsertData(
                table: "ProductPrice",
                columns: new[] { "Id", "ClientModifiedDate", "CreatedBy", "CreatedDate", "DeletedAt", "EffectiveDate", "EndDate", "IsDeleted", "LastModifiedUtc", "ProductUnitId", "SellPrice", "UpdatedBy", "UpdatedDate", "Version" },
                values: new object[,]
                {
                    { "33333333-3333-0000-0000-000000000001", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000001", 160L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000002", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000002", 1920L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000003", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000003", 3840L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000004", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000004", 150L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000005", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000005", 1800L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000006", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000006", 3600L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000007", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000007", 90L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000008", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000008", 540L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000009", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000009", 1080L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000010", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000010", 270L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000011", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000011", 3240L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000012", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000012", 12960L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000013", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000013", 190L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000014", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000014", 3800L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000015", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000015", 11400L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000016", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000016", 130L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000017", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000017", 3120L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000018", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000018", 9360L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000019", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000019", 320L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000020", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000020", 3840L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000021", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000021", 16000L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000022", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000022", 55L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000023", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000023", 660L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000024", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000024", 7920L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000025", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000025", 420L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000026", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000026", 8400L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000027", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000027", 470L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000028", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000028", 5640L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000029", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000029", 11280L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000030", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000030", 300L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000031", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000031", 3000L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000032", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000032", 7500L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000033", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000033", 220L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000034", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000034", 4400L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000035", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000035", 11000L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000036", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000036", 370L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000037", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000037", 4440L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000038", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000038", 8880L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000039", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000039", 200L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000040", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000040", 4800L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000041", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000041", 14400L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000042", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000042", 270L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000043", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000043", 13500L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000044", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000044", 54000L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000045", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000045", 850L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000046", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000046", 17000L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "33333333-3333-0000-0000-000000000047", null, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "2026-01-01 00:00:00.000000", "dddddddd-0000-0000-0000-000000000047", 85000L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 }
                });

            migrationBuilder.InsertData(
                table: "StockBatch",
                columns: new[] { "Id", "BatchNumber", "CreatedBy", "CreatedDate", "ExpirationDate", "LastModifiedUtc", "ProductId", "ReceivedAtUtc", "ReceivedProductUnitId", "ReceivedQuantity", "ReceivedQuantityBase", "RemainingQuantityBase", "ShopId", "Status", "UnitCostBase", "UpdatedBy", "UpdatedDate", "Version" },
                values: new object[,]
                {
                    { "11111111-1111-0000-0000-000000000001", "CC-001", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000001", new DateTime(2025, 12, 22, 0, 0, 0, 0, DateTimeKind.Utc), "dddddddd-0000-0000-0000-000000000001", 100m, 100m, 100m, "11111111-0000-0000-0000-000000000001", "Active", 40000L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "11111111-1111-0000-0000-000000000002", "CC-002", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000001", new DateTime(2025, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), "dddddddd-0000-0000-0000-000000000001", 80m, 80m, 80m, "11111111-0000-0000-0000-000000000001", "Active", 42000L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "11111111-1111-0000-0000-000000000003", "OREO-101", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000004", new DateTime(2025, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), "dddddddd-0000-0000-0000-000000000010", 50m, 50m, 50m, "11111111-0000-0000-0000-000000000001", "Active", 25000L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "11111111-1111-0000-0000-000000000004", "NB-009", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "2026-01-01 00:00:00.000000", "cccccccc-0000-0000-0000-000000000007", new DateTime(2025, 12, 12, 0, 0, 0, 0, DateTimeKind.Utc), "dddddddd-0000-0000-0000-000000000019", 200m, 200m, 200m, "11111111-0000-0000-0000-000000000001", "Active", 120000L, null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 }
                });

            migrationBuilder.InsertData(
                table: "StockMovement",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "Direction", "LastModifiedUtc", "OccurredAtUtc", "OperationId", "ProductUnitId", "QuantityBase", "QuantityEntered", "Reason", "ReferenceId", "ReferenceType", "ShopId", "StockBatchId", "UpdatedBy", "UpdatedDate", "Version" },
                values: new object[,]
                {
                    { "22222222-2222-0000-0000-000000000001", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "In", "2026-01-01 00:00:00.000000", new DateTime(2025, 12, 22, 0, 0, 0, 0, DateTimeKind.Utc), "22222222-2222-0000-0000-000000000001", "dddddddd-0000-0000-0000-000000000001", 100m, 100m, "PurchaseReceipt", "11111111-1111-0000-0000-000000000001", "Seed", "11111111-0000-0000-0000-000000000001", "11111111-1111-0000-0000-000000000001", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "22222222-2222-0000-0000-000000000002", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "In", "2026-01-01 00:00:00.000000", new DateTime(2025, 12, 27, 0, 0, 0, 0, DateTimeKind.Utc), "22222222-2222-0000-0000-000000000002", "dddddddd-0000-0000-0000-000000000001", 80m, 80m, "PurchaseReceipt", "11111111-1111-0000-0000-000000000002", "Seed", "11111111-0000-0000-0000-000000000001", "11111111-1111-0000-0000-000000000002", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "22222222-2222-0000-0000-000000000003", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "In", "2026-01-01 00:00:00.000000", new DateTime(2025, 12, 17, 0, 0, 0, 0, DateTimeKind.Utc), "22222222-2222-0000-0000-000000000003", "dddddddd-0000-0000-0000-000000000010", 50m, 50m, "PurchaseReceipt", "11111111-1111-0000-0000-000000000003", "Seed", "11111111-0000-0000-0000-000000000001", "11111111-1111-0000-0000-000000000003", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 },
                    { "22222222-2222-0000-0000-000000000004", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "In", "2026-01-01 00:00:00.000000", new DateTime(2025, 12, 12, 0, 0, 0, 0, DateTimeKind.Utc), "22222222-2222-0000-0000-000000000004", "dddddddd-0000-0000-0000-000000000019", 200m, 200m, "PurchaseReceipt", "11111111-1111-0000-0000-000000000004", "Seed", "11111111-0000-0000-0000-000000000001", "11111111-1111-0000-0000-000000000004", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationComponents_Key",
                table: "ApplicationComponents",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationRefreshTokens_TokenHash",
                table: "ApplicationRefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationRefreshTokens_UserId_ExpiresAtUtc",
                table: "ApplicationRefreshTokens",
                columns: new[] { "UserId", "ExpiresAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationTasks_ComponentId",
                table: "ApplicationTasks",
                column: "ComponentId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationTasks_Key",
                table: "ApplicationTasks",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AppLogs_CreatedAt",
                table: "AppLogs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AppLogs_Level",
                table: "AppLogs",
                column: "Level");

            migrationBuilder.CreateIndex(
                name: "IX_AppLogs_UserId",
                table: "AppLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_Email",
                table: "AspNetUsers",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_LanguageId",
                table: "AspNetUsers",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_ShopId",
                table: "AspNetUsers",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_UserName",
                table: "AspNetUsers",
                column: "UserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Category_CreatedBy",
                table: "Category",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Category_UpdatedBy",
                table: "Category",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "UX_Category_ShopId_Name",
                table: "Category",
                columns: new[] { "ShopId", "Name" },
                unique: true,
                filter: "NOT \"IsDeleted\"");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CreatedBy",
                table: "Customers",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_DeletedBy",
                table: "Customers",
                column: "DeletedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_DistrictId",
                table: "Customers",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Email",
                table: "Customers",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_IsActive",
                table: "Customers",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_IsDeleted",
                table: "Customers",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_ProvinceId",
                table: "Customers",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_ShopId",
                table: "Customers",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_TaxNumber",
                table: "Customers",
                column: "TaxNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_UpdatedBy",
                table: "Customers",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Districts_CreatedBy",
                table: "Districts",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Districts_ProvinceId",
                table: "Districts",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Districts_UpdatedBy",
                table: "Districts",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_IdempotencyRecord_CreatedBy",
                table: "IdempotencyRecord",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_IdempotencyRecord_UpdatedBy",
                table: "IdempotencyRecord",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "UX_IdempotencyRecord_Actor_Scope_Key",
                table: "IdempotencyRecord",
                columns: new[] { "ActorId", "Scope", "Key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Languages_Code",
                table: "Languages",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoanAccount_CreatedBy",
                table: "LoanAccount",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_LoanAccount_CustomerId",
                table: "LoanAccount",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_LoanAccount_SaleId",
                table: "LoanAccount",
                column: "SaleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoanAccount_ShopId",
                table: "LoanAccount",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_LoanAccount_UpdatedBy",
                table: "LoanAccount",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_LoanAccountPayment_CreatedBy",
                table: "LoanAccountPayment",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_LoanAccountPayment_LoanAccountId",
                table: "LoanAccountPayment",
                column: "LoanAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_LoanAccountPayment_UpdatedBy",
                table: "LoanAccountPayment",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_LocalizedTextTranslation_LanguageId",
                table: "LocalizedTextTranslation",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_LocalizedTextTranslation_LocalizedTextId_LanguageId",
                table: "LocalizedTextTranslation",
                columns: new[] { "LocalizedTextId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Product_BaseUnitId",
                table: "Product",
                column: "BaseUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_CategoryId",
                table: "Product",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_CreatedBy",
                table: "Product",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Product_UpdatedBy",
                table: "Product",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "UX_Product_ShopId_Barcode_Active",
                table: "Product",
                columns: new[] { "ShopId", "Barcode" },
                unique: true,
                filter: "NOT \"IsDeleted\" AND \"Barcode\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Product_ShopId_SKU_Active",
                table: "Product",
                columns: new[] { "ShopId", "SKU" },
                unique: true,
                filter: "NOT \"IsDeleted\" AND \"SKU\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrice_CreatedBy",
                table: "ProductPrice",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrice_ProductUnitId_EffectiveDate",
                table: "ProductPrice",
                columns: new[] { "ProductUnitId", "EffectiveDate" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductPrice_UpdatedBy",
                table: "ProductPrice",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUnit_CreatedBy",
                table: "ProductUnit",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUnit_UnitOfMeasureId",
                table: "ProductUnit",
                column: "UnitOfMeasureId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUnit_UpdatedBy",
                table: "ProductUnit",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Provinces_CreatedBy",
                table: "Provinces",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Provinces_UpdatedBy",
                table: "Provinces",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ProvinceTranslations_LanguageId",
                table: "ProvinceTranslations",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_ProvinceTranslations_ProvinceId_LanguageId",
                table: "ProvinceTranslations",
                columns: new[] { "ProvinceId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrder_CreatedBy",
                table: "PurchaseOrder",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrder_OrderedAtUtc",
                table: "PurchaseOrder",
                column: "OrderedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrder_ShopId",
                table: "PurchaseOrder",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrder_ShopId_ReferenceNumber",
                table: "PurchaseOrder",
                columns: new[] { "ShopId", "ReferenceNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrder_Status",
                table: "PurchaseOrder",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrder_SupplierId",
                table: "PurchaseOrder",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrder_UpdatedBy",
                table: "PurchaseOrder",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderLine_CreatedBy",
                table: "PurchaseOrderLine",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderLine_ProductId",
                table: "PurchaseOrderLine",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderLine_ProductUnitId",
                table: "PurchaseOrderLine",
                column: "ProductUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderLine_ProductUnitId_ProductId",
                table: "PurchaseOrderLine",
                columns: new[] { "ProductUnitId", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderLine_PurchaseOrderId",
                table: "PurchaseOrderLine",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderLine_UpdatedBy",
                table: "PurchaseOrderLine",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_RoleComponentPermissions_ComponentId",
                table: "RoleComponentPermissions",
                column: "ComponentId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleTaskPermissions_TaskId",
                table: "RoleTaskPermissions",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Sale_CreatedBy",
                table: "Sale",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Sale_CustomerId",
                table: "Sale",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Sale_PaymentType",
                table: "Sale",
                column: "PaymentType");

            migrationBuilder.CreateIndex(
                name: "IX_Sale_SaleDateUtc",
                table: "Sale",
                column: "SaleDateUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Sale_ShopId",
                table: "Sale",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Sale_Status",
                table: "Sale",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Sale_UpdatedBy",
                table: "Sale",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SaleLine_CreatedBy",
                table: "SaleLine",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SaleLine_ProductId",
                table: "SaleLine",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleLine_ProductUnitId",
                table: "SaleLine",
                column: "ProductUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleLine_ProductUnitId_ProductId",
                table: "SaleLine",
                columns: new[] { "ProductUnitId", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_SaleLine_SaleId",
                table: "SaleLine",
                column: "SaleId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleLine_UpdatedBy",
                table: "SaleLine",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Shop_CreatedBy",
                table: "Shop",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Shop_UpdatedBy",
                table: "Shop",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ShopOwner_ApplicationUserId",
                table: "ShopOwner",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ShopOwner_CreatedBy",
                table: "ShopOwner",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ShopOwner_DistrictId",
                table: "ShopOwner",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_ShopOwner_IsActive",
                table: "ShopOwner",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ShopOwner_ProvinceId",
                table: "ShopOwner",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_ShopOwner_ShopId",
                table: "ShopOwner",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_ShopOwner_UpdatedBy",
                table: "ShopOwner",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockBatch_BatchNumber",
                table: "StockBatch",
                column: "BatchNumber");

            migrationBuilder.CreateIndex(
                name: "IX_StockBatch_CreatedBy",
                table: "StockBatch",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockBatch_ExpirationDate",
                table: "StockBatch",
                column: "ExpirationDate");

            migrationBuilder.CreateIndex(
                name: "IX_StockBatch_ProductId",
                table: "StockBatch",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StockBatch_ProductId_ShopId",
                table: "StockBatch",
                columns: new[] { "ProductId", "ShopId" });

            migrationBuilder.CreateIndex(
                name: "IX_StockBatch_ReceivedAtUtc",
                table: "StockBatch",
                column: "ReceivedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_StockBatch_ReceivedProductUnitId",
                table: "StockBatch",
                column: "ReceivedProductUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_StockBatch_ReceivedProductUnitId_ProductId",
                table: "StockBatch",
                columns: new[] { "ReceivedProductUnitId", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_StockBatch_ShopId",
                table: "StockBatch",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_StockBatch_Status",
                table: "StockBatch",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_StockBatch_UpdatedBy",
                table: "StockBatch",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockCountLine_CreatedBy",
                table: "StockCountLine",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockCountLine_StockBatchId",
                table: "StockCountLine",
                column: "StockBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_StockCountLine_StockCountSessionId_StockBatchId",
                table: "StockCountLine",
                columns: new[] { "StockCountSessionId", "StockBatchId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockCountLine_UpdatedBy",
                table: "StockCountLine",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockCountSession_CreatedBy",
                table: "StockCountSession",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockCountSession_ShopId",
                table: "StockCountSession",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_StockCountSession_StartedAtUtc",
                table: "StockCountSession",
                column: "StartedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_StockCountSession_Status",
                table: "StockCountSession",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_StockCountSession_UpdatedBy",
                table: "StockCountSession",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovement_CreatedBy",
                table: "StockMovement",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovement_OccurredAtUtc",
                table: "StockMovement",
                column: "OccurredAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovement_OperationId",
                table: "StockMovement",
                column: "OperationId");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovement_ProductUnitId",
                table: "StockMovement",
                column: "ProductUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovement_ReferenceType_ReferenceId",
                table: "StockMovement",
                columns: new[] { "ReferenceType", "ReferenceId" });

            migrationBuilder.CreateIndex(
                name: "IX_StockMovement_ShopId",
                table: "StockMovement",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovement_StockBatchId",
                table: "StockMovement",
                column: "StockBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_StockMovement_StockBatchId_ShopId",
                table: "StockMovement",
                columns: new[] { "StockBatchId", "ShopId" });

            migrationBuilder.CreateIndex(
                name: "IX_StockMovement_UpdatedBy",
                table: "StockMovement",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_CreatedBy",
                table: "Supplier",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_UpdatedBy",
                table: "Supplier",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "UX_Supplier_ShopId_Name_Active",
                table: "Supplier",
                columns: new[] { "ShopId", "Name" },
                unique: true,
                filter: "NOT \"IsDeleted\"");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayable_CreatedBy",
                table: "SupplierPayable",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayable_PurchaseOrderId",
                table: "SupplierPayable",
                column: "PurchaseOrderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayable_ShopId_SupplierId",
                table: "SupplierPayable",
                columns: new[] { "ShopId", "SupplierId" });

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayable_SupplierId",
                table: "SupplierPayable",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayable_UpdatedBy",
                table: "SupplierPayable",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayableEntry_CreatedBy",
                table: "SupplierPayableEntry",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayableEntry_ShopId_OperationId",
                table: "SupplierPayableEntry",
                columns: new[] { "ShopId", "OperationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayableEntry_SupplierPayableId",
                table: "SupplierPayableEntry",
                column: "SupplierPayableId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayableEntry_UpdatedBy",
                table: "SupplierPayableEntry",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayment_CreatedBy",
                table: "SupplierPayment",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayment_ShopId_SupplierId_PaidAtUtc",
                table: "SupplierPayment",
                columns: new[] { "ShopId", "SupplierId", "PaidAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayment_SupplierId",
                table: "SupplierPayment",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayment_UpdatedBy",
                table: "SupplierPayment",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPaymentAllocation_CreatedBy",
                table: "SupplierPaymentAllocation",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPaymentAllocation_SupplierPayableId",
                table: "SupplierPaymentAllocation",
                column: "SupplierPayableId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPaymentAllocation_SupplierPaymentId_SupplierPayable~",
                table: "SupplierPaymentAllocation",
                columns: new[] { "SupplierPaymentId", "SupplierPayableId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPaymentAllocation_UpdatedBy",
                table: "SupplierPaymentAllocation",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_UnitOfMeasure_CreatedBy",
                table: "UnitOfMeasure",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_UnitOfMeasure_UpdatedBy",
                table: "UnitOfMeasure",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "UX_UnitOfMeasure_Name_Active",
                table: "UnitOfMeasure",
                column: "Name",
                unique: true,
                filter: "NOT \"IsDeleted\"");

            migrationBuilder.CreateIndex(
                name: "UX_UnitOfMeasure_Symbol_Active",
                table: "UnitOfMeasure",
                column: "Symbol",
                unique: true,
                filter: "NOT \"IsDeleted\" AND \"Symbol\" IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationRefreshTokens_AspNetUsers_UserId",
                table: "ApplicationRefreshTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppLogs_AspNetUsers_UserId",
                table: "AppLogs",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Shop_ShopId",
                table: "AspNetUsers",
                column: "ShopId",
                principalTable: "Shop",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Shop_AspNetUsers_CreatedBy",
                table: "Shop");

            migrationBuilder.DropForeignKey(
                name: "FK_Shop_AspNetUsers_UpdatedBy",
                table: "Shop");

            migrationBuilder.DropTable(
                name: "ApplicationRefreshTokens");

            migrationBuilder.DropTable(
                name: "AppLogs");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "IdempotencyRecord");

            migrationBuilder.DropTable(
                name: "LoanAccountPayment");

            migrationBuilder.DropTable(
                name: "LocalizedTextTranslation");

            migrationBuilder.DropTable(
                name: "ProductPrice");

            migrationBuilder.DropTable(
                name: "ProvinceTranslations");

            migrationBuilder.DropTable(
                name: "PurchaseOrderLine");

            migrationBuilder.DropTable(
                name: "RoleComponentPermissions");

            migrationBuilder.DropTable(
                name: "RoleTaskPermissions");

            migrationBuilder.DropTable(
                name: "SaleLine");

            migrationBuilder.DropTable(
                name: "ShopOwner");

            migrationBuilder.DropTable(
                name: "StockCountLine");

            migrationBuilder.DropTable(
                name: "StockMovement");

            migrationBuilder.DropTable(
                name: "SupplierPayableEntry");

            migrationBuilder.DropTable(
                name: "SupplierPaymentAllocation");

            migrationBuilder.DropTable(
                name: "LoanAccount");

            migrationBuilder.DropTable(
                name: "LocalizedText");

            migrationBuilder.DropTable(
                name: "ApplicationTasks");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "StockCountSession");

            migrationBuilder.DropTable(
                name: "StockBatch");

            migrationBuilder.DropTable(
                name: "SupplierPayable");

            migrationBuilder.DropTable(
                name: "SupplierPayment");

            migrationBuilder.DropTable(
                name: "Sale");

            migrationBuilder.DropTable(
                name: "ApplicationComponents");

            migrationBuilder.DropTable(
                name: "ProductUnit");

            migrationBuilder.DropTable(
                name: "PurchaseOrder");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Product");

            migrationBuilder.DropTable(
                name: "Supplier");

            migrationBuilder.DropTable(
                name: "Districts");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "UnitOfMeasure");

            migrationBuilder.DropTable(
                name: "Provinces");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.DropTable(
                name: "Shop");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ErpsoftwareTution.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate_Fresh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CountryMasters",
                columns: table => new
                {
                    CountryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Active = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CountryMasters", x => x.CountryId);
                });

            migrationBuilder.CreateTable(
                name: "SuperBackoffices",
                columns: table => new
                {
                    SuperBAckId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuperBackoffices", x => x.SuperBAckId);
                });

            migrationBuilder.CreateTable(
                name: "Tuitionmasters",
                columns: table => new
                {
                    TuitionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TuitionName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    OwnerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContactNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Logo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Website = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<int>(type: "int", nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    Country = table.Column<int>(type: "int", nullable: false),
                    RegistrationNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tuitionmasters", x => x.TuitionId);
                });

            migrationBuilder.CreateTable(
                name: "StateMasters",
                columns: table => new
                {
                    StateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StateMasters", x => x.StateId);
                    table.ForeignKey(
                        name: "FK_StateMasters_CountryMasters_CountryId",
                        column: x => x.CountryId,
                        principalTable: "CountryMasters",
                        principalColumn: "CountryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Adminlogins",
                columns: table => new
                {
                    AdminId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TuitionId = table.Column<int>(type: "int", nullable: false),
                    Admintype = table.Column<int>(type: "int", nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Adminlogins", x => x.AdminId);
                    table.ForeignKey(
                        name: "FK_Adminlogins_Tuitionmasters_TuitionId",
                        column: x => x.TuitionId,
                        principalTable: "Tuitionmasters",
                        principalColumn: "TuitionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Batchtimeassigns",
                columns: table => new
                {
                    BatchTimeid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Batchid = table.Column<int>(type: "int", nullable: true),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    TimeZoneId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TuitionId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Batchtimeassigns", x => x.BatchTimeid);
                    table.ForeignKey(
                        name: "FK_Batchtimeassigns_Tuitionmasters_TuitionId",
                        column: x => x.TuitionId,
                        principalTable: "Tuitionmasters",
                        principalColumn: "TuitionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClassMasters",
                columns: table => new
                {
                    classmasterid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    classname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    classorder = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<int>(type: "int", nullable: false),
                    createdAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TuitionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassMasters", x => x.classmasterid);
                    table.ForeignKey(
                        name: "FK_ClassMasters_Tuitionmasters_TuitionId",
                        column: x => x.TuitionId,
                        principalTable: "Tuitionmasters",
                        principalColumn: "TuitionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Coursess",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TuitionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coursess", x => x.CourseId);
                    table.ForeignKey(
                        name: "FK_Coursess_Tuitionmasters_TuitionId",
                        column: x => x.TuitionId,
                        principalTable: "Tuitionmasters",
                        principalColumn: "TuitionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CreateCoursess",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Coursecode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TuitionId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreateCoursess", x => x.CourseId);
                    table.ForeignKey(
                        name: "FK_CreateCoursess_Tuitionmasters_TuitionId",
                        column: x => x.TuitionId,
                        principalTable: "Tuitionmasters",
                        principalColumn: "TuitionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Createtimetables",
                columns: table => new
                {
                    TimetableId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Timetableday = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Batchid = table.Column<int>(type: "int", nullable: true),
                    TuitionId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Createtimetables", x => x.TimetableId);
                    table.ForeignKey(
                        name: "FK_Createtimetables_Tuitionmasters_TuitionId",
                        column: x => x.TuitionId,
                        principalTable: "Tuitionmasters",
                        principalColumn: "TuitionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Subjectmasters",
                columns: table => new
                {
                    subjectId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    subjectName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    subjectcode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Active = table.Column<int>(type: "int", nullable: false),
                    TuitionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjectmasters", x => x.subjectId);
                    table.ForeignKey(
                        name: "FK_Subjectmasters_Tuitionmasters_TuitionId",
                        column: x => x.TuitionId,
                        principalTable: "Tuitionmasters",
                        principalColumn: "TuitionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Subjectterachermappings",
                columns: table => new
                {
                    MappingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Batchid = table.Column<int>(type: "int", nullable: true),
                    TeacherId = table.Column<int>(type: "int", nullable: true),
                    subjectId = table.Column<int>(type: "int", nullable: true),
                    TuitionId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjectterachermappings", x => x.MappingId);
                    table.ForeignKey(
                        name: "FK_Subjectterachermappings_Tuitionmasters_TuitionId",
                        column: x => x.TuitionId,
                        principalTable: "Tuitionmasters",
                        principalColumn: "TuitionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Teachermasters",
                columns: table => new
                {
                    TeacherId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FatherOrSpouseName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProfileImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameOnIdCard = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Designation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JoiningDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RfidCardNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AlternateNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddressLine1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddressLine2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryId = table.Column<int>(type: "int", nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    CityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalOrTaxId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankHolderName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IfscOrSwiftCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IbanNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NomineeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NomineeRelation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastLoginDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Active = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TuitionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teachermasters", x => x.TeacherId);
                    table.ForeignKey(
                        name: "FK_Teachermasters_Tuitionmasters_TuitionId",
                        column: x => x.TuitionId,
                        principalTable: "Tuitionmasters",
                        principalColumn: "TuitionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BatchMasters",
                columns: table => new
                {
                    Batchid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherId = table.Column<int>(type: "int", nullable: true),
                    classmasterid = table.Column<int>(type: "int", nullable: false),
                    TuitionId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BatchMasters", x => x.Batchid);
                    table.ForeignKey(
                        name: "FK_BatchMasters_ClassMasters_classmasterid",
                        column: x => x.classmasterid,
                        principalTable: "ClassMasters",
                        principalColumn: "classmasterid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BatchMasters_Tuitionmasters_TuitionId",
                        column: x => x.TuitionId,
                        principalTable: "Tuitionmasters",
                        principalColumn: "TuitionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentRegistrations",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    classmasterid = table.Column<int>(type: "int", nullable: true),
                    TuitionId = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchoolName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Board = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ProfileImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentRegistrations", x => x.StudentId);
                    table.ForeignKey(
                        name: "FK_StudentRegistrations_ClassMasters_classmasterid",
                        column: x => x.classmasterid,
                        principalTable: "ClassMasters",
                        principalColumn: "classmasterid");
                    table.ForeignKey(
                        name: "FK_StudentRegistrations_Tuitionmasters_TuitionId",
                        column: x => x.TuitionId,
                        principalTable: "Tuitionmasters",
                        principalColumn: "TuitionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PdfNotess",
                columns: table => new
                {
                    PdfNoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    CreateCoursesCourseId = table.Column<int>(type: "int", nullable: true),
                    TuitionId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PdfNotess", x => x.PdfNoteId);
                    table.ForeignKey(
                        name: "FK_PdfNotess_CreateCoursess_CreateCoursesCourseId",
                        column: x => x.CreateCoursesCourseId,
                        principalTable: "CreateCoursess",
                        principalColumn: "CourseId");
                    table.ForeignKey(
                        name: "FK_PdfNotess_Tuitionmasters_TuitionId",
                        column: x => x.TuitionId,
                        principalTable: "Tuitionmasters",
                        principalColumn: "TuitionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UploadCoursevideoss",
                columns: table => new
                {
                    courseVideoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VideoTitle = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    VideoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    VideoDuration = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsFreePreview = table.Column<bool>(type: "bit", nullable: false),
                    courseId = table.Column<int>(type: "int", nullable: false),
                    CreateCoursesCourseId = table.Column<int>(type: "int", nullable: true),
                    TuitionId = table.Column<int>(type: "int", nullable: false),
                    Active = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UploadCoursevideoss", x => x.courseVideoId);
                    table.ForeignKey(
                        name: "FK_UploadCoursevideoss_CreateCoursess_CreateCoursesCourseId",
                        column: x => x.CreateCoursesCourseId,
                        principalTable: "CreateCoursess",
                        principalColumn: "CourseId");
                    table.ForeignKey(
                        name: "FK_UploadCoursevideoss_Tuitionmasters_TuitionId",
                        column: x => x.TuitionId,
                        principalTable: "Tuitionmasters",
                        principalColumn: "TuitionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentEnrollments",
                columns: table => new
                {
                    EnrollmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    BatchId = table.Column<int>(type: "int", nullable: false),
                    TuitionId = table.Column<int>(type: "int", nullable: false),
                    EnrollmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalFees = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentEnrollments", x => x.EnrollmentId);
                    table.ForeignKey(
                        name: "FK_StudentEnrollments_BatchMasters_BatchId",
                        column: x => x.BatchId,
                        principalTable: "BatchMasters",
                        principalColumn: "Batchid");
                    table.ForeignKey(
                        name: "FK_StudentEnrollments_StudentRegistrations_StudentId",
                        column: x => x.StudentId,
                        principalTable: "StudentRegistrations",
                        principalColumn: "StudentId");
                    table.ForeignKey(
                        name: "FK_StudentEnrollments_Tuitionmasters_TuitionId",
                        column: x => x.TuitionId,
                        principalTable: "Tuitionmasters",
                        principalColumn: "TuitionId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Adminlogins_TuitionId",
                table: "Adminlogins",
                column: "TuitionId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchMasters_classmasterid",
                table: "BatchMasters",
                column: "classmasterid");

            migrationBuilder.CreateIndex(
                name: "IX_BatchMasters_TuitionId",
                table: "BatchMasters",
                column: "TuitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Batchtimeassigns_TuitionId",
                table: "Batchtimeassigns",
                column: "TuitionId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassMasters_TuitionId",
                table: "ClassMasters",
                column: "TuitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Coursess_TuitionId",
                table: "Coursess",
                column: "TuitionId");

            migrationBuilder.CreateIndex(
                name: "IX_CreateCoursess_TuitionId",
                table: "CreateCoursess",
                column: "TuitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Createtimetables_TuitionId",
                table: "Createtimetables",
                column: "TuitionId");

            migrationBuilder.CreateIndex(
                name: "IX_PdfNotess_CreateCoursesCourseId",
                table: "PdfNotess",
                column: "CreateCoursesCourseId");

            migrationBuilder.CreateIndex(
                name: "IX_PdfNotess_TuitionId",
                table: "PdfNotess",
                column: "TuitionId");

            migrationBuilder.CreateIndex(
                name: "IX_StateMasters_CountryId",
                table: "StateMasters",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentEnrollments_BatchId",
                table: "StudentEnrollments",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentEnrollments_StudentId",
                table: "StudentEnrollments",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentEnrollments_TuitionId",
                table: "StudentEnrollments",
                column: "TuitionId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentRegistrations_classmasterid",
                table: "StudentRegistrations",
                column: "classmasterid");

            migrationBuilder.CreateIndex(
                name: "IX_StudentRegistrations_TuitionId",
                table: "StudentRegistrations",
                column: "TuitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Subjectmasters_TuitionId",
                table: "Subjectmasters",
                column: "TuitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Subjectterachermappings_TuitionId",
                table: "Subjectterachermappings",
                column: "TuitionId");

            migrationBuilder.CreateIndex(
                name: "IX_Teachermasters_TuitionId",
                table: "Teachermasters",
                column: "TuitionId");

            migrationBuilder.CreateIndex(
                name: "IX_UploadCoursevideoss_CreateCoursesCourseId",
                table: "UploadCoursevideoss",
                column: "CreateCoursesCourseId");

            migrationBuilder.CreateIndex(
                name: "IX_UploadCoursevideoss_TuitionId",
                table: "UploadCoursevideoss",
                column: "TuitionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Adminlogins");

            migrationBuilder.DropTable(
                name: "Batchtimeassigns");

            migrationBuilder.DropTable(
                name: "Coursess");

            migrationBuilder.DropTable(
                name: "Createtimetables");

            migrationBuilder.DropTable(
                name: "PdfNotess");

            migrationBuilder.DropTable(
                name: "StateMasters");

            migrationBuilder.DropTable(
                name: "StudentEnrollments");

            migrationBuilder.DropTable(
                name: "Subjectmasters");

            migrationBuilder.DropTable(
                name: "Subjectterachermappings");

            migrationBuilder.DropTable(
                name: "SuperBackoffices");

            migrationBuilder.DropTable(
                name: "Teachermasters");

            migrationBuilder.DropTable(
                name: "UploadCoursevideoss");

            migrationBuilder.DropTable(
                name: "CountryMasters");

            migrationBuilder.DropTable(
                name: "BatchMasters");

            migrationBuilder.DropTable(
                name: "StudentRegistrations");

            migrationBuilder.DropTable(
                name: "CreateCoursess");

            migrationBuilder.DropTable(
                name: "ClassMasters");

            migrationBuilder.DropTable(
                name: "Tuitionmasters");
        }
    }
}

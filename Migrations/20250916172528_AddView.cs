using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF03.Migrations
{
    /// <inheritdoc />
    public partial class AddView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"create	view  StudentsDepartment 
                                   with encryption
                                   as
                                   select Student.FName , Student.LName , Department.Name
                                   from Department left join Student
                                   on Department.Id = Student.DepartmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"drop view  StudentsDepartment");
        }
    }
}

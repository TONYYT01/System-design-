using System.Data;

namespace EmployeeApp.Models
{
    public class Employee
    {
        public int EmployeeId{get;set;}
        public string EmployeeName{get;set;}="";
        public int EmployeeAge{get;set;}
        public string EmployeePhone{get;set;}="";

        public DateTime CreatedAt{get;set;}
        public DateTime UpdatedAt{get;set;}
    }
}
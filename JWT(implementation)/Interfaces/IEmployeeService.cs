using Jwtimplementation.Models;

namespace JWT_implementation_.Interfaces
{
    public interface IEmployeeService
    {
        public List<Employee>GetEmployeeDetails(int id);//get all details
        public Employee GetEmployee(int id);    //get perticular detail with id
        public Employee AddEmployee(Employee employee); // post 
        public Employee UpdateEmployee(Employee employee);  //put
        public bool DeleteEmployee(int id); //delete
        List<Employee> GetEmployeeDetails();
    }
}

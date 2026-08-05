using Microsoft.AspNetCore.Mvc;
using WebAppMVcDover.Models;
using Microsoft.Data.SqlClient;

namespace WebAppMVcDover.Controllers
{
    public class EmpController : Controller
    {
        [HttpGet]
        public IActionResult AddEmp()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddEmp(EmpModel data)
        {
            if (!ModelState.IsValid)
            {
                return View(data);
            }
            // here ill write ADO Logic to insert data into database

            using (SqlConnection con= new SqlConnection("Data Source=DESKTOP-3821QJB;Initial catalog=db_dover;Integrated Security=true;TrustServerCertificate=true"))
            {
                con.Open();
                // Insert ops
                SqlCommand cmd = new SqlCommand("Insert into Emp(Ename,Email,Password,Dob) values(@Ename,@Email,@Password,@Dob)", con);
                cmd.Parameters.AddWithValue("@Ename", data.EmpName);
                cmd.Parameters.AddWithValue("@Email", data.EmpEmail);
                cmd.Parameters.AddWithValue("@Password", data.Password);
                cmd.Parameters.AddWithValue("@Dob", data.Dob);
                cmd.ExecuteNonQuery();// insert the data
                con.Close();
            }
            
            
            return View();
        }
    }
}

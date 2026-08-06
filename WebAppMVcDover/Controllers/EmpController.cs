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

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-3821QJB;Initial catalog=db_dover;Integrated Security=true;TrustServerCertificate=true"))
            {
                con.Open();
                // Insert ops
                SqlCommand cmd = new SqlCommand("Insert into Emp(Ename,Email,Password,Dob) values(@Ename,@Email,@Password,@Dob)", con);
                cmd.Parameters.AddWithValue("@Ename", data.EmpName);
                cmd.Parameters.AddWithValue("@Email", data.EmpEmail);
                cmd.Parameters.AddWithValue("@Password", data.Password);
                cmd.Parameters.AddWithValue("@Dob", data.Dob);
                int res = cmd.ExecuteNonQuery();// insert the data
                //1 0
                if (res > 0)
                {
                    return RedirectToAction("UsersList");
                }
                con.Close();
            }


            return View();
        }

        [HttpGet]// on load
        public IActionResult UsersList()
        {
            // get the data from db and display in view 
            List<EmpModel> emp = new List<EmpModel>();
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-3821QJB;Initial catalog=db_dover;Integrated Security=true;TrustServerCertificate=true"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("Select * from Emp", con);
                SqlDataReader reader = cmd.ExecuteReader();
                //from this reader object ill hold the data in a list
                while (reader.Read())
                {
                    emp.Add(new EmpModel
                    {
                        EmpID = Convert.ToInt32(reader["EmpID"]),
                        EmpName = reader["EName"].ToString(),
                        EmpEmail = reader["Email"].ToString(),
                        Password = reader["Password"].ToString(),
                        Dob = Convert.ToDateTime(reader["Dob"])
                    });
                }
            }
            return View(emp);
        }

        [HttpGet]
        public IActionResult EditEmp(int EmpID)
        {
            EmpModel emp = new EmpModel();
            // getting the data based on EMPID and display in view  
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-3821QJB;Initial catalog=db_dover;Integrated Security=true;TrustServerCertificate=true"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("Select * from Emp where EmpID=@EmpID", con);
                cmd.Parameters.AddWithValue("@EmpID", EmpID);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {

                    emp.EmpID = Convert.ToInt32(reader["EmpID"]);
                    emp.EmpName = reader["EName"].ToString();
                    emp.EmpEmail = reader["Email"].ToString();
                    emp.Password = reader["Password"].ToString();
                    emp.Dob = Convert.ToDateTime(reader["Dob"]);
                }
                return View(emp);
            }

        }

        [HttpPost]
        public IActionResult EditEmp(EmpModel data)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-3821QJB;Initial catalog=db_dover;Integrated Security=true;TrustServerCertificate=true"))
            {
                con.Open();
                // Insert ops
                SqlCommand cmd = new SqlCommand("update  Emp set Ename=@Ename,Email=@Email,Password=@Password,Dob=@Dob where EmpID=@EmpID", con);
                cmd.Parameters.AddWithValue("@Ename", data.EmpName);
                cmd.Parameters.AddWithValue("@Email", data.EmpEmail);
                cmd.Parameters.AddWithValue("@Password", data.Password);
                cmd.Parameters.AddWithValue("@Dob", data.Dob);
                cmd.Parameters.AddWithValue("@EmpID", data.EmpID);
                int res = cmd.ExecuteNonQuery();// updateng the data
                //1 0
                if (res > 0)
                {
                    return RedirectToAction("UsersList");
                }
                con.Close();
            }

            return View();
        }

        [HttpGet]
        public IActionResult DeleteEmp(int EmpID)
        {
            EmpModel emp = new EmpModel();
            // getting the data based on EMPID and display in view  
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-3821QJB;Initial catalog=db_dover;Integrated Security=true;TrustServerCertificate=true"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("Select * from Emp where EmpID=@EmpID", con);
                cmd.Parameters.AddWithValue("@EmpID", EmpID);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {

                    emp.EmpID = Convert.ToInt32(reader["EmpID"]);
                    emp.EmpName = reader["EName"].ToString();
                    emp.EmpEmail = reader["Email"].ToString();
                    emp.Password = reader["Password"].ToString();
                    emp.Dob = Convert.ToDateTime(reader["Dob"]);
                }
                return View(emp);
            }

        }

        [HttpPost, ActionName("DeleteEmp")]
        public IActionResult ConfirmDeleteEmp(int EmpID)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-3821QJB;Initial catalog=db_dover;Integrated Security=true;TrustServerCertificate=true"))
            {
                con.Open();
                // Insert ops
                SqlCommand cmd = new SqlCommand("delete from Emp  where EmpID=@EmpID", con);
                cmd.Parameters.AddWithValue("@EmpID", EmpID);
                int res = cmd.ExecuteNonQuery();// updateng the data
                //1 0
                if (res > 0)
                {
                    return RedirectToAction("UsersList");
                }
                con.Close();
            }

            return View();
        }

    }
}

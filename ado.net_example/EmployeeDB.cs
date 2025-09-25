using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace ado.net_example
{
    class EmployeeDB : IEmployeeDB
    {
        public List<Employee> GetAllEmployees()
        {
            List<Employee> emp = new List<Employee>();
            string conString = "Data Source = (localdb)\\MsSQLLocaldb; Initial Catalog = ado.net_example";
            //enabe obj to live only till opending and closing statement
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                //ideal way is to use store procedure 
                //cmd.CommandType = CommandType.StoredProcedure;
                //cmd.CommandText = "ViewAll";

                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from emp";
                

                //sql parameter 
                //execute non query insert, update and delete
                //exectue scalar - > select (return a single value)
                //Select Query Execute Reader 
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Employee e = new Employee(Convert.ToInt32(reader[0]),
                        reader[1].ToString(),
                        Convert.ToInt32(reader[2]),
                        Convert.ToInt32(reader[3]));

                    emp.Add(e);
                }
                con.Close();
            }
            return emp;
        }
        public List<Employee> ViewByID(int id)
        {
            List<Employee> emp = new List<Employee>();
            string conString = "Data Source = (localdb)\\MsSQLLocaldb; Initial Catalog = ado.net_example";
            //enabe obj to live only till opending and closing statement
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "ViewByID";
                cmd.Parameters.Add(new SqlParameter("@ID", id));
                //sql parameter 
                //execute non query insert, update and delete
                //exectue scalar - > select (return a single value)
                //Select Query Execute Reader 
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Employee e = new Employee(Convert.ToInt32(reader[0]),
                        reader[1].ToString(),
                        Convert.ToInt32(reader[2]),
                        Convert.ToInt32(reader[3]));

                    emp.Add(e);
                }
                con.Close();
            }
            return emp;
        }
        public int DeleteEmployees(int id)
        {
            int res = 0;
            string conString = "Data Source = (localdb)\\MsSQLLocaldb; Initial Catalog = ado.net_example";
            //enabe obj to live only till opending and closing statement
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "DeleteEmp";

                //sql parameter 
                SqlParameter param = new SqlParameter("@ID", id);
                cmd.Parameters.Add(param); //use thse 2 line for insert update and delete
                //execute non query insert, update and delete
                res = cmd.ExecuteNonQuery();
                con.Close();
            }
            return res;
        }

        public int AddEmployees(string name, int did, int ssn)
        {
            int res = 0;
            SqlParameter param3 = null;
            string conString = "Data Source = (localdb)\\MsSQLLocaldb; Initial Catalog = ado.net_example";
            //enabe obj to live only till opending and closing statement
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "AddEmployee";

                //sql parameter 
                SqlParameter param = new SqlParameter("@name", name);
                cmd.Parameters.Add(param); //use thse 2 line for insert update and delete
                SqlParameter param1 = new SqlParameter("@SSN", ssn);
                cmd.Parameters.Add(param1);
                SqlParameter param2 = new SqlParameter("@DeptID", did);
                cmd.Parameters.Add(param2);
                param3 = new SqlParameter("@ID", 0);
                param3.Direction = ParameterDirection.Output; //this tell that param is the output param
                //execute non query insert, update and delete
                cmd.Parameters.Add(param3);
                res = cmd.ExecuteNonQuery();
                con.Close();
            }
            if (res == 0)
                return res;
            else
                return Convert.ToInt32(param3.Value);
        }

        public int getSSN(int id)
        {
            int res = 0;
            string conString = "Data Source = (localdb)\\MsSQLLocaldb; Initial Catalog = ado.net_example";
            //enabe obj to live only till opending and closing statement
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "GetSSN";

                //sql parameter 
                SqlParameter param = new SqlParameter("@ID", id);
                cmd.Parameters.Add(param); //use thse 2 line for insert update and delete

                res = Convert.ToInt32(cmd.ExecuteScalar());
                con.Close();
            }
            return res;
        }
        public int UpdateEmp(string name)
        {
            int res = 0;
            List<Employee> emp = new List<Employee>();
            string conString = "Data Source = (localdb)\\MsSQLLocaldb; Initial Catalog = ado.net_example";
            //enabe obj to live only till opending and closing statement
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "updateEmp";
                //cmd.Parameters.Add(new SqlParameter("@ID", id));
                //sql parameter 
                //execute non query insert, update and delete
                //exectue scalar - > select (return a single value)
                //Select Query Execute Reader 
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    SqlParameter param = new SqlParameter("@name", name);
                    cmd.Parameters.Add(param);
                }
                res = cmd.ExecuteNonQuery();

                con.Close();
            }
            return 0;
        }
        }
    }


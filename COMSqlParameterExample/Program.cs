using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace COMSqlParameterExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //get empid from keyboard
            Console.Write("Emp ID: ");  //enter 1...check database table give the input.
            int EmpId = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("EmpName: ");
            //string EmpName = Console.ReadLine();
            /* create reference variables */
            SqlDataReader dr;

            /* create objects */
            SqlConnection cn = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlParameter p1 = new SqlParameter();

            /* call properties */
            cn.ConnectionString = "data source=DESKTOP-S8CP3CH; integrated security=yes; initial catalog=SQLPRACTICE123";
            cmd.CommandText = "select * from Employee where empid=@EmpId";
            cmd.Connection = cn;
            p1.ParameterName = "@EmpId";
            p1.Value = EmpId;
            //p1.ParameterName = "@EmpName";
            //p1.Value = EmpName;
            cmd.Parameters.Add(p1);

            /* call methods */
            cn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                //object obj1, obj2;
                //based on your requirment you can select the required columns.
                object obj1 = dr["EmpName"];
                object obj2 = dr["Salary"];

                string ename;
                decimal sal;

                ename = Convert.ToString(obj1);//Here we are converting into string format.
                sal = Convert.ToDecimal(obj2);

                Console.WriteLine("Emp Name: " + ename);
                Console.WriteLine("Salary: " + sal);
            }
            else
            {
                Console.WriteLine("No data found");
            }
            cn.Close();
            Console.ReadKey();
        }
    }
}
/* output:
 * Emp ID: 2
Emp Name: rinku
Salary: 20000
*/
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cleaners.Models
{
    public class EmployerCleanTaskRepository
    {
        public static int saveEmployerTask(EmployerCleanTask employerCleanTask)
        {
            string sqlUpit = "";
            if (employerCleanTask.Id == 0)
            {
                sqlUpit = "INSERT INTO EmployerCleanTask (ID_Employer, ID_CleanTask) VALUES (" +
                    employerCleanTask.employer.Id + ", " + employerCleanTask.cleanTask.Id + ")";
            }
            else
            {
                sqlUpit = "UPDATE EmployerCleanTask set ID_Employer = " + employerCleanTask.employer.Id + " WHERE Id = " + employerCleanTask.Id;
            }
            return DB.Instance.izvrsiUpit(sqlUpit);
        }

        public static EmployerCleanTask getEmployerTask(CleanTask cleanTask)
        {
            string sqlUpit = "SELECT * FROM EmployerCleanTask WHERE ID_CleanTask = " + cleanTask.Id;
            SqlDataReader dr = DB.Instance.DohvatiDataReader(sqlUpit);
            dr.Read();
            EmployerCleanTask employerCleanTask = new EmployerCleanTask();
            if (dr.HasRows)
            {
                employerCleanTask.Id = int.Parse(dr["Id"].ToString());
            }
            employerCleanTask.cleanTask = cleanTask;
            dr.Close();
            return employerCleanTask;
        }
    }
}

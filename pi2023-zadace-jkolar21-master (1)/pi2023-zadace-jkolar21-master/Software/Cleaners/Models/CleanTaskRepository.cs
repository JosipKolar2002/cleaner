using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBLayer;
using System.Data.SqlClient;

namespace Cleaners.Models
{
    public static class CleanTaskRepository
    {
        public static List<CleanTask> getTasks(DateTime date)
        {
            DateTime date2 = date.AddDays(7);
            List<CleanTask> list = new List<CleanTask>();
            string sqlUpit = "SELECT * FROM CleanTask WHERE Date >= '" + date.Date.Year+"-"+ date.Date.Month+"-"+date.Date.Day +
                "' AND Date <= '" + date2.Date.Year+"-"+ date2.Date.Month+"-"+date2.Date.Day + "' ORDER BY StartTime, Date";
            SqlDataReader dr = DB.Instance.DohvatiDataReader(sqlUpit);
            while (dr.Read())
            {
                CleanTask task = new CleanTask();
                task.Id = int.Parse(dr["Id"].ToString());
                task.Name = dr["Name"].ToString();
                task.Subcategory = dr["Subcategory"].ToString();
                task.Description = dr["Description"].ToString();
                task.Duration = int.Parse(dr["Duration"].ToString());
                task.Hour = int.Parse(dr["StartTime"].ToString());
                task.Date = DateTime.Parse(dr["Date"].ToString());
                list.Add(task);
            }
            dr.Close();
            return list;
        }

        public static List<CleanTask> getTasks(DateTime date, int employerId)
        {
            DateTime date2 = date.AddDays(7);
            List<CleanTask> list = new List<CleanTask>();
            string sqlUpit = "SELECT ct.Id, ct.Name, ct.Subcategory, ct.Description, ct.Duration, ct.StartTime, ct.Date FROM CleanTask ct, EmployerCleanTask ect WHERE ct.Id = ect.ID_CleanTask AND ect.ID_Employer = "+employerId+
                " AND Date >= '" + date.Date.Year + "-" + date.Date.Month + "-" + date.Date.Day +
                "' AND Date <= '" + date2.Date.Year + "-" + date2.Date.Month + "-" + date2.Date.Day + "' ORDER BY StartTime, Date";
            SqlDataReader dr = DB.Instance.DohvatiDataReader(sqlUpit);
            while (dr.Read())
            {
                CleanTask task = new CleanTask();
                task.Id = int.Parse(dr["Id"].ToString());
                task.Name = dr["Name"].ToString();
                task.Subcategory = dr["Subcategory"].ToString();
                task.Description = dr["Description"].ToString();
                task.Duration = int.Parse(dr["Duration"].ToString());
                task.Hour = int.Parse(dr["StartTime"].ToString());
                task.Date = DateTime.Parse(dr["Date"].ToString());
                list.Add(task);
            }
            dr.Close();
            return list;
        }

        public static CleanTask getTask(int Id)
        {
            string sqlUpit = "SELECT * FROM CleanTask WHERE ID = " + Id;
            SqlDataReader dr = DB.Instance.DohvatiDataReader(sqlUpit);
            dr.Read();
            CleanTask cleanTask = new CleanTask();
            cleanTask.Id = int.Parse(dr["Id"].ToString());
            cleanTask.Name = dr["Name"].ToString();
            cleanTask.Subcategory = dr["Subcategory"].ToString();
            cleanTask.Description = dr["Description"].ToString();
            cleanTask.Duration = int.Parse(dr["Duration"].ToString());
            cleanTask.Hour = int.Parse(dr["StartTime"].ToString());
            cleanTask.Date = DateTime.Parse(dr["Date"].ToString());
            dr.Close();
            return cleanTask;
        }

        public static int saveTask(CleanTask cleanTask)
        {
            string sqlUpit = "";
            if(cleanTask.Id == 0)
            {
                sqlUpit = "INSERT INTO CleanTask (Name, Subcategory, Description, Duration, StartTime, Date) VALUES ('"+
                    cleanTask.Name + "', '" + cleanTask.Subcategory + "', '" + cleanTask.Description + "', " + cleanTask.Duration +
                    ", " + cleanTask.Hour + ", '" + cleanTask.Date.Year+"-"+ cleanTask.Date.Month+"-"+cleanTask.Date.Day + "')";
            }
            else
            {
                sqlUpit = "UPDATE CleanTask SET Name = '" +cleanTask.Name + "', Subcategory = '" + cleanTask.Subcategory +
                    "', Description = '" + cleanTask.Description + "', Duration = " + cleanTask.Duration +
                    ", StartTime = " + cleanTask.Hour + ", Date = '" + cleanTask.Date.Year + "-" + cleanTask.Date.Month + "-" +
                    cleanTask.Date.Day + "' WHERE Id = " + cleanTask.Id;
            }
            return DB.Instance.izvrsiUpit(sqlUpit);
        }

        public static int deleteTask(CleanTask cleanTask)
        {
            if (cleanTask!=null && cleanTask.Id != 0)
            {
                string sqlUpit = "DELETE CleanTask WHERE ID = " + cleanTask.Id;
                return DB.Instance.izvrsiUpit(sqlUpit);
            }
            return 0;
        }
    }
}

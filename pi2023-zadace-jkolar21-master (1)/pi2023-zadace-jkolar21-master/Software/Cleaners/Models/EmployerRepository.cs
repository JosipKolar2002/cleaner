using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cleaners.Models
{
    public class EmployerRepository
    {
        public static List<Employer> getEmployers()
        {
            List<Employer> list = new List<Employer>();
            string sqlUpit = "SELECT * FROM Employer";
            SqlDataReader dr = DB.Instance.DohvatiDataReader(sqlUpit);
            while (dr.Read())
            {
                Employer employer = new Employer();
                employer.Id = int.Parse(dr["Id"].ToString());
                employer.Name = dr["Name"].ToString();
                employer.SurName = dr["SurName"].ToString();
                employer.Username = dr["Username"].ToString();
                employer.Password = dr["Password"].ToString();
                employer.Owner = Convert.ToBoolean(dr["Owner"].ToString());
                list.Add(employer);
            }
            dr.Close();
            return list;
        }

        public static Employer getEmployer(string user)
        {
            List<Employer> list = new List<Employer>();
            string sqlUpit = "SELECT * FROM Employer WHERE Username = '"+user+"'";
            SqlDataReader dr = DB.Instance.DohvatiDataReader(sqlUpit);
            dr.Read();
                Employer employer = new Employer();
                employer.Id = int.Parse(dr["Id"].ToString());
                employer.Name = dr["Name"].ToString();
                employer.SurName = dr["SurName"].ToString();
                employer.Username = dr["Username"].ToString();
                employer.Password = dr["Password"].ToString();
                employer.Owner = Convert.ToBoolean(dr["Owner"].ToString());
            dr.Close();
            return employer;
        }
    }
}

using Cleaners.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cleaners
{
    public partial class Form1 : Form
    {
        private Form2 addTaskForm;
        private Form3 scheduleForm;
        public static bool Owner = false;
        public static Employer activeEmployer;

        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            List<Employer> employers = EmployerRepository.getEmployers();
            Owner = false;
            bool logged = false;
            foreach (var employer in employers)
            {
                if(employer.Username.Trim() == userTextBox.Text)
                {
                    if (employer.Password.Trim() == passwordTextBox.Text)
                    {
                        logged = true;
                        activeEmployer = employer;
                        if(employer.Owner == true)
                        {
                            Owner = true;
                            loginLabel.Text = "Owner logged in!";
                            Close();
                        }
                        else
                        {
                            loginLabel.Text = "Employer logged in!";
                            Close();
                        }
                    }
                }
            }
            if(!logged)
                MessageBox.Show("Wrong user or password!", "Message");
        }

    }
}

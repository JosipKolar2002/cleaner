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
    public partial class MainForm : Form
    {
        private Form1 loginForm;
        private Form2 addTaskForm;
        private Form3 scheduleForm;
        private bool firstAction = true;
        public MainForm()
        {
            InitializeComponent();
            scheduleButton.Visible = false;
            addButton.Visible = false;
            logoutButton.Visible = false;
            label1.Visible = false;
            loginForm = new Form1();
            loginForm.TopLevel = false;
            loginForm.Dock = DockStyle.Fill;
            loginForm.FormBorderStyle = FormBorderStyle.None;
            panel1.Controls.Add(loginForm);
            loginForm.Show();
        }

        private void panel1_ControlRemoved(object sender, ControlEventArgs e)
        {
            if (Form1.activeEmployer != null && firstAction)
            {
                firstAction = false;
                scheduleForm = new Form3();
                scheduleForm.TopLevel = false;
                scheduleForm.Dock = DockStyle.Fill;
                scheduleForm.FormBorderStyle = FormBorderStyle.None;
                panel1.Controls.Add(scheduleForm);
                scheduleForm.Show();
                logoutButton.Visible = true;
                label1.Visible = true;
                label2.Text = Form1.activeEmployer.Username;
                label3.Text = Form1.activeEmployer.Name;
                label4.Text = Form1.activeEmployer.SurName;
                if (Form1.Owner)
                {
                    scheduleButton.Visible = true;
                    addButton.Visible = true;
                }
            }
            if (Form3.currentTask != null)
            {
                addTaskForm = new Form2();
                addTaskForm.TopLevel = false;
                addTaskForm.Dock = DockStyle.Fill;
                addTaskForm.FormBorderStyle = FormBorderStyle.None;
                panel1.Controls.Add(addTaskForm);
                addTaskForm.loadTask(Form3.currentTask);
                addTaskForm.Show();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void scheduleButton_Click(object sender, EventArgs e)
        {
            Form3.currentTask = null;
            panel1.Controls.Clear();
            scheduleForm = new Form3();
            scheduleForm.TopLevel = false;
            scheduleForm.Dock = DockStyle.Fill;
            scheduleForm.FormBorderStyle = FormBorderStyle.None;
            panel1.Controls.Add(scheduleForm);
            scheduleForm.Show();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            Form3.currentTask = null;
            panel1.Controls.Clear();
            addTaskForm = new Form2();
            addTaskForm.TopLevel = false;
            addTaskForm.Dock = DockStyle.Fill;
            addTaskForm.FormBorderStyle = FormBorderStyle.None;
            panel1.Controls.Add(addTaskForm);
            addTaskForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3.currentTask = null;
            Form1.activeEmployer = null;
            panel1.Controls.Clear();
            loginForm = new Form1();
            loginForm.TopLevel = false;
            loginForm.Dock = DockStyle.Fill;
            loginForm.FormBorderStyle = FormBorderStyle.None;
            panel1.Controls.Add(loginForm);
            loginForm.Show();
            scheduleButton.Visible = false;
            addButton.Visible = false;
            logoutButton.Visible = false;
            label1.Visible = false;
            label2.Text = "";
            label3.Text = "";
            label4.Text = "";
            firstAction = true;
        }
    }
}

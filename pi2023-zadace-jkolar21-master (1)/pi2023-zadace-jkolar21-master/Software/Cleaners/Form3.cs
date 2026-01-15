using Cleaners.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cleaners
{
    public partial class Form3 : Form
    {
        private bool Owner = false;
        Employer activeEmployer = null;
        public static CleanTask currentTask = null;
        public Form3()
        {
            InitializeComponent();
            Owner = Form1.Owner;
            activeEmployer = Form1.activeEmployer;
            currentTask = null;

            List<Employer> list = EmployerRepository.getEmployers();
            foreach (Employer employer in list)
                comboBox1.Items.Add(employer.Username);

            if (Owner)
            {
                comboBox1.Enabled = true;
                button1.Enabled = true;
                taskButton.Enabled = true;
            }
            else
            {
                comboBox1.Enabled = false;
                button1.Enabled = false;
                taskButton.Enabled = false;
            }
            dataGridView1.DataSource = getTasksDataRow(DateTime.Today);
            dataGridView1.Columns[0].Width = 40;
            for (int i = 1;i < dataGridView1.Columns.Count;i++)
            {
                dataGridView1.Columns[i].Width = 80;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public List<TasksRow> getTasksDataRow(DateTime date)
        {
            while (date.DayOfWeek != DayOfWeek.Monday)
            {
                date = date.AddDays(-1);
            }
            List<CleanTask> cleanTaskList;
            if(Owner)
                cleanTaskList = CleanTaskRepository.getTasks(date);
            else
                cleanTaskList = CleanTaskRepository.getTasks(date, activeEmployer.Id);
            List<TasksRow> list = new List<TasksRow>();
            int hour = 7;
            while (hour < 15)
            {
                TasksRow tasksRow = new TasksRow(hour);
                hour++;
                list.Add(tasksRow);
            }
            Employer e = new Employer();
            foreach (CleanTask cleanTask in cleanTaskList)
            {
                switch (cleanTask.Date.DayOfWeek)
                {
                    case DayOfWeek.Monday:
                        list.ElementAt(cleanTask.Hour - 7).Monday = "T"+cleanTask.Id.ToString();
                        break;
                    case DayOfWeek.Tuesday:
                        list.ElementAt(cleanTask.Hour - 7).Tuesday = "T" + cleanTask.Id.ToString();
                        break;
                    case DayOfWeek.Wednesday:
                        list.ElementAt(cleanTask.Hour - 7).Wednesday = "T" + cleanTask.Id.ToString();
                        break;
                    case DayOfWeek.Thursday:
                        list.ElementAt(cleanTask.Hour - 7).Thursday = "T" + cleanTask.Id.ToString();
                        break;
                    case DayOfWeek.Friday:
                        list.ElementAt(cleanTask.Hour - 7).Friday = "T" + cleanTask.Id.ToString();
                        break;
                    case DayOfWeek.Saturday:
                        list.ElementAt(cleanTask.Hour - 7).Saturday = "T" + cleanTask.Id.ToString();
                        break;
                    case DayOfWeek.Sunday:
                        list.ElementAt(cleanTask.Hour - 7).Sunday = "T" + cleanTask.Id.ToString();
                        break;
                }
            }
            return list;
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = getTasksDataRow(dateTimePicker1.Value);
            dataGridView1.Columns[0].Width = 40;
            for (int i = 1; i < dataGridView1.Columns.Count; i++)
            {
                dataGridView1.Columns[i].Width = 80;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int rowindex = dataGridView1.CurrentCell.RowIndex;
            int columnindex = dataGridView1.CurrentCell.ColumnIndex;

            string id = dataGridView1.Rows[rowindex].Cells[columnindex].Value.ToString();
            if(id.Trim().Length > 0 )
            {
                CleanTask cleanTask = CleanTaskRepository.getTask(int.Parse(id.Trim().Substring(1)));
                EmployerCleanTask employerCleanTask = EmployerCleanTaskRepository.getEmployerTask(cleanTask);
                employerCleanTask.employer = EmployerRepository.getEmployer(comboBox1.Text.Trim());
                EmployerCleanTaskRepository.saveEmployerTask(employerCleanTask);
                MessageBox.Show("Task assignet to "+ comboBox1.Text.Trim() + "!", "Message");
            }
            else
            {
                MessageBox.Show("Task is not selected!", "Message");
            }
        }

        private void taskButton_Click(object sender, EventArgs e)
        {
            int rowindex = dataGridView1.CurrentCell.RowIndex;
            int columnindex = dataGridView1.CurrentCell.ColumnIndex;

            string id = dataGridView1.Rows[rowindex].Cells[columnindex].Value.ToString();
            if (id.Trim().Length > 0)
            {
                currentTask = CleanTaskRepository.getTask(int.Parse(id.Trim().Substring(1)));
                Close();
            }
            else
            {
                MessageBox.Show("Task is not selected!", "Message");
            }
        }
    }
}

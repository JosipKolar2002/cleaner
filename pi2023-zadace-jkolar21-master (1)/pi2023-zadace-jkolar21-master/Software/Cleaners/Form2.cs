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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            if (Form3.currentTask == null)
            {
                button2.Enabled = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Form3.currentTask == null)
            {
                CleanTask cleanTask = new CleanTask();
                cleanTask.Name = taskNameComboBox.Text;
                cleanTask.Subcategory = subcategoryComboBox.Text;
                cleanTask.Description = descriptionTextBox.Text;
                cleanTask.Duration = int.Parse(durationComboBox.Text);
                cleanTask.Hour = int.Parse(hourComboBox.Text);
                cleanTask.Date = new DateTime(dateTimePicker.Value.Year, dateTimePicker.Value.Month, dateTimePicker.Value.Day, 0, 0, 0);
                MessageBox.Show("Task created!", "Message");
                clearForm();
                CleanTaskRepository.saveTask(cleanTask);
            }
            else
            {
                CleanTask cleanTask = Form3.currentTask;
                cleanTask.Name = taskNameComboBox.Text;
                cleanTask.Subcategory = subcategoryComboBox.Text;
                cleanTask.Description = descriptionTextBox.Text;
                cleanTask.Duration = int.Parse(durationComboBox.Text);
                cleanTask.Hour = int.Parse(hourComboBox.Text);
                cleanTask.Date = new DateTime(dateTimePicker.Value.Year, dateTimePicker.Value.Month, dateTimePicker.Value.Day, 0, 0, 0);
                MessageBox.Show("Task changed!", "Message");
                clearForm();
                CleanTaskRepository.saveTask(cleanTask);
            }
            Form3.currentTask = null;
        }

        public void loadTask(CleanTask cleanTask)
        {
            taskNameComboBox.Text = cleanTask.Name;
            subcategoryComboBox.Text = cleanTask.Subcategory;
            descriptionTextBox.Text = cleanTask.Description;
            durationComboBox.Text = cleanTask.Duration.ToString();
            hourComboBox.Text = cleanTask.Hour.ToString();
            dateTimePicker.Value = cleanTask.Date;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CleanTaskRepository.deleteTask(Form3.currentTask);
            Form3.currentTask = null;
            MessageBox.Show("Task deleted!", "Message");
            clearForm();
        }

        private void clearForm()
        {
            taskNameComboBox.Text = "";
            subcategoryComboBox.Text = "";
            descriptionTextBox.Text = "";
            durationComboBox.Text = "";
            hourComboBox.Text = "";
            dateTimePicker.Value = DateTime.Today;
        }
    }
}

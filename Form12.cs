using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using System.Collections;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            days.Items.Add("--Day--");
            months.Items.Add("--Month--");
            years.Items.Add("--Year--");
            program.Items.Add("--Select program--");

            ArrayList programsList = new ArrayList();
            programsList.Add("Bachelor of Science in Computer Science");
            programsList.Add("Bachelor of Science in Information Technology");
            programsList.Add("Bachelor of Science in Information Systems");
            programsList.Add("Bachelor of Science in Computer Engineering");


            ArrayList monthsList = new ArrayList();
            monthsList.AddRange(new String[] {
                "January",
                "February",
                "March",
                "April",
                "May",
                "June",
                "July",
                "August",
                "September",
                "October",
                "November",
                "December",
            });



            for (int day = 1; day <= 31; day++)
            {
                days.Items.Add(day);
            }

            foreach (string m in monthsList)
            {
                months.Items.Add(m);
            }

            int currentYear = DateTime.Now.Year;
            for (int year = 1900; year <= currentYear; year++)
            {
                years.Items.Add(year);
            }

            foreach (string p in programsList)
            {
                program.Items.Add(p);
            }
            days.SelectedIndex = 0;
            months.SelectedIndex = 0;
            years.SelectedIndex = 0;
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(lastname1.Text))
            {
                MessageBox.Show("Please enter the last name.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lastname1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(firstname1.Text))
            {
                MessageBox.Show("Please enter the first name.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                firstname1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(middlename1.Text))
            {
                MessageBox.Show("Please enter the middle name.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                middlename1.Focus();
                return;
            }

            if (!buttomale.Checked && !buttonfemale.Checked)
            {
                MessageBox.Show("Please select a gender.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (days.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a day.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (months.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a month.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (years.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a year.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (program.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a program.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            string day = days.SelectedItem.ToString();
            string month = months.SelectedItem.ToString();
            string year = years.SelectedItem.ToString();

            string gender = "";
            if (buttomale.Checked)
            {
                gender = "Male";
            }
            else if (buttonfemale.Checked)
            {
                gender = "Female";
            }

            string fullName = firstname1.Text + " " + middlename1.Text + " " + lastname1.Text;
            string dateOfBirth = day + "/" + month + "/" + year;

            string message = "Student name: " + fullName + "\n"
                           + "Gender: " + gender + "\n"
                           + "Date of birth: " + dateOfBirth + "\n"
                           + "Program: " + program.SelectedItem.ToString();


            MessageBox.Show(message);






        }
    }
}

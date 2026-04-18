using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mendoza_StudentGradeAnalyzer
{
    struct Student
    {
        public string StudentNumber;
        public string StudentName;
        public double PrelimGrade;
        public double MidtermGrade;
        public double FinalGrade;
        public double ComputedAverage;
        public string Remarks;
    }

    public partial class FrmStudentGradeAnalyzer : Form
    {
        public FrmStudentGradeAnalyzer()
        {
            InitializeComponent();
        }

        private void FrmStudentGradeAnalyzer_Load(object sender, EventArgs e)
        {
            txtStudentNumber.Focus();
        }

        private double ComputeAverage(double prelim, double midterm, double final)
        {
            double average = (prelim + midterm + final) / 3;
            return average;
        }

        private double ComputeAverage(double grade1, double grade2)
        {
            double average = (grade1 + grade2) / 2;
            return average;
        }

        private void DisplayStudentInfo(Student s)
        {
            listOutput.Items.Add("================================");
            listOutput.Items.Add("Student Number : " + s.StudentNumber);
            listOutput.Items.Add("Student Name   : " + s.StudentName);
            listOutput.Items.Add("Prelim Grade   : " + s.PrelimGrade);
            listOutput.Items.Add("Midterm Grade  : " + s.MidtermGrade);
            listOutput.Items.Add("Final Grade    : " + s.FinalGrade);
            listOutput.Items.Add("Average        : " + s.ComputedAverage.ToString("F2"));
            listOutput.Items.Add("Remarks        : " + s.Remarks);
            listOutput.Items.Add("================================");
        }

        private static string GetRemarks(double average)
        {
            if (average >= 75)
            {
                return "Passed";
            }
            else
            {
                return "Failed";
            }
        }

        private void ComputeButton_Click(object sender, EventArgs e)
        {
            if (txtStudentNumber.Text == "" || txtStudentName.Text == "" ||
                txtPrelim.Text == "" || txtMidterm.Text == "" || txtFinal.Text == "")
            {
                MessageBox.Show("Please fill in all fields.", "Missing Input",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string studNum = txtStudentNumber.Text;
            string studName = txtStudentName.Text;
            double prelim = double.Parse(txtPrelim.Text);
            double midterm = double.Parse(txtMidterm.Text);
            double final = double.Parse(txtFinal.Text);

            Student myStudent;
            myStudent.StudentNumber = studNum;
            myStudent.StudentName = studName;
            myStudent.PrelimGrade = prelim;
            myStudent.MidtermGrade = midterm;
            myStudent.FinalGrade = final;
            myStudent.ComputedAverage = ComputeAverage(prelim, midterm, final);
            myStudent.Remarks = GetRemarks(myStudent.ComputedAverage);

            DisplayStudentInfo(myStudent);
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            txtStudentNumber.Clear();
            txtStudentName.Clear();
            txtPrelim.Clear();
            txtMidterm.Clear();
            txtFinal.Clear();

            listOutput.Items.Clear();

            txtStudentNumber.Focus();
        }
    }
}
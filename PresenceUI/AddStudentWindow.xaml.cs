using Entities;
using PresenceBL;
using System;
using System.Windows;

namespace PresenceUI
{
    public partial class AddStudentWindow : Window
    {
        public AddStudentWindow()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("חובה להזין שם מלא.");
                return;
            }

            try
            {
                Student newStudent = new Student
                {
                    FullName = txtFullName.Text.Trim(),
                    Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim()
                };

                new StudentBL().AddStudent(newStudent);

                MessageBox.Show("התלמידה נוספה בהצלחה!");
                this.DialogResult = true; // סוגר את החלון ומסמן למסך הראשי שהייתה הוספה
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בשמירה: " + ex.Message);
            }
        }
    }
}
using System;
using System.Windows.Forms;

namespace PP_5._2
{
    public partial class Form1 : Form
    {
        private ListBox lstStudents;
        private Button btnShowStudents;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Задача 2: Класс Студент";
            this.Size = new System.Drawing.Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label
            {
                Text = "Информация о студентах:",
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(200, 25)
            };

            lstStudents = new ListBox
            {
                Location = new System.Drawing.Point(20, 50),
                Size = new System.Drawing.Size(340, 150)
            };

            btnShowStudents = new Button
            {
                Text = "Показать студентов",
                Location = new System.Drawing.Point(20, 210),
                Size = new System.Drawing.Size(150, 30)
            };
            btnShowStudents.Click += BtnShowStudents_Click;

            this.Controls.AddRange(new Control[] { lblTitle, lstStudents, btnShowStudents });
        }

        private void BtnShowStudents_Click(object sender, EventArgs e)
        {
            lstStudents.Items.Clear();

            Student student1 = new Student(); 
            Student student2 = new Student("Мария"); 
            Student student3 = new Student("Петр", 22); 

            student1.PrintInfo(); 
            student2.PrintInfo();
            student3.PrintInfo();

            lstStudents.Items.Add(student1.GetInfoString());
            lstStudents.Items.Add(student2.GetInfoString());
            lstStudents.Items.Add(student3.GetInfoString());
        }
    }
}
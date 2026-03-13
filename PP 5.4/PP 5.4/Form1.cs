using System;
using System.Windows.Forms;

namespace PP_5._4
{
    public partial class Form1 : Form
    {
        private ListBox lstTriangles;
        private Button btnCheckTriangles;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }
        private void SetupUI()
        {
            this.Text = "Задача 4: Класс Треугольник";
            this.Size = new System.Drawing.Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label
            {
                Text = "Проверка треугольников:",
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(200, 25)
            };

            lstTriangles = new ListBox
            {
                Location = new System.Drawing.Point(20, 50),
                Size = new System.Drawing.Size(390, 200)
            };

            btnCheckTriangles = new Button
            {
                Text = "Проверить треугольники",
                Location = new System.Drawing.Point(20, 260),
                Size = new System.Drawing.Size(180, 30)
            };
            btnCheckTriangles.Click += BtnCheckTriangles_Click;

            this.Controls.AddRange(new Control[] { lblTitle, lstTriangles, btnCheckTriangles });
        }

        private void BtnCheckTriangles_Click(object sender, EventArgs e)
        {
            lstTriangles.Items.Clear();

            Triangle triangle1 = new Triangle(3, 4, 5); 
            Triangle triangle2 = new Triangle(1, 2, 4); 

            triangle1.PrintSides(); 
            triangle2.PrintSides();

            lstTriangles.Items.Add("Треугольник 1:");
            lstTriangles.Items.Add(triangle1.GetSidesString());
            lstTriangles.Items.Add(triangle1.GetValidityString());
            lstTriangles.Items.Add("");

            lstTriangles.Items.Add("Треугольник 2:");
            lstTriangles.Items.Add(triangle2.GetSidesString());
            lstTriangles.Items.Add(triangle2.GetValidityString());

            Console.WriteLine($"Треугольник 1: {triangle1.GetValidityString()}");
            Console.WriteLine($"Треугольник 2: {triangle2.GetValidityString()}");
        }

    }
}
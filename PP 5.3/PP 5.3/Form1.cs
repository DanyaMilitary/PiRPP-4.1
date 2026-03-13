using System;
using System.Windows.Forms;

namespace PP_5._3
{
    public partial class Form1 : Form
    {
        private ListBox lstCars;
        private Button btnShowCars;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Задача 3: Класс Автомобиль";
            this.Size = new System.Drawing.Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label
            {
                Text = "Информация об автомобилях:",
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(200, 25)
            };

            lstCars = new ListBox
            {
                Location = new System.Drawing.Point(20, 50),
                Size = new System.Drawing.Size(340, 150)
            };

            btnShowCars = new Button
            {
                Text = "Показать автомобили",
                Location = new System.Drawing.Point(20, 210),
                Size = new System.Drawing.Size(150, 30)
            };
            btnShowCars.Click += BtnShowCars_Click;

            this.Controls.AddRange(new Control[] { lblTitle, lstCars, btnShowCars });
        }

        private void BtnShowCars_Click(object sender, EventArgs e)
        {
            lstCars.Items.Clear();

            Car car1 = new Car
            {
                brand = "Toyota",
                model = "Camry",
                year = 2020
            };

            Car car2 = new Car
            {
                brand = "BMW",
                model = "X5",
                year = 2022
            };

            Car car3 = new Car
            {
                brand = "Lada",
                model = "Vesta"
            };

            lstCars.Items.Add(car1.GetInfoString());
            lstCars.Items.Add(car2.GetInfoString());
            lstCars.Items.Add(car3.GetInfoString());

            Console.WriteLine(car1.GetInfoString());
            Console.WriteLine(car2.GetInfoString());
            Console.WriteLine(car3.GetInfoString());
        }
    }
}
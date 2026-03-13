using System;
using System.Windows.Forms;

namespace PP_5._1
{
    public partial class Form1 : Form
    {
        private ListBox lstBooks;
        private Button btnShowBooks;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Задача 1: Класс Книга";
            this.Size = new System.Drawing.Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label
            {
                Text = "Информация о книгах:",
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(200, 25)
            };

            lstBooks = new ListBox
            {
                Location = new System.Drawing.Point(20, 50),
                Size = new System.Drawing.Size(340, 150)
            };

            btnShowBooks = new Button
            {
                Text = "Показать книги",
                Location = new System.Drawing.Point(20, 210),
                Size = new System.Drawing.Size(150, 30)
            };
            btnShowBooks.Click += BtnShowBooks_Click;

            this.Controls.AddRange(new Control[] { lblTitle, lstBooks, btnShowBooks });
        }

        private void BtnShowBooks_Click(object sender, EventArgs e)
        {
            lstBooks.Items.Clear();

            Book book1 = new Book();
            book1.title = "Война и мир";
            book1.pages = 1200;

            Book book2 = new Book();
            book2.title = "1984";
            book2.pages = 300;

            Book book3 = new Book();
            book3.pages = 500; 

            book1.GetInfo(); 
            book2.GetInfo();
            book3.GetInfo();

            lstBooks.Items.Add(book1.GetInfoString());
            lstBooks.Items.Add(book2.GetInfoString());
            lstBooks.Items.Add(book3.GetInfoString());
        }
    }
}
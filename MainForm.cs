using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            BuildMenu();
        }

        private void BuildMenu()
        {
            AddButton("ورود", 20, (s, e) => LoadLoginPanel());
            AddButton("عضویت", 60, (s, e) => LoadRegisterPanel());
            AddButton("ثبت کتاب", 100, (s, e) => LoadAddBookPanel());
            AddButton("جستجو کتاب", 140, (s, e) => LoadSearchPanel());
            AddButton("امانت دادن", 180, (s, e) => LoadLendPanel());
        }

        private void AddButton(string text, int top, EventHandler e)
        {
            Button b = new Button()
            {
                Text = text,
                Left = 10,
                Top = top,
                Width = 160,
                Height = 30
            };
            b.Click += e;
            panelMenu.Controls.Add(b);
        }

        private void LoadLoginPanel()
        {
            panelMain.Controls.Clear();

            Label l1 = new Label() { Text = "نام کاربری:", Top = 20, Left = 20 };
            TextBox user = new TextBox() { Top = 20, Left = 120, Width = 200 };

            Label l2 = new Label() { Text = "رمز عبور:", Top = 60, Left = 20 };
            TextBox pass = new TextBox() { Top = 60, Left = 120, Width = 200, UseSystemPasswordChar = true };

            Label msg = new Label() { Top = 140, Left = 20, ForeColor = Color.Red, Width = 400 };

            Button login = new Button()
            {
                Text = "ورود",
                Top = 100,
                Left = 120
            };
            login.Click += (s, e) =>
            {
                var usersPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.txt");
                if (!File.Exists(usersPath)) File.WriteAllText(usersPath, "");

                foreach (string line in File.ReadAllLines(usersPath))
                {
                    string[] p = line.Split('|');
                    if (p.Length >= 2 && p[0] == user.Text && p[1] == pass.Text)
                    {
                        msg.ForeColor = Color.Green;
                        msg.Text = "ورود موفق";
                        return;
                    }
                }
                msg.Text = "نام کاربری یا رمز اشتباه است!";
            };

            panelMain.Controls.AddRange(new Control[] { l1, user, l2, pass, login, msg });
        }

        private void LoadRegisterPanel()
        {
            panelMain.Controls.Clear();

            Label l1 = new Label() { Text = "نام کاربری:", Top = 20, Left = 20 };
            TextBox user = new TextBox() { Top = 20, Left = 120, Width = 200 };

            Label l2 = new Label() { Text = "رمز:", Top = 60, Left = 20 };
            TextBox pass = new TextBox() { Top = 60, Left = 120, Width = 200 };

            Label l3 = new Label() { Text = "تکرار رمز:", Top = 100, Left = 20 };
            TextBox pass2 = new TextBox() { Top = 100, Left = 120, Width = 200 };

            Label msg = new Label() { Top = 180, Left = 20, ForeColor = Color.Red, Width = 400 };

            Button reg = new Button() { Text = "ثبت", Top = 140, Left = 120 };
            reg.Click += (s, e) =>
            {
                if (pass.Text != pass2.Text)
                {
                    msg.Text = "رمزها یکسان نیستند!";
                    return;
                }

                var usersPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.txt");
                File.AppendAllText(usersPath, user.Text + "|" + pass.Text + Environment.NewLine);
                msg.ForeColor = Color.Green;
                msg.Text = "عضویت با موفقیت انجام شد.";
            };

            panelMain.Controls.AddRange(new Control[] { l1, user, l2, pass, l3, pass2, reg, msg });
        }

        private void LoadAddBookPanel()
        {
            panelMain.Controls.Clear();

            Label l1 = new Label() { Text = "نام کتاب:", Top = 20, Left = 20 };
            TextBox name = new TextBox() { Top = 20, Left = 120, Width = 250 };

            Label l2 = new Label() { Text = "نویسنده:", Top = 60, Left = 20 };
            TextBox author = new TextBox() { Top = 60, Left = 120, Width = 250 };

            Label l3 = new Label() { Text = "سال:", Top = 100, Left = 20 };
            TextBox year = new TextBox() { Top = 100, Left = 120, Width = 100 };

            Label msg = new Label() { Top = 170, Left = 20, ForeColor = Color.Red, Width = 400 };

            Button reg = new Button() { Text = "ثبت کتاب", Top = 140, Left = 120 };
            reg.Click += (s, e) =>
            {
                var booksPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "books.txt");
                File.AppendAllText(booksPath, name.Text + "|" + author.Text + "|" + year.Text + Environment.NewLine);
                msg.ForeColor = Color.Green;
                msg.Text = "کتاب ثبت شد.";
            };

            panelMain.Controls.AddRange(new Control[] { l1, name, l2, author, l3, year, reg, msg });
        }

        private void LoadSearchPanel()
        {
            panelMain.Controls.Clear();

            Label l1 = new Label() { Text = "جستجو:", Top = 20, Left = 20 };
            TextBox search = new TextBox() { Top = 20, Left = 100, Width = 250 };

            ListBox list = new ListBox() { Top = 60, Left = 20, Width = 500, Height = 250 };

            Button btn = new Button() { Text = "جستجو", Top = 20, Left = 360 };
            btn.Click += (s, e) =>
            {
                list.Items.Clear();
                var booksPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "books.txt");
                if (File.Exists(booksPath))
                {
                    foreach (string line in File.ReadAllLines(booksPath))
                    {
                        if (line.Contains(search.Text))
                            list.Items.Add(line.Replace("|", " - "));
                    }
                }
            };

            panelMain.Controls.AddRange(new Control[] { l1, search, btn, list });
        }

        private void LoadLendPanel()
        {
            panelMain.Controls.Clear();

            Label l1 = new Label() { Text = "کاربر:", Top = 20, Left = 20 };
            TextBox user = new TextBox() { Top = 20, Left = 100, Width = 200 };

            Label l2 = new Label() { Text = "کتاب:", Top = 60, Left = 20 };
            TextBox book = new TextBox() { Top = 60, Left = 100, Width = 200 };

            Label l3 = new Label() { Text = "از تاریخ:", Top = 100, Left = 20 };
            TextBox d1 = new TextBox() { Top = 100, Left = 100, Width = 200 };

            Label l4 = new Label() { Text = "تا تاریخ:", Top = 140, Left = 20 };
            TextBox d2 = new TextBox() { Top = 140, Left = 100, Width = 200 };

            Label msg = new Label() { Top = 220, Left = 20, ForeColor = Color.Red, Width = 400 };

            Button btn = new Button() { Text = "ثبت امانت", Top = 180, Left = 100 };
            btn.Click += (s, e) =>
            {
                var loansPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "loans.txt");
                File.AppendAllText(loansPath, $"{user.Text}|{book.Text}|{d1.Text}|{d2.Text}" + Environment.NewLine);
                msg.ForeColor = Color.Green;
                msg.Text = "امانت ثبت شد.";
            };

            panelMain.Controls.AddRange(new Control[]
            { l1, user, l2, book, l3, d1, l4, d2, btn, msg });
        }
    }
}

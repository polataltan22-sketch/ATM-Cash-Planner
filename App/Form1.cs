using Microsoft.VisualBasic;
using System.Collections;

namespace App
{
    public partial class Form1 : Form
    {
        List<Month> month = new List<Month>();
        List<Days> day = new List<Days>();
        List<ATM> machine = new List<ATM>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            setATM();
            setDays();
            setMonths();
        }
        public void setATM()
        {
            for (int i = 1; i <= 111; i++)
            {
                if (i == 47 || i == 50 || i == 79)
                {
                    continue;
                }
                else
                {
                    machine.Add(new ATM { ATM_name = $"T{i}", ATM_ID = i });
                }
            }
            foreach (ATM m in machine)
            {
                comboBox1.Items.Add(m.ATM_name);
            }
            comboBox1.SelectedIndex = 0;
        }
        public void setMonths()
        {
            month.Add(new Month { ID = 0, Months = "January" });
            month.Add(new Month { ID = 1, Months = "February" });
            month.Add(new Month { ID = 2, Months = "March" });
            month.Add(new Month { ID = 3, Months = "April" });
            month.Add(new Month { ID = 4, Months = "May" });
            month.Add(new Month { ID = 5, Months = "June" });
            month.Add(new Month { ID = 6, Months = "July" });
            month.Add(new Month { ID = 7, Months = "August" });
            month.Add(new Month { ID = 8, Months = "September" });
            month.Add(new Month { ID = 9, Months = "October" });
            month.Add(new Month { ID = 10, Months = "November" });
            month.Add(new Month { ID = 11, Months = "December" });

            foreach (Month mo in month)
            {
                comboBox2.Items.Add(mo.Months);
            }
            comboBox2.SelectedIndex = 0;
        }
        public void setDays()
        {
            for (int i = 1; i <= 31; i++)
            {
                day.Add(new Days { Day = i });
            }
            foreach (Days d in day)
            {
                comboBox3.Items.Add(d.Day);
            }
            comboBox3.SelectedIndex = 0;
        }
        public void updateDays()
        {
            int count = 31;
            int m = comboBox2.SelectedIndex;

            if (m == 3 || m == 5 || m == 8 || m == 10)
                count = 30;
            else if (m == 1)
                count = 28;

            comboBox3.Items.Clear();

            foreach (Days d in day)
            {
                if (d.Day <= count)
                    comboBox3.Items.Add(d.Day);
            }
            comboBox3.SelectedIndex = 0;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            updateDays();
        }

        private void label7_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int d = comboBox3.SelectedIndex;
            int m = comboBox2.SelectedIndex;
            int a = comboBox1.SelectedIndex + 1;

            if (comboBox1.SelectedIndex >= 46 && comboBox1.SelectedIndex <= 47)
                a = comboBox1.SelectedIndex + 2;
            if (comboBox1.SelectedIndex >= 48 && comboBox1.SelectedIndex <= 76)
                a = comboBox1.SelectedIndex + 3;
            if (comboBox1.SelectedIndex >= 76)
                a = comboBox1.SelectedIndex + 4;

            if (m < 9 && d > 9)
                foreDate.Text = $"{d + 1}/0{m + 1}/1999";
            else if (m < 9 && d < 9)
                foreDate.Text = $"0{d + 1}/0{m + 1}/1999";
            else if (d < 9 && m > 9)
                foreDate.Text = $"0{d + 1}/{m + 1}/1999";
            else
                foreDate.Text = $"{d + 1}/{m + 1}/1999";

            foreach (ATM atm in machine)
            {
                if (atm.ATM_ID == a)
                {
                    ATMName.Text = $"{atm.ATM_name}";
                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreDate.Text = "";
            ATMName.Text = "";
            cash.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}

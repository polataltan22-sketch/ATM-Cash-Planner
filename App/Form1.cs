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
            setMonths();
            setATM();
            setDays();
        }
        public void setATM()
        {
            for (int i = 0; i <= 111; i++)
            {
                if (i == 47 || i == 50 || i == 79)
                {
                    continue;
                }
                else
                {
                    machine.Add(new ATM { ATM_name = $"T {i}" });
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
            foreach(Days d in day)
            {
                comboBox3.Items.Add(d.Day);
            }
            comboBox3.SelectedIndex = 0;
        }
        public void exceptionalMonthsCheck(int id)
        {
            foreach (Month m in month)
            {
                if (m.ID == 3 || m.ID == 5 || m.ID == 8 || m.ID == 10)
                {
                    
                }
            }
        }
    }
}

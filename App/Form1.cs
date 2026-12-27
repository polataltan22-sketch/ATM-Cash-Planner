using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using System.Collections;
using System.Data;
using System.Globalization;
using System.IO;

namespace App
{
    public partial class Form1 : Form
    {
        Dictionary<string, double> forecasts = new Dictionary<string, double>();
        ForecastRepo forecast = new ForecastRepo();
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
            loadForecasts();
            dbbutton.Hide();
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

        private void button1_Click(object sender, EventArgs e)
        {
            int d = comboBox3.SelectedIndex;
            int m = comboBox2.SelectedIndex;
            int a = comboBox1.SelectedIndex + 1;
            string key = $"{comboBox1.Text}|{comboBox3.SelectedIndex + 1:D2}-{comboBox2.SelectedIndex + 1:D2}-1999";

            if (comboBox1.SelectedIndex >= 46 && comboBox1.SelectedIndex <= 47)
                a = comboBox1.SelectedIndex + 2;
            if (comboBox1.SelectedIndex >= 48 && comboBox1.SelectedIndex <= 76)
                a = comboBox1.SelectedIndex + 3;
            if (comboBox1.SelectedIndex >= 76)
                a = comboBox1.SelectedIndex + 4;

            foreDate.Text = $"{d + 1:D2}/{m + 1:D2}/1999";
            foreDate.ForeColor = Color.LawnGreen;

            foreach (ATM atm in machine)
            {
                if (atm.ATM_ID == a)
                {
                    ATMName.Text = $"{atm.ATM_name}";
                    ATMName.ForeColor = Color.LawnGreen;
                }
            }
            if (forecasts.ContainsKey(key))
            {
                double amount = forecasts[key];
                cash.Text = $"{amount:F2}";
                units.Text = "units";
                load.Text = $"{amount * 1.10:F2}";
                units2.Text = "units";
                units.ForeColor = Color.LawnGreen;
                units2.ForeColor = Color.LawnGreen;
                load.ForeColor = Color.LawnGreen;
                cash.ForeColor = Color.LawnGreen;
            }
            else
            {
                cash.Text = "No forecast found";
                cash.ForeColor = Color.LawnGreen;
            }
            dbbutton.Show();
        }
        private void clear()
        {
            foreDate.Text = string.Empty;
            ATMName.Text = string.Empty;
            cash.Text = string.Empty;
            load.Text = string.Empty;
            units2.Text = string.Empty;
            units.Text = string.Empty;
            dbbutton.Hide();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            clear();
        }
        public void loadForecasts()
        {
            string path = Path.Combine(Application.StartupPath, "Data", "forecast.csv");
            string[] lines = File.ReadAllLines(path);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] p = lines[i].Split(',');
                forecasts[p[0] + "|" + p[1]] = double.Parse(p[2], CultureInfo.InvariantCulture);
            }
        }

        private void dbbutton_Click(object sender, EventArgs e)
        {
            try
            {
                forecast.saveForecast(ATMName.Text.Trim(),foreDate.Text.Trim(), 
                    decimal.Parse(cash.Text.Trim()), decimal.Parse(load.Text.Trim()));
                MessageBox.Show("Successfull.", "Info");
                clear();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("This forecast is already saved.", "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Failed to save: " + ex.Message, "ERROR",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void viewbutton_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable table = forecast.GetAllForecasts();

                Form f = new Form();
                f.Text = "Saved Forecasts";
                f.Icon = this.Icon;
                f.ClientSize = new Size(750, 420);
                f.StartPosition = FormStartPosition.CenterParent;
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.ShowInTaskbar = false;
                f.Font = new Font("SimSun-ExtB", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);

                DataGridView grid = new DataGridView();
                grid.Dock = DockStyle.Fill;
                grid.BackgroundColor = SystemColors.ActiveCaption;
                grid.AllowUserToAddRows = false;
                grid.AllowUserToDeleteRows = false;
                grid.AllowUserToResizeColumns = false;
                grid.AllowUserToResizeRows = false;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.BorderStyle = BorderStyle.Fixed3D;
                grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                grid.ReadOnly = true;
                grid.RowHeadersVisible = false;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.MultiSelect = false;
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                grid.DataSource = table;

                f.Controls.Add(grid);
                f.ShowDialog(this);
            }
            catch(SqlException ex)
            {
                MessageBox.Show("Failed to view saved forecasts: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

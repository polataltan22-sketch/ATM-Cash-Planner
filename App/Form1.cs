using System.Collections;

namespace App
{
    public partial class Form1 : Form
    {
        List<ATM> machine = new List<ATM>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for(int i = 0; i <= 111; i++)
            {
                if(i == 47 || i == 50 || i == 79)
                {
                    continue;
                }
                else
                {
                    machine.Add(new ATM { ATM_name = $"T {i}"});
                }
            }
        }
    }
}

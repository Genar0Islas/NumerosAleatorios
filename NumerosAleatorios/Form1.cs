using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NumerosAleatorios
{
    public partial class Form1 : Form
    {
        private int semillaLCG = 7;
        private long semillaMINSTD = 1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dtdatos.Columns.Clear();
            dtdatos.Columns.Add("LCG_A", "LCG_A");
            dtdatos.Columns.Add("MINSTD", "MINSTD");

            dtdatos.AllowUserToAddRows = false;
        }

        private void btngenerar_Click(object sender, EventArgs e)
        {
            dtdatos.Rows.Clear();

            int n = 1000;

            label1.Text = $"Cantidad de números generados: {n}";

            double sumaLCG = 0;
            double sumaMINSTD = 0;

            for (int i = 0; i < n; i++)
            {
                int lcg = Logica.LCG_A_Next(ref semillaLCG);
                long minstd = Logica.MINSTD_Next(ref semillaMINSTD);

                sumaLCG += lcg;
                sumaMINSTD += minstd;
            }

            double promedioLCG = sumaLCG / n;
            double promedioMINSTD = sumaMINSTD / n;

            int rowIndex = dtdatos.Rows.Add();
            dtdatos.Rows[rowIndex].Cells["LCG_A"].Value = promedioLCG;
            dtdatos.Rows[rowIndex].Cells["MINSTD"].Value = promedioMINSTD;
        }
    }
}

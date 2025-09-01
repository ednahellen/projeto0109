using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SistemaArrecadacao
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            // Simula totais de arrecadação
            lblTotalItens.Text = "Total Itens: 16260";
            lblTotalKg.Text = "Total Kg: 5200";

            // Simula ranking de itens
            listRanking.Items.Add("Arroz - 3500 itens");
            listRanking.Items.Add("Feijão - 3000 itens");
            listRanking.Items.Add("Macarrão - 2500 itens");

            // Gráfico mensal
            chartMensal.Series[0].Points.AddXY("Jan", 1200);
            chartMensal.Series[0].Points.AddXY("Fev", 1400);
            chartMensal.Series[0].Points.AddXY("Mar", 1300);

            // Gráfico por item
            chartItens.Series[0].Points.AddXY("Arroz", 3500);
            chartItens.Series[0].Points.AddXY("Feijão", 3000);
            chartItens.Series[0].Points.AddXY("Macarrão", 2500);
        }
    }
}

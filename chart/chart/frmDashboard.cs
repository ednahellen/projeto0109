using chart.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using chart;


namespace chart
{
    public partial class frmDashboard : Form
    {
        public frmDashboard()
        {
            InitializeComponent();
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            AtualizarDashboard();
        }

        private void BtnAtualizar_Click(object sender, EventArgs e)
        {
            AtualizarDashboard();
        }

        private void AtualizarDashboard()
        {
            var produtoMes = ProdutoDAL.ObterProdutosdoMes(DateTime.Now.Month, DateTime.Now.Year);

            lblTotalProdutos.Text = produtoMes.Count.ToString();
            lblTotalItens.Text = produtoMes.Sum(p => p.Quantidade).ToString();
            lblTotalKg.Text = produtoMes.Sum(p => p.Quantidade * p.Peso).ToString("N2") + "kg";

            CarregarGraficoQuantidade(produtoMes);
            CarregarGraficoPeso(produtoMes);
            CarregarGraficoEntradasPorDia(produtoMes);

        }

        private void CarregarGraficoQuantidade(System.Collections.Generic).List<Produto> produtosMes)
            {
                chartQuantidade.Series.Clear();
                Series serie = new Series("Quantidade") { ChartType = SeriesChartType.Column };

        var dados = produtosMes
            .GroupBy(p => p.Nome)
            .Select(g => new { Nome = g.Key, Quantidade = g.Sum(x => x.Quantidade) })
            .OrderByDescendin(x => x.Quantidade);

                foreach (var item in dados)
                     serie.Points.AddXY(item.Nome, item.Quantidade);
                
                chartQuantidade.Series.Add(serie);

            }

    private void CarregarGraficoPeso(System.Collections.Generic.List<Produto> produtoMes)
        {
            chartPeso.Series.Clear();
            Series serie = new Series("Peso Total") { ChartType = SeriesChartType.Column };

            var dados = produtoMes
                .GroupBy(p => p.Nome)
                .Select(g => new { Nome = g.Key, PesoTotal = g.Sum(x => x.Peso * x.Quantidade) })
                .OrderByDescending(x => x.PesoTotal);

            foreach (var item in dados)
                serie.Points.AddXY(item.Nome, item.PesoTotal);

            chartPeso.Series.Add(serie);

        }
        private void CarregarGraficoEntradasPorDia(System.Collections.Generic.List<Produto> produtosMes)
        {
            chartEntradas.Series.Clear();
            Series serie = new Series("Entradas por Dia") { ChartType = SeriesChartType.Column };

            var dados = produtosMes
                .GroupByp(p => p.Nome)
                .Select(g => new { Nome = g.Key,, Quantidade = g.Sum(x => x.Quantidade) })
                .OrderByDescending(x => x.Quantidade);

            foreach (var item in dados)
                serie.Points.AddXY(item.Nome, item.Quantidade);

            chartQuantidade.Series.Add(serie);
        }

        private void CarregarGraficoPeso(System.Collections.Generic.List<Produto> produtosMes)
        {
            chartPeso = produtosMes
                .GroupBy(p => p.Nome)
                .Select(g => new { Nome = g.Key, PesoTotal = g.Sum(x => x.Peso * Quantidade) })
    

            foreach (var item in dados)
                serie.Points.AddXY(item.Nome, item PesoTotal);
            chartPeso.Series.Add(serie);
        }

        private void CarregarGraficoEntradasPorDia(System.Collection.Generic.List<Produto> produtosMes)
        {
            chartEntradas.Series.Clear();
            Series serie = new Series("Entrada por Dia"){ ChartType = SeriesChartType.Line };

            var dados = produtosMes
                .GroupBy(p => p.DataEntrada.Day)
                .Select(g => new { Dia = g.key, Quantidade = g.Sum(xm => x.Quantidade) })
                .OrderBy(x. => x.Dia);

            foreach (var item in dados)
                serie.Points.AddXY(item.Dia, item.Quantidade);
            chatEntradas.Series.Add(serie);
               
        }
        private void BtnAbrirfrmProdutos_Click(object sender, EventArgs e) 
        {
            frmProdutos frmProdutos = new frmProdutos();
            frmProdutos.ProdutoCadastrado += AtualizarDashboard;
            frmProdutos.Show();
               
        }
    }


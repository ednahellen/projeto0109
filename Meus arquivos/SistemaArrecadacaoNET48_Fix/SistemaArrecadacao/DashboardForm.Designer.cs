namespace SistemaArrecadacao
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTotalItens;
        private System.Windows.Forms.Label lblTotalKg;
        private System.Windows.Forms.ListBox listRanking;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMensal;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartItens;
        private System.Windows.Forms.Button btnVoluntario;
        private System.Windows.Forms.Button btnEntrada;
        private System.Windows.Forms.Button btnEstoque;
        private System.Windows.Forms.Button btnSair;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTotalItens = new System.Windows.Forms.Label();
            this.lblTotalKg = new System.Windows.Forms.Label();
            this.listRanking = new System.Windows.Forms.ListBox();
            this.chartMensal = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartItens = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnVoluntario = new System.Windows.Forms.Button();
            this.btnEntrada = new System.Windows.Forms.Button();
            this.btnEstoque = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chartMensal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartItens)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTotalItens
            // 
            this.lblTotalItens.AutoSize = true;
            this.lblTotalItens.Location = new System.Drawing.Point(20, 20);
            this.lblTotalItens.Name = "lblTotalItens";
            this.lblTotalItens.Size = new System.Drawing.Size(100, 20);
            this.lblTotalItens.TabIndex = 0;
            this.lblTotalItens.Text = "Total Itens: 0";
            // 
            // lblTotalKg
            // 
            this.lblTotalKg.AutoSize = true;
            this.lblTotalKg.Location = new System.Drawing.Point(20, 50);
            this.lblTotalKg.Name = "lblTotalKg";
            this.lblTotalKg.Size = new System.Drawing.Size(79, 20);
            this.lblTotalKg.TabIndex = 1;
            this.lblTotalKg.Text = "Total Kg: 0";
            // 
            // listRanking
            // 
            this.listRanking.FormattingEnabled = true;
            this.listRanking.ItemHeight = 20;
            this.listRanking.Location = new System.Drawing.Point(20, 90);
            this.listRanking.Name = "listRanking";
            this.listRanking.Size = new System.Drawing.Size(250, 200);
            this.listRanking.TabIndex = 2;
            // 
            // chartMensal
            // 
            this.chartMensal.Location = new System.Drawing.Point(300, 20);
            this.chartMensal.Name = "chartMensal";
            this.chartMensal.Size = new System.Drawing.Size(400, 250);
            this.chartMensal.TabIndex = 3;
            this.chartMensal.Series.Add("Arrecadação Mensal");
            this.chartMensal.ChartAreas.Add("Area1");
            // 
            // chartItens
            // 
            this.chartItens.Location = new System.Drawing.Point(300, 290);
            this.chartItens.Name = "chartItens";
            this.chartItens.Size = new System.Drawing.Size(400, 250);
            this.chartItens.TabIndex = 4;
            this.chartItens.Series.Add("Itens Anuais");
            this.chartItens.ChartAreas.Add("Area2");
            // 
            // btnVoluntario
            // 
            this.btnVoluntario.Location = new System.Drawing.Point(20, 320);
            this.btnVoluntario.Name = "btnVoluntario";
            this.btnVoluntario.Size = new System.Drawing.Size(120, 40);
            this.btnVoluntario.TabIndex = 5;
            this.btnVoluntario.Text = "Voluntário";
            this.btnVoluntario.UseVisualStyleBackColor = true;
            // 
            // btnEntrada
            // 
            this.btnEntrada.Location = new System.Drawing.Point(20, 370);
            this.btnEntrada.Name = "btnEntrada";
            this.btnEntrada.Size = new System.Drawing.Size(120, 40);
            this.btnEntrada.TabIndex = 6;
            this.btnEntrada.Text = "Entrada";
            this.btnEntrada.UseVisualStyleBackColor = true;
            // 
            // btnEstoque
            // 
            this.btnEstoque.Location = new System.Drawing.Point(20, 420);
            this.btnEstoque.Name = "btnEstoque";
            this.btnEstoque.Size = new System.Drawing.Size(120, 40);
            this.btnEstoque.TabIndex = 7;
            this.btnEstoque.Text = "Estoque";
            this.btnEstoque.UseVisualStyleBackColor = true;
            // 
            // btnSair
            // 
            this.btnSair.Location = new System.Drawing.Point(20, 470);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(120, 40);
            this.btnSair.TabIndex = 8;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += (s, e) => { this.Close(); };
            // 
            // DashboardForm
            // 
            this.ClientSize = new System.Drawing.Size(750, 560);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.btnEstoque);
            this.Controls.Add(this.btnEntrada);
            this.Controls.Add(this.btnVoluntario);
            this.Controls.Add(this.chartItens);
            this.Controls.Add(this.chartMensal);
            this.Controls.Add(this.listRanking);
            this.Controls.Add(this.lblTotalKg);
            this.Controls.Add(this.lblTotalItens);
            this.Name = "DashboardForm";
            this.Text = "Dashboard - Sistema de Arrecadação";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartMensal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartItens)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

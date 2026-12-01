namespace Gestao_Hospitalar
{
    partial class ListFrmPaciente
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MenuTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.AgendamentoTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.MedicoTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.PacienteTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.atendimentoTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.listagensToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.médicoToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ListagemPacienteTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.agendamentoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.atendimentiPorDiaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listagemPorEspecialidadeMédicaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quantidadeAtendimentoPorMêsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.DataGridPacientes = new System.Windows.Forms.DataGridView();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridPacientes)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuTSM});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(603, 28);
            this.menuStrip1.TabIndex = 20;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // MenuTSM
            // 
            this.MenuTSM.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AgendamentoTSM,
            this.MedicoTSM,
            this.PacienteTSM,
            this.atendimentoTSM,
            this.listagensToolStripMenuItem});
            this.MenuTSM.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MenuTSM.Name = "MenuTSM";
            this.MenuTSM.Size = new System.Drawing.Size(58, 24);
            this.MenuTSM.Text = "Menu";
            // 
            // AgendamentoTSM
            // 
            this.AgendamentoTSM.Name = "AgendamentoTSM";
            this.AgendamentoTSM.Size = new System.Drawing.Size(180, 24);
            this.AgendamentoTSM.Text = "Agendamento";
            this.AgendamentoTSM.Click += new System.EventHandler(this.AgendamentoTSM_Click);
            // 
            // MedicoTSM
            // 
            this.MedicoTSM.Name = "MedicoTSM";
            this.MedicoTSM.Size = new System.Drawing.Size(180, 24);
            this.MedicoTSM.Text = "Médico";
            this.MedicoTSM.Click += new System.EventHandler(this.MedicoTSM_Click);
            // 
            // PacienteTSM
            // 
            this.PacienteTSM.Name = "PacienteTSM";
            this.PacienteTSM.Size = new System.Drawing.Size(180, 24);
            this.PacienteTSM.Text = "Paciente";
            this.PacienteTSM.Click += new System.EventHandler(this.PacienteTSM_Click);
            // 
            // atendimentoTSM
            // 
            this.atendimentoTSM.Name = "atendimentoTSM";
            this.atendimentoTSM.Size = new System.Drawing.Size(180, 24);
            this.atendimentoTSM.Text = "Atendimento";
            this.atendimentoTSM.Click += new System.EventHandler(this.atendimentoTSM_Click);
            // 
            // listagensToolStripMenuItem
            // 
            this.listagensToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.médicoToolStripMenuItem1,
            this.ListagemPacienteTSM,
            this.agendamentoToolStripMenuItem,
            this.atendimentiPorDiaToolStripMenuItem,
            this.listagemPorEspecialidadeMédicaToolStripMenuItem,
            this.quantidadeAtendimentoPorMêsToolStripMenuItem});
            this.listagensToolStripMenuItem.Name = "listagensToolStripMenuItem";
            this.listagensToolStripMenuItem.Size = new System.Drawing.Size(180, 24);
            this.listagensToolStripMenuItem.Text = "Listagens";
            // 
            // médicoToolStripMenuItem1
            // 
            this.médicoToolStripMenuItem1.Name = "médicoToolStripMenuItem1";
            this.médicoToolStripMenuItem1.Size = new System.Drawing.Size(332, 24);
            this.médicoToolStripMenuItem1.Text = "1- Médico";
            this.médicoToolStripMenuItem1.Click += new System.EventHandler(this.ListagemMedicoTSM_Click);
            // 
            // ListagemPacienteTSM
            // 
            this.ListagemPacienteTSM.Name = "ListagemPacienteTSM";
            this.ListagemPacienteTSM.Size = new System.Drawing.Size(332, 24);
            this.ListagemPacienteTSM.Text = "2- Paciente";
            this.ListagemPacienteTSM.Click += new System.EventHandler(this.ListagemPacienteTSM_Click);
            // 
            // agendamentoToolStripMenuItem
            // 
            this.agendamentoToolStripMenuItem.Name = "agendamentoToolStripMenuItem";
            this.agendamentoToolStripMenuItem.Size = new System.Drawing.Size(332, 24);
            this.agendamentoToolStripMenuItem.Text = "3- Agendamento";
            // 
            // atendimentiPorDiaToolStripMenuItem
            // 
            this.atendimentiPorDiaToolStripMenuItem.Name = "atendimentiPorDiaToolStripMenuItem";
            this.atendimentiPorDiaToolStripMenuItem.Size = new System.Drawing.Size(332, 24);
            this.atendimentiPorDiaToolStripMenuItem.Text = "4- Atendimento por dia";
            // 
            // listagemPorEspecialidadeMédicaToolStripMenuItem
            // 
            this.listagemPorEspecialidadeMédicaToolStripMenuItem.Name = "listagemPorEspecialidadeMédicaToolStripMenuItem";
            this.listagemPorEspecialidadeMédicaToolStripMenuItem.Size = new System.Drawing.Size(332, 24);
            this.listagemPorEspecialidadeMédicaToolStripMenuItem.Text = "5- Listagem por especialidade médica";
            // 
            // quantidadeAtendimentoPorMêsToolStripMenuItem
            // 
            this.quantidadeAtendimentoPorMêsToolStripMenuItem.Name = "quantidadeAtendimentoPorMêsToolStripMenuItem";
            this.quantidadeAtendimentoPorMêsToolStripMenuItem.Size = new System.Drawing.Size(332, 24);
            this.quantidadeAtendimentoPorMêsToolStripMenuItem.Text = "6- Quantidade Atendimento por mês";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(185, 20);
            this.label1.TabIndex = 52;
            this.label1.Text = "LISTAGEM PACIENTES";
            // 
            // DataGridPacientes
            // 
            this.DataGridPacientes.AllowUserToAddRows = false;
            this.DataGridPacientes.AllowUserToDeleteRows = false;
            this.DataGridPacientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridPacientes.Location = new System.Drawing.Point(29, 70);
            this.DataGridPacientes.MultiSelect = false;
            this.DataGridPacientes.Name = "DataGridPacientes";
            this.DataGridPacientes.ReadOnly = true;
            this.DataGridPacientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DataGridPacientes.Size = new System.Drawing.Size(545, 197);
            this.DataGridPacientes.TabIndex = 51;
            // 
            // ListFrmPaciente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(603, 293);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DataGridPacientes);
            this.Controls.Add(this.menuStrip1);
            this.Name = "ListFrmPaciente";
            this.Text = "ListFrmPaciente";
            this.Load += new System.EventHandler(this.ListFrmPaciente_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridPacientes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MenuTSM;
        private System.Windows.Forms.ToolStripMenuItem AgendamentoTSM;
        private System.Windows.Forms.ToolStripMenuItem MedicoTSM;
        private System.Windows.Forms.ToolStripMenuItem PacienteTSM;
        private System.Windows.Forms.ToolStripMenuItem atendimentoTSM;
        private System.Windows.Forms.ToolStripMenuItem listagensToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem médicoToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem ListagemPacienteTSM;
        private System.Windows.Forms.ToolStripMenuItem agendamentoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem atendimentiPorDiaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listagemPorEspecialidadeMédicaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quantidadeAtendimentoPorMêsToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView DataGridPacientes;
    }
}
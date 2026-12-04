namespace Gestao_Hospitalar
{
    partial class ListMedicoEspec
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.dtAgendamento = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MenuTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.AgendamentoTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.MedicoTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.PacienteTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.atendimentoTSM = new System.Windows.Forms.ToolStripMenuItem();
            this.listagensToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ListMedico = new System.Windows.Forms.ToolStripMenuItem();
            this.ListPaciente = new System.Windows.Forms.ToolStripMenuItem();
            this.ListAgendamento = new System.Windows.Forms.ToolStripMenuItem();
            this.ListAtendimento = new System.Windows.Forms.ToolStripMenuItem();
            this.ListEspecMedica = new System.Windows.Forms.ToolStripMenuItem();
            this.ListAtendimentoMensal = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dtAgendamento)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(139, 43);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(256, 20);
            this.lblTitulo.TabIndex = 29;
            this.lblTitulo.Text = "MEDICOS POR ESPECIALIDADE";
            // 
            // dtAgendamento
            // 
            this.dtAgendamento.AllowUserToAddRows = false;
            this.dtAgendamento.AllowUserToDeleteRows = false;
            this.dtAgendamento.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtAgendamento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtAgendamento.Location = new System.Drawing.Point(0, 66);
            this.dtAgendamento.MultiSelect = false;
            this.dtAgendamento.Name = "dtAgendamento";
            this.dtAgendamento.ReadOnly = true;
            this.dtAgendamento.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dtAgendamento.Size = new System.Drawing.Size(536, 174);
            this.dtAgendamento.TabIndex = 28;
            this.dtAgendamento.VisibleChanged += new System.EventHandler(this.ListEspecMedica_VisibleChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuTSM});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(536, 28);
            this.menuStrip1.TabIndex = 30;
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
            this.AgendamentoTSM.Size = new System.Drawing.Size(173, 24);
            this.AgendamentoTSM.Text = "Agendamento";
            // 
            // MedicoTSM
            // 
            this.MedicoTSM.Name = "MedicoTSM";
            this.MedicoTSM.Size = new System.Drawing.Size(173, 24);
            this.MedicoTSM.Text = "Médico";
            // 
            // PacienteTSM
            // 
            this.PacienteTSM.Name = "PacienteTSM";
            this.PacienteTSM.Size = new System.Drawing.Size(173, 24);
            this.PacienteTSM.Text = "Paciente";
            // 
            // atendimentoTSM
            // 
            this.atendimentoTSM.Name = "atendimentoTSM";
            this.atendimentoTSM.Size = new System.Drawing.Size(173, 24);
            this.atendimentoTSM.Text = "Atendimento";
            // 
            // listagensToolStripMenuItem
            // 
            this.listagensToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ListMedico,
            this.ListPaciente,
            this.ListAgendamento,
            this.ListAtendimento,
            this.ListEspecMedica,
            this.ListAtendimentoMensal});
            this.listagensToolStripMenuItem.Name = "listagensToolStripMenuItem";
            this.listagensToolStripMenuItem.Size = new System.Drawing.Size(173, 24);
            this.listagensToolStripMenuItem.Text = "Listagens";
            // 
            // ListMedico
            // 
            this.ListMedico.Name = "ListMedico";
            this.ListMedico.Size = new System.Drawing.Size(332, 24);
            this.ListMedico.Text = "1- Médico";
            // 
            // ListPaciente
            // 
            this.ListPaciente.Name = "ListPaciente";
            this.ListPaciente.Size = new System.Drawing.Size(332, 24);
            this.ListPaciente.Text = "2- Paciente";
            // 
            // ListAgendamento
            // 
            this.ListAgendamento.Name = "ListAgendamento";
            this.ListAgendamento.Size = new System.Drawing.Size(332, 24);
            this.ListAgendamento.Text = "3- Agendamento";
            // 
            // ListAtendimento
            // 
            this.ListAtendimento.Name = "ListAtendimento";
            this.ListAtendimento.Size = new System.Drawing.Size(332, 24);
            this.ListAtendimento.Text = "4- Atendimento por dia";
            // 
            // ListEspecMedica
            // 
            this.ListEspecMedica.Name = "ListEspecMedica";
            this.ListEspecMedica.Size = new System.Drawing.Size(332, 24);
            this.ListEspecMedica.Text = "5- Listagem por especialidade médica";
            // 
            // ListAtendimentoMensal
            // 
            this.ListAtendimentoMensal.Name = "ListAtendimentoMensal";
            this.ListAtendimentoMensal.Size = new System.Drawing.Size(332, 24);
            this.ListAtendimentoMensal.Text = "6- Quantidade Atendimento por mês";
            // 
            // ListMedicoEspec
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(536, 450);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.dtAgendamento);
            this.Name = "ListMedicoEspec";
            this.Text = "ListMedicoEspec";
            ((System.ComponentModel.ISupportInitialize)(this.dtAgendamento)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.DataGridView dtAgendamento;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MenuTSM;
        private System.Windows.Forms.ToolStripMenuItem AgendamentoTSM;
        private System.Windows.Forms.ToolStripMenuItem MedicoTSM;
        private System.Windows.Forms.ToolStripMenuItem PacienteTSM;
        private System.Windows.Forms.ToolStripMenuItem atendimentoTSM;
        private System.Windows.Forms.ToolStripMenuItem listagensToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ListMedico;
        private System.Windows.Forms.ToolStripMenuItem ListPaciente;
        private System.Windows.Forms.ToolStripMenuItem ListAgendamento;
        private System.Windows.Forms.ToolStripMenuItem ListAtendimento;
        private System.Windows.Forms.ToolStripMenuItem ListEspecMedica;
        private System.Windows.Forms.ToolStripMenuItem ListAtendimentoMensal;
    }
}
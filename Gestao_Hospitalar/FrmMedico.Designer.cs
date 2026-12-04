namespace Gestao_Hospitalar
{
    partial class FrmMedico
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
            this.lblCRM = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblEspec = new System.Windows.Forms.Label();
            this.lblCelular = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblNasc = new System.Windows.Forms.Label();
            this.txtCRMmed = new System.Windows.Forms.TextBox();
            this.txtNomeMed = new System.Windows.Forms.TextBox();
            this.cboEspecMed = new System.Windows.Forms.ComboBox();
            this.txtEmailMed = new System.Windows.Forms.TextBox();
            this.btnPesqGeral = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnIncluir = new System.Windows.Forms.Button();
            this.dtpNascMed = new System.Windows.Forms.DateTimePicker();
            this.DataGridMedico = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCelularMed = new System.Windows.Forms.MaskedTextBox();
            this.btnAlterar = new System.Windows.Forms.Button();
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
            ((System.ComponentModel.ISupportInitialize)(this.DataGridMedico)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCRM
            // 
            this.lblCRM.AutoSize = true;
            this.lblCRM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCRM.Location = new System.Drawing.Point(13, 59);
            this.lblCRM.Name = "lblCRM";
            this.lblCRM.Size = new System.Drawing.Size(45, 20);
            this.lblCRM.TabIndex = 21;
            this.lblCRM.Text = "CRM";
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNome.Location = new System.Drawing.Point(194, 59);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(51, 20);
            this.lblNome.TabIndex = 22;
            this.lblNome.Text = "Nome";
            // 
            // lblEspec
            // 
            this.lblEspec.AutoSize = true;
            this.lblEspec.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEspec.Location = new System.Drawing.Point(13, 94);
            this.lblEspec.Name = "lblEspec";
            this.lblEspec.Size = new System.Drawing.Size(108, 20);
            this.lblEspec.TabIndex = 23;
            this.lblEspec.Text = "Especialidade";
            // 
            // lblCelular
            // 
            this.lblCelular.AutoSize = true;
            this.lblCelular.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCelular.Location = new System.Drawing.Point(13, 130);
            this.lblCelular.Name = "lblCelular";
            this.lblCelular.Size = new System.Drawing.Size(58, 20);
            this.lblCelular.TabIndex = 24;
            this.lblCelular.Text = "Celular";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(13, 168);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(48, 20);
            this.lblEmail.TabIndex = 25;
            this.lblEmail.Text = "Email";
            // 
            // lblNasc
            // 
            this.lblNasc.AutoSize = true;
            this.lblNasc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNasc.Location = new System.Drawing.Point(13, 205);
            this.lblNasc.Name = "lblNasc";
            this.lblNasc.Size = new System.Drawing.Size(93, 20);
            this.lblNasc.TabIndex = 26;
            this.lblNasc.Text = "Nascimento";
            // 
            // txtCRMmed
            // 
            this.txtCRMmed.Location = new System.Drawing.Point(65, 58);
            this.txtCRMmed.MaxLength = 6;
            this.txtCRMmed.Name = "txtCRMmed";
            this.txtCRMmed.Size = new System.Drawing.Size(100, 20);
            this.txtCRMmed.TabIndex = 27;
            // 
            // txtNomeMed
            // 
            this.txtNomeMed.Location = new System.Drawing.Point(252, 58);
            this.txtNomeMed.MaxLength = 50;
            this.txtNomeMed.Name = "txtNomeMed";
            this.txtNomeMed.Size = new System.Drawing.Size(151, 20);
            this.txtNomeMed.TabIndex = 28;
            // 
            // cboEspecMed
            // 
            this.cboEspecMed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEspecMed.FormattingEnabled = true;
            this.cboEspecMed.Location = new System.Drawing.Point(127, 93);
            this.cboEspecMed.MaxLength = 50;
            this.cboEspecMed.Name = "cboEspecMed";
            this.cboEspecMed.Size = new System.Drawing.Size(151, 21);
            this.cboEspecMed.TabIndex = 29;
            // 
            // txtEmailMed
            // 
            this.txtEmailMed.Location = new System.Drawing.Point(127, 170);
            this.txtEmailMed.MaxLength = 150;
            this.txtEmailMed.Name = "txtEmailMed";
            this.txtEmailMed.Size = new System.Drawing.Size(184, 20);
            this.txtEmailMed.TabIndex = 31;
            // 
            // btnPesqGeral
            // 
            this.btnPesqGeral.Location = new System.Drawing.Point(171, 297);
            this.btnPesqGeral.Name = "btnPesqGeral";
            this.btnPesqGeral.Size = new System.Drawing.Size(149, 47);
            this.btnPesqGeral.TabIndex = 45;
            this.btnPesqGeral.Text = "Pesquisa Geral";
            this.btnPesqGeral.UseVisualStyleBackColor = true;
            this.btnPesqGeral.Click += new System.EventHandler(this.btnPesqGeral_Click);
            // 
            // btnExcluir
            // 
            this.btnExcluir.Location = new System.Drawing.Point(171, 244);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(149, 47);
            this.btnExcluir.TabIndex = 44;
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = true;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            // 
            // btnIncluir
            // 
            this.btnIncluir.Location = new System.Drawing.Point(16, 244);
            this.btnIncluir.Name = "btnIncluir";
            this.btnIncluir.Size = new System.Drawing.Size(149, 47);
            this.btnIncluir.TabIndex = 42;
            this.btnIncluir.Text = "Incluir";
            this.btnIncluir.UseVisualStyleBackColor = true;
            this.btnIncluir.Click += new System.EventHandler(this.btnIncluir_Click);
            // 
            // dtpNascMed
            // 
            this.dtpNascMed.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNascMed.Location = new System.Drawing.Point(127, 204);
            this.dtpNascMed.Name = "dtpNascMed";
            this.dtpNascMed.Size = new System.Drawing.Size(151, 20);
            this.dtpNascMed.TabIndex = 46;
            // 
            // DataGridMedico
            // 
            this.DataGridMedico.AllowUserToAddRows = false;
            this.DataGridMedico.AllowUserToDeleteRows = false;
            this.DataGridMedico.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridMedico.Location = new System.Drawing.Point(462, 40);
            this.DataGridMedico.MultiSelect = false;
            this.DataGridMedico.Name = "DataGridMedico";
            this.DataGridMedico.ReadOnly = true;
            this.DataGridMedico.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DataGridMedico.Size = new System.Drawing.Size(394, 150);
            this.DataGridMedico.TabIndex = 47;
            this.DataGridMedico.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridMedico_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(458, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 20);
            this.label1.TabIndex = 48;
            this.label1.Text = "TABELA MEDICOS";
            // 
            // txtCelularMed
            // 
            this.txtCelularMed.Location = new System.Drawing.Point(127, 132);
            this.txtCelularMed.Mask = "(00)00000-0000";
            this.txtCelularMed.Name = "txtCelularMed";
            this.txtCelularMed.Size = new System.Drawing.Size(151, 20);
            this.txtCelularMed.TabIndex = 49;
            this.txtCelularMed.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            // 
            // btnAlterar
            // 
            this.btnAlterar.Location = new System.Drawing.Point(16, 297);
            this.btnAlterar.Name = "btnAlterar";
            this.btnAlterar.Size = new System.Drawing.Size(149, 47);
            this.btnAlterar.TabIndex = 50;
            this.btnAlterar.Text = "Alterar";
            this.btnAlterar.UseVisualStyleBackColor = true;
            this.btnAlterar.Click += new System.EventHandler(this.btnAlterar_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuTSM});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(415, 28);
            this.menuStrip1.TabIndex = 51;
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
            // FrmMedico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(415, 450);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.btnAlterar);
            this.Controls.Add(this.txtCelularMed);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DataGridMedico);
            this.Controls.Add(this.dtpNascMed);
            this.Controls.Add(this.btnPesqGeral);
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.btnIncluir);
            this.Controls.Add(this.txtEmailMed);
            this.Controls.Add(this.cboEspecMed);
            this.Controls.Add(this.txtNomeMed);
            this.Controls.Add(this.txtCRMmed);
            this.Controls.Add(this.lblNasc);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblCelular);
            this.Controls.Add(this.lblEspec);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.lblCRM);
            this.Name = "FrmMedico";
            this.Text = "FORMULARIO MEDICO";
            this.Load += new System.EventHandler(this.FrmMedico_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridMedico)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblCRM;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblEspec;
        private System.Windows.Forms.Label lblCelular;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblNasc;
        private System.Windows.Forms.TextBox txtCRMmed;
        private System.Windows.Forms.TextBox txtNomeMed;
        private System.Windows.Forms.ComboBox cboEspecMed;
        private System.Windows.Forms.TextBox txtEmailMed;
        private System.Windows.Forms.Button btnPesqGeral;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnIncluir;
        private System.Windows.Forms.DateTimePicker dtpNascMed;
        private System.Windows.Forms.DataGridView DataGridMedico;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MaskedTextBox txtCelularMed;
        private System.Windows.Forms.Button btnAlterar;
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
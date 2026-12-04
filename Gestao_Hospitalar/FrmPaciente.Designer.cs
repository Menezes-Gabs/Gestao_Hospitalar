namespace Gestao_Hospitalar
{
    partial class FrmPaciente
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
            this.dtpNascPac = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNomeP = new System.Windows.Forms.TextBox();
            this.btnPesqInd = new System.Windows.Forms.Button();
            this.btnPesqGeral = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnIncluir = new System.Windows.Forms.Button();
            this.lblNasc = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblCPF = new System.Windows.Forms.Label();
            this.lblFoto = new System.Windows.Forms.Label();
            this.pbPaciente = new System.Windows.Forms.PictureBox();
            this.gbGênero = new System.Windows.Forms.GroupBox();
            this.rdbMasculino = new System.Windows.Forms.RadioButton();
            this.rdbFeminino = new System.Windows.Forms.RadioButton();
            this.DataGridPaciente = new System.Windows.Forms.DataGridView();
            this.txtCPF = new System.Windows.Forms.MaskedTextBox();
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
            ((System.ComponentModel.ISupportInitialize)(this.pbPaciente)).BeginInit();
            this.gbGênero.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridPaciente)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtpNascPac
            // 
            this.dtpNascPac.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNascPac.Location = new System.Drawing.Point(192, 140);
            this.dtpNascPac.Name = "dtpNascPac";
            this.dtpNascPac.Size = new System.Drawing.Size(96, 20);
            this.dtpNascPac.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(383, 219);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 13);
            this.label2.TabIndex = 2;
            // 
            // txtNomeP
            // 
            this.txtNomeP.Location = new System.Drawing.Point(192, 92);
            this.txtNomeP.MaxLength = 6;
            this.txtNomeP.Name = "txtNomeP";
            this.txtNomeP.Size = new System.Drawing.Size(100, 20);
            this.txtNomeP.TabIndex = 28;
            // 
            // btnPesqInd
            // 
            this.btnPesqInd.Location = new System.Drawing.Point(97, 359);
            this.btnPesqInd.Name = "btnPesqInd";
            this.btnPesqInd.Size = new System.Drawing.Size(149, 47);
            this.btnPesqInd.TabIndex = 54;
            this.btnPesqInd.Text = "Pesquisa Individual";
            this.btnPesqInd.UseVisualStyleBackColor = true;
            this.btnPesqInd.Click += new System.EventHandler(this.btnPesqInd_Click);
            // 
            // btnPesqGeral
            // 
            this.btnPesqGeral.Location = new System.Drawing.Point(252, 359);
            this.btnPesqGeral.Name = "btnPesqGeral";
            this.btnPesqGeral.Size = new System.Drawing.Size(149, 47);
            this.btnPesqGeral.TabIndex = 53;
            this.btnPesqGeral.Text = "Pesquisa Geral";
            this.btnPesqGeral.UseVisualStyleBackColor = true;
            this.btnPesqGeral.Click += new System.EventHandler(this.btnPesqGeral_Click);
            // 
            // btnExcluir
            // 
            this.btnExcluir.Location = new System.Drawing.Point(252, 306);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(149, 47);
            this.btnExcluir.TabIndex = 52;
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = true;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            // 
            // btnIncluir
            // 
            this.btnIncluir.Location = new System.Drawing.Point(97, 306);
            this.btnIncluir.Name = "btnIncluir";
            this.btnIncluir.Size = new System.Drawing.Size(149, 47);
            this.btnIncluir.TabIndex = 51;
            this.btnIncluir.Text = "Incluir";
            this.btnIncluir.UseVisualStyleBackColor = true;
            this.btnIncluir.Click += new System.EventHandler(this.btnIncluir_Click);
            // 
            // lblNasc
            // 
            this.lblNasc.AutoSize = true;
            this.lblNasc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNasc.Location = new System.Drawing.Point(93, 141);
            this.lblNasc.Name = "lblNasc";
            this.lblNasc.Size = new System.Drawing.Size(93, 20);
            this.lblNasc.TabIndex = 56;
            this.lblNasc.Text = "Nascimento";
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNome.Location = new System.Drawing.Point(93, 92);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(51, 20);
            this.lblNome.TabIndex = 57;
            this.lblNome.Text = "Nome";
            // 
            // lblCPF
            // 
            this.lblCPF.AutoSize = true;
            this.lblCPF.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCPF.Location = new System.Drawing.Point(93, 50);
            this.lblCPF.Name = "lblCPF";
            this.lblCPF.Size = new System.Drawing.Size(40, 20);
            this.lblCPF.TabIndex = 58;
            this.lblCPF.Text = "CPF";
            // 
            // lblFoto
            // 
            this.lblFoto.AutoSize = true;
            this.lblFoto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFoto.Location = new System.Drawing.Point(416, 48);
            this.lblFoto.Name = "lblFoto";
            this.lblFoto.Size = new System.Drawing.Size(42, 20);
            this.lblFoto.TabIndex = 59;
            this.lblFoto.Text = "Foto";
            // 
            // pbPaciente
            // 
            this.pbPaciente.Location = new System.Drawing.Point(420, 71);
            this.pbPaciente.Name = "pbPaciente";
            this.pbPaciente.Size = new System.Drawing.Size(224, 127);
            this.pbPaciente.TabIndex = 60;
            this.pbPaciente.TabStop = false;
            this.pbPaciente.Click += new System.EventHandler(this.pbPaciente_Click);
            // 
            // gbGênero
            // 
            this.gbGênero.Controls.Add(this.rdbMasculino);
            this.gbGênero.Controls.Add(this.rdbFeminino);
            this.gbGênero.Location = new System.Drawing.Point(97, 184);
            this.gbGênero.Name = "gbGênero";
            this.gbGênero.Size = new System.Drawing.Size(200, 100);
            this.gbGênero.TabIndex = 61;
            this.gbGênero.TabStop = false;
            this.gbGênero.Text = "Gênero";
            // 
            // rdbMasculino
            // 
            this.rdbMasculino.AutoSize = true;
            this.rdbMasculino.Location = new System.Drawing.Point(6, 46);
            this.rdbMasculino.Name = "rdbMasculino";
            this.rdbMasculino.Size = new System.Drawing.Size(73, 17);
            this.rdbMasculino.TabIndex = 1;
            this.rdbMasculino.TabStop = true;
            this.rdbMasculino.Text = "Masculino";
            this.rdbMasculino.UseVisualStyleBackColor = true;
            // 
            // rdbFeminino
            // 
            this.rdbFeminino.AutoSize = true;
            this.rdbFeminino.Location = new System.Drawing.Point(6, 19);
            this.rdbFeminino.Name = "rdbFeminino";
            this.rdbFeminino.Size = new System.Drawing.Size(67, 17);
            this.rdbFeminino.TabIndex = 0;
            this.rdbFeminino.TabStop = true;
            this.rdbFeminino.Text = "Feminino";
            this.rdbFeminino.UseVisualStyleBackColor = true;
            // 
            // DataGridPaciente
            // 
            this.DataGridPaciente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridPaciente.Location = new System.Drawing.Point(420, 240);
            this.DataGridPaciente.Name = "DataGridPaciente";
            this.DataGridPaciente.Size = new System.Drawing.Size(224, 157);
            this.DataGridPaciente.TabIndex = 62;
            // 
            // txtCPF
            // 
            this.txtCPF.Location = new System.Drawing.Point(192, 52);
            this.txtCPF.Mask = "000.000.000-00";
            this.txtCPF.Name = "txtCPF";
            this.txtCPF.Size = new System.Drawing.Size(100, 20);
            this.txtCPF.TabIndex = 63;
            this.txtCPF.TextMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuTSM});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 64;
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
            // FrmPaciente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.txtCPF);
            this.Controls.Add(this.DataGridPaciente);
            this.Controls.Add(this.gbGênero);
            this.Controls.Add(this.pbPaciente);
            this.Controls.Add(this.lblFoto);
            this.Controls.Add(this.lblCPF);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.lblNasc);
            this.Controls.Add(this.btnPesqInd);
            this.Controls.Add(this.btnPesqGeral);
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.btnIncluir);
            this.Controls.Add(this.txtNomeP);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpNascPac);
            this.Name = "FrmPaciente";
            this.Text = "FrmPaciente";
            ((System.ComponentModel.ISupportInitialize)(this.pbPaciente)).EndInit();
            this.gbGênero.ResumeLayout(false);
            this.gbGênero.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridPaciente)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DateTimePicker dtpNascPac;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNomeP;
        private System.Windows.Forms.Button btnPesqInd;
        private System.Windows.Forms.Button btnPesqGeral;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnIncluir;
        private System.Windows.Forms.Label lblNasc;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblCPF;
        private System.Windows.Forms.Label lblFoto;
        private System.Windows.Forms.PictureBox pbPaciente;
        private System.Windows.Forms.GroupBox gbGênero;
        private System.Windows.Forms.RadioButton rdbMasculino;
        private System.Windows.Forms.RadioButton rdbFeminino;
        private System.Windows.Forms.DataGridView DataGridPaciente;
        private System.Windows.Forms.MaskedTextBox txtCPF;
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
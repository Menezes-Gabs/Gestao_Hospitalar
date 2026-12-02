namespace Gestao_Hospitalar
{
    partial class frmAtendimento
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
            this.dgvAtendimento = new System.Windows.Forms.DataGridView();
            this.gpboxAtendimento = new System.Windows.Forms.GroupBox();
            this.txtPrescricao = new System.Windows.Forms.TextBox();
            this.lblPrescricao = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblNasc = new System.Windows.Forms.Label();
            this.lblCPF = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblhintFoto = new System.Windows.Forms.Label();
            this.lblHintNome = new System.Windows.Forms.Label();
            this.lblhintNasc = new System.Windows.Forms.Label();
            this.lblHintCPF = new System.Windows.Forms.Label();
            this.btnAtendido = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAtendimento)).BeginInit();
            this.gpboxAtendimento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(12, 35);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(259, 20);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "SELECIONE O ATENDIMENTO";
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuTSM});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(609, 28);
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
            // dgvAtendimento
            // 
            this.dgvAtendimento.AllowUserToAddRows = false;
            this.dgvAtendimento.AllowUserToDeleteRows = false;
            this.dgvAtendimento.AllowUserToResizeColumns = false;
            this.dgvAtendimento.AllowUserToResizeRows = false;
            this.dgvAtendimento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAtendimento.Location = new System.Drawing.Point(16, 58);
            this.dgvAtendimento.MultiSelect = false;
            this.dgvAtendimento.Name = "dgvAtendimento";
            this.dgvAtendimento.ReadOnly = true;
            this.dgvAtendimento.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAtendimento.Size = new System.Drawing.Size(547, 157);
            this.dgvAtendimento.TabIndex = 21;
            this.dgvAtendimento.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAtendimento_CellClick);
            // 
            // gpboxAtendimento
            // 
            this.gpboxAtendimento.BackColor = System.Drawing.SystemColors.Control;
            this.gpboxAtendimento.Controls.Add(this.txtPrescricao);
            this.gpboxAtendimento.Controls.Add(this.lblPrescricao);
            this.gpboxAtendimento.Controls.Add(this.lblNome);
            this.gpboxAtendimento.Controls.Add(this.lblNasc);
            this.gpboxAtendimento.Controls.Add(this.lblCPF);
            this.gpboxAtendimento.Controls.Add(this.pictureBox1);
            this.gpboxAtendimento.Controls.Add(this.lblhintFoto);
            this.gpboxAtendimento.Controls.Add(this.lblHintNome);
            this.gpboxAtendimento.Controls.Add(this.lblhintNasc);
            this.gpboxAtendimento.Controls.Add(this.lblHintCPF);
            this.gpboxAtendimento.Location = new System.Drawing.Point(16, 236);
            this.gpboxAtendimento.Name = "gpboxAtendimento";
            this.gpboxAtendimento.Size = new System.Drawing.Size(547, 266);
            this.gpboxAtendimento.TabIndex = 22;
            this.gpboxAtendimento.TabStop = false;
            this.gpboxAtendimento.Text = "LAUDO DO ATENDIMENTO";
            // 
            // txtPrescricao
            // 
            this.txtPrescricao.Location = new System.Drawing.Point(11, 170);
            this.txtPrescricao.MaxLength = 500;
            this.txtPrescricao.Multiline = true;
            this.txtPrescricao.Name = "txtPrescricao";
            this.txtPrescricao.Size = new System.Drawing.Size(421, 90);
            this.txtPrescricao.TabIndex = 9;
            // 
            // lblPrescricao
            // 
            this.lblPrescricao.AutoSize = true;
            this.lblPrescricao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrescricao.Location = new System.Drawing.Point(7, 146);
            this.lblPrescricao.Name = "lblPrescricao";
            this.lblPrescricao.Size = new System.Drawing.Size(115, 20);
            this.lblPrescricao.TabIndex = 8;
            this.lblPrescricao.Text = "PRESCRIÇÃO";
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNome.Location = new System.Drawing.Point(284, 21);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(19, 13);
            this.lblNome.TabIndex = 7;
            this.lblNome.Text = "...";
            // 
            // lblNasc
            // 
            this.lblNasc.AutoSize = true;
            this.lblNasc.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNasc.Location = new System.Drawing.Point(66, 66);
            this.lblNasc.Name = "lblNasc";
            this.lblNasc.Size = new System.Drawing.Size(19, 13);
            this.lblNasc.TabIndex = 6;
            this.lblNasc.Text = "...";
            // 
            // lblCPF
            // 
            this.lblCPF.AutoSize = true;
            this.lblCPF.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCPF.Location = new System.Drawing.Point(53, 21);
            this.lblCPF.Name = "lblCPF";
            this.lblCPF.Size = new System.Drawing.Size(19, 13);
            this.lblCPF.TabIndex = 5;
            this.lblCPF.Text = "...";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(287, 61);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(145, 94);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // lblhintFoto
            // 
            this.lblhintFoto.AutoSize = true;
            this.lblhintFoto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblhintFoto.Location = new System.Drawing.Point(230, 61);
            this.lblhintFoto.Name = "lblhintFoto";
            this.lblhintFoto.Size = new System.Drawing.Size(52, 20);
            this.lblhintFoto.TabIndex = 3;
            this.lblhintFoto.Text = "FOTO";
            // 
            // lblHintNome
            // 
            this.lblHintNome.AutoSize = true;
            this.lblHintNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHintNome.Location = new System.Drawing.Point(230, 16);
            this.lblHintNome.Name = "lblHintNome";
            this.lblHintNome.Size = new System.Drawing.Size(56, 20);
            this.lblHintNome.TabIndex = 2;
            this.lblHintNome.Text = "NOME";
            // 
            // lblhintNasc
            // 
            this.lblhintNasc.AutoSize = true;
            this.lblhintNasc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblhintNasc.Location = new System.Drawing.Point(7, 61);
            this.lblhintNasc.Name = "lblhintNasc";
            this.lblhintNasc.Size = new System.Drawing.Size(53, 20);
            this.lblhintNasc.TabIndex = 1;
            this.lblhintNasc.Text = "NASC";
            // 
            // lblHintCPF
            // 
            this.lblHintCPF.AutoSize = true;
            this.lblHintCPF.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHintCPF.Location = new System.Drawing.Point(7, 16);
            this.lblHintCPF.Name = "lblHintCPF";
            this.lblHintCPF.Size = new System.Drawing.Size(40, 20);
            this.lblHintCPF.TabIndex = 0;
            this.lblHintCPF.Text = "CPF";
            // 
            // btnAtendido
            // 
            this.btnAtendido.BackColor = System.Drawing.Color.Green;
            this.btnAtendido.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAtendido.ForeColor = System.Drawing.SystemColors.Control;
            this.btnAtendido.Location = new System.Drawing.Point(16, 509);
            this.btnAtendido.Name = "btnAtendido";
            this.btnAtendido.Size = new System.Drawing.Size(165, 44);
            this.btnAtendido.TabIndex = 23;
            this.btnAtendido.Text = "ATENDIDO";
            this.btnAtendido.UseVisualStyleBackColor = false;
            this.btnAtendido.Click += new System.EventHandler(this.btnAtendido_Click);
            // 
            // frmAtendimento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(609, 552);
            this.Controls.Add(this.btnAtendido);
            this.Controls.Add(this.gpboxAtendimento);
            this.Controls.Add(this.dgvAtendimento);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.lblTitulo);
            this.Name = "frmAtendimento";
            this.Text = "frmAtendimento";
            this.Load += new System.EventHandler(this.frmAtendimento_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAtendimento)).EndInit();
            this.gpboxAtendimento.ResumeLayout(false);
            this.gpboxAtendimento.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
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
        private System.Windows.Forms.DataGridView dgvAtendimento;
        private System.Windows.Forms.GroupBox gpboxAtendimento;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblNasc;
        private System.Windows.Forms.Label lblCPF;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblhintFoto;
        private System.Windows.Forms.Label lblHintNome;
        private System.Windows.Forms.Label lblhintNasc;
        private System.Windows.Forms.Label lblHintCPF;
        private System.Windows.Forms.Button btnAtendido;
        private System.Windows.Forms.TextBox txtPrescricao;
        private System.Windows.Forms.Label lblPrescricao;
    }
}
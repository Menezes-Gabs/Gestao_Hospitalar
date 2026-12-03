using MySql.Data.MySqlClient;
using Projetofinal_DellaTorrexxx;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Gestao_Hospitalar
{
    public partial class frmAtendimento : Form
    {
        ClsConexao Conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();

        // Guarda o ID do agendamento selecionado no grid
        int idAgendSelecionado = 0;

        public frmAtendimento()
        {
            InitializeComponent();

            ClsMenu.ConfigurarMenu(this, menuStrip1);

            // Atualiza os agendamentos sempre que a tela volta a ficar visível.
            VisibleChanged += frmAtendimento_VisibleChanged;
        }

        // EVENTO LOAD DO FORMULARIO
        private void frmAtendimento_Load(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void frmAtendimento_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible) return;

            LimparCampos();
            ChamarGrid();
        }

        private void LimparCampos()
        {
            // FUNÇÃO 1 -- Limpeza dos campos
            lblCPF.Text = "...";
            lblNome.Text = "...";
            lblNasc.Text = "...";

            txtPrescricao.Clear();

            // Libera a foto anterior da memoria
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }

            // Restaura as propriedades
            idAgendSelecionado = 0;

            btnAtendido.Enabled = false;
            gpboxAtendimento.Enabled = false;

            dgvAtendimento.ClearSelection();
        }

        private bool ValidarCampos()
        {
            // FUNÇÃO 2 -- Validação dos campos

            if (idAgendSelecionado <= 0)
            {
                MessageBox.Show("Selecione um atendimento.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrescricao.Text))
            {
                MessageBox.Show("Preencha a prescrição.");
                return false;
            }

            return true;
        }

        private void PreencherParametros()
        {
            // FUNÇÃO 3 -- Parametros
            // Limpeza dos parametros anteriores
            Conexao.Cmd.Parameters.Clear();
            Conexao.Cmd.Parameters.AddWithValue("@idAgend", idAgendSelecionado);
            Conexao.Cmd.Parameters.AddWithValue("@descAtend", txtPrescricao.Text.Trim());
            Conexao.Cmd.Parameters.AddWithValue("@statusAgend", "Atendido");
            Conexao.Cmd.Parameters.AddWithValue("@statusAtual", "Agendado");
        }

        private void ChamarGrid()
        {
            // FUNÇÃO 4 -- Carregamento dos atendimentos pendentes

            try
            {
                CmdSql.Clear();

                CmdSql.Append("SELECT a.idAgend, a.codAgend, ");
                CmdSql.Append("p.nomePaciente, a.DataAgend, ");
                CmdSql.Append("p.cpfPaciente, p.nascPaciente, ");
                CmdSql.Append("p.fotoPaciente ");
                CmdSql.Append("FROM Agendamento AS a ");
                CmdSql.Append("INNER JOIN Paciente AS p ");
                CmdSql.Append("ON p.idPaciente = a.idPaciente_Agend ");
                CmdSql.Append("WHERE a.StatusAgend = @statusAgend ");

                // Ordena os atendimentos por data e horario
                CmdSql.Append("ORDER BY a.DataAgend ASC, a.idAgend ASC");

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.AddWithValue(
                    "@statusAgend", "Agendado");

                Conexao.StrSql = CmdSql.ToString();

                DataSet DS = Conexao.RetornarDataSet();

                dgvAtendimento.Visible = true;
                dgvAtendimento.DataSource = DS.Tables[0];

                // Esconde as colunas que serão utilizadas no laudo
                dgvAtendimento.Columns["idAgend"].Visible = false;
                dgvAtendimento.Columns["cpfPaciente"].Visible = false;
                dgvAtendimento.Columns["nascPaciente"].Visible = false;
                dgvAtendimento.Columns["fotoPaciente"].Visible = false;

                // Alteração dos nomes das colunas
                dgvAtendimento.Columns["codAgend"].HeaderText = "Cod. Agend";
                dgvAtendimento.Columns["nomePaciente"].HeaderText = "Nome";
                dgvAtendimento.Columns["DataAgend"].HeaderText = "Data e Hora";

                // Padronização da data e horario
                dgvAtendimento.Columns["DataAgend"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                // Ajusta as colunas ao tamanho do grid
                dgvAtendimento.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


                dgvAtendimento.ClearSelection();
            }
            catch (Exception ex)
            {
                dgvAtendimento.DataSource = null;

                MessageBox.Show("Erro ao carregar atendimentos: " + ex.Message);
            }
        }

        // EVENTOS DE CLICK

        // Celula click -- Trabalha com o botão atendido
        private void dgvAtendimento_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            // Impede o clique no cabeçalho
            if (e.RowIndex < 0) return;

            try
            {
                // Captura a linha selecionada
                DataGridViewRow linha =
                    dgvAtendimento.Rows[e.RowIndex];

                // Limpa os dados do atendimento anterior
                LimparCampos();

                // Guarda o ID do agendamento
                idAgendSelecionado = Convert.ToInt32(
                    linha.Cells["idAgend"].Value);

                // Preenche os campos do formulario
                lblCPF.Text =
                    linha.Cells["cpfPaciente"].Value.ToString();

                lblNome.Text =
                    linha.Cells["nomePaciente"].Value.ToString();

                // Verifica se existe uma data de nascimento
                if (linha.Cells["nascPaciente"].Value != DBNull.Value)
                {
                    lblNasc.Text = Convert.ToDateTime(linha.Cells["nascPaciente"].Value).ToString("dd/MM/yyyy");
                }

                // Verifica se o paciente possui foto cadastrada
                if (linha.Cells["fotoPaciente"].Value is byte[] foto && foto.Length > 0)

                {
                    // Converte os bytes do banco em uma imagem
                    using (MemoryStream ms = new MemoryStream(foto))
                    {
                        using (Image imagem = Image.FromStream(ms))
                        {
                            pictureBox1.Image = new Bitmap(imagem);
                        }
                    }
                }

                // Mantem a linha selecionada no grid
                linha.Selected = true;

                // Habilita o laudo e o botão atendido
                gpboxAtendimento.Enabled = true;
                btnAtendido.Enabled = true;

                txtPrescricao.Focus();
            }
            catch (Exception ex)
            {
                LimparCampos();

                MessageBox.Show(
                "Erro ao carregar paciente: " + ex.Message);
            }
        }

        // BOTÃO ATENDIDO
        // QUERY INSERT E UPDATE
        private void btnAtendido_Click(object sender, EventArgs e)
        {
            // Validação dos campos
            if (!ValidarCampos()) return;

            // Confirmação do usuario
            if (MessageBox.Show("Deseja finalizar este atendimento?",
                "Confirmação", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // QUERY INSERT -- Registro do atendimento
                CmdSql.Clear();

                CmdSql.Append("INSERT INTO Atendimento ");
                CmdSql.Append("(CodAgend, descAtend, idMedico_Atend, ");
                CmdSql.Append("idPaciente_Atend, idAgend_Atend) ");

                // Busca os dados do agendamento selecionado
                CmdSql.Append("SELECT codAgend, @descAtend, ");
                CmdSql.Append("idMedico_Agend, idPaciente_Agend, idAgend ");
                CmdSql.Append("FROM Agendamento ");
                CmdSql.Append("WHERE idAgend = @idAgend ");
                CmdSql.Append("AND StatusAgend = @statusAtual ");
                CmdSql.Append("AND idMedico_Agend IS NOT NULL ");

                // Verifica se o atendimento ja foi registrado
                CmdSql.Append("AND NOT EXISTS (SELECT 1 FROM Atendimento ");
                CmdSql.Append("WHERE idAgend_Atend = @idAgend)");

                PreencherParametros();

                Conexao.StrSql = CmdSql.ToString();

                int resultado = Conexao.ExecutarCmd();

                // Verifica se o atendimento foi registrado
                if (resultado <= 0)
                {
                    MessageBox.Show("Agendamento indisponível, já registrado ou sem médico.");
                    return;
                }

                // QUERY UPDATE -- Atualização do status
                CmdSql.Clear();

                CmdSql.Append("UPDATE Agendamento SET ");
                CmdSql.Append("StatusAgend = @statusAgend ");
                CmdSql.Append("WHERE idAgend = @idAgend ");
                CmdSql.Append("AND StatusAgend = @statusAtual");

                PreencherParametros();

                Conexao.StrSql = CmdSql.ToString();

                resultado = Conexao.ExecutarCmd();

                // Verifica se o status foi atualizado
                if (resultado > 0)
                {
                    MessageBox.Show("Atendimento finalizado com sucesso!",
                        "Sucesso", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LimparCampos();
                    ChamarGrid();
                }
                else
                {
                    MessageBox.Show("Atendimento registrado, mas o status não foi atualizado.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao finalizar atendimento: " + ex.Message);
            }
        }
    }
}

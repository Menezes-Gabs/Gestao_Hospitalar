using Projetofinal_DellaTorrexxx;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Gestao_Hospitalar
{
    public partial class FrmAgendamento : Form
    {

        ClsConexao Conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();

        public FrmAgendamento()
        {
            InitializeComponent();

            txtCPF.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;

            Width = 460;
            Height = 482;

        }
        //EVENTOS DE CLICK MENU
        //EVENTO FRM AGENDAMENTO  
        private void AgendamentoTSM_Click(object sender, EventArgs e)
        {
            FrmAgendamento agendamento = new FrmAgendamento();
            agendamento.Show();
            Hide();
        }

        //EVENTO FRM MEDICO
        private void MedicoTSM_Click(object sender, EventArgs e)
        {
            FrmMedico Medico = new FrmMedico();
            Medico.Show();
            Hide();
        }

        //EVENTO FRM PACIENTE
        private void PacienteTSM_Click(object sender, EventArgs e)
        {
            FrmPaciente Paciente = new FrmPaciente();
            Paciente.Show();
            Hide();
        }

        //evento frm atendimento
        private void atendimentoTSM_Click(object sender, EventArgs e)
        {
            frmAtendimento atendimento = new frmAtendimento();
            atendimento.Show();
            Hide();
        }
        private void ListagemMedicoTSM_Click(object sender, EventArgs e)
        {
            ListFrmMedico ListMedico = new ListFrmMedico();
            ListMedico.Show();
            Hide();
        }
        private void ListagemPacienteTSM_Click(object sender, EventArgs e)
        {
            ListFrmPaciente ListPaciente = new ListFrmPaciente();
            ListPaciente.Show();
            Hide();
        }

        private void LimparCamposAg()
        {
            txtCodAgend.Clear();
            txtCPF.Clear();
            txtCRM.Clear();
            lblEspec.Text = "...";
            lblNome.Text = "...";
        }

        private bool ValidarCamposAg()
        {
            if (String.IsNullOrEmpty(txtCRM.Text) ||
                String.IsNullOrEmpty(txtCPF.Text))
            {
                MessageBox.Show("Selecione um médico e um paciente.");
                return false;
            }

            DateTime DataHora = DateAgend.Value.Date
            .AddHours(HorarioAgend.Value.Hour)
            .AddMinutes(HorarioAgend.Value.Minute);

            if (DataHora <= DateTime.Now)
            {
                MessageBox.Show("Selecione uma data correta.");
                return false;
            }

            return true;
        }

        private void PreencherParametrosAg()
        {
            DateTime DataHora = DateAgend.Value.Date
            .AddHours(HorarioAgend.Value.Hour)
            .AddMinutes(HorarioAgend.Value.Minute);

            Conexao.Cmd.Parameters.Clear();
            Conexao.Cmd.Parameters.Add("@dataAgend", MySqlDbType.DateTime).Value = DataHora;
            Conexao.Cmd.Parameters.AddWithValue("@crmMedico", txtCRM.Text.Trim());
            Conexao.Cmd.Parameters.AddWithValue("@cpfPaciente", txtCPF.Text.Trim());
            Conexao.Cmd.Parameters.AddWithValue("@statusAgend", "Agendado");
        }

        private void ChamarGridAgendamento()
        {
            try
            {
                CmdSql.Clear();
                CmdSql.Append("SELECT * FROM Agendamento ");
                CmdSql.Append("ORDER BY codAgend");

                Conexao.Cmd.Parameters.Clear();
                Conexao.StrSql = CmdSql.ToString();

                DataSet DS = Conexao.RetornarDataSet();

                dgvAgendamento.Visible = true;
                dgvAgendamento.DataSource = DS.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar agendamentos: " + ex.Message);
            }
        }

        private void txtCRM_Leave(object sender, EventArgs e)
        {

            lblEspec.Text = "...";
            lblNome.Text = "...";

            if (String.IsNullOrEmpty(txtCRM.Text))
            {
                return;
            }

            try
            {
                CmdSql.Clear();
                CmdSql.Append("SELECT nomeMedico, especialidade FROM Medico ");
                CmdSql.Append("WHERE crmMedico = @crmMedico");

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.AddWithValue("@crmMedico", txtCRM.Text.Trim());

                Conexao.StrSql = CmdSql.ToString();

                DataSet DS = Conexao.RetornarDataSet();

                if (DS.Tables.Count == 0 || DS.Tables[0].Rows.Count == 0)
                {
                    lblNome.Text = "Médico não localizado";
                    return;
                }

                DataRow row = DS.Tables[0].Rows[0];
                lblNome.Text = row["nomeMedico"].ToString();
                lblEspec.Text = row["especialidade"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar médico: " + ex.Message);
            }

        }

        private void btnIncluir_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCodAgend.Text, out int codAgend) || codAgend <= 0)
            {
                MessageBox.Show("Digite um código de agendamento válido.");
                return;
            }

            if (!ValidarCamposAg())
                return;

            try
            {
                CmdSql.Clear();
                CmdSql.Append("INSERT INTO Agendamento ");
                CmdSql.Append("(codAgend, DataAgend, idMedico_Agend, idPaciente_Agend, StatusAgend) ");
                CmdSql.Append("SELECT @codAgend, @dataAgend, m.idMedico, p.idPaciente, @StatusAgend ");
                CmdSql.Append("FROM Medico AS m ");
                CmdSql.Append("INNER JOIN Paciente AS p ON p.cpfPaciente = @cpfPaciente ");
                CmdSql.Append("WHERE m.crmMedico = @crmMedico");


                PreencherParametrosAg();
                Conexao.Cmd.Parameters.Add("@codAgend", MySqlDbType.Int32).Value = codAgend;
                Conexao.StrSql = CmdSql.ToString();
                Conexao.ExecutarCmd();
                

                MessageBox.Show("Agendamento " + codAgend + " incluido com sucesso.");
                LimparCamposAg();

                if (dgvAgendamento.Visible)
                    ChamarGridAgendamento();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao fazer o agendamento: " + ex.Message);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if(!int.TryParse(txtCodAgend.Text, out int codAgend) || codAgend <= 0)
            {
                MessageBox.Show("Digite um código de agendamento válido.");
                return;
            }

            try
            {
                CmdSql.Clear();
                CmdSql.Append("DELETE FROM Agendamento ");
                CmdSql.Append("WHERE codAgend = @codAgend");

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.Add("@codAgend", MySqlDbType.Int32).Value = codAgend;
                Conexao.StrSql = CmdSql.ToString();
                Conexao.ExecutarCmd();

                MessageBox.Show("Agendamento excluído com sucesso");
                LimparCamposAg();


                if (dgvAgendamento.Visible)
                    ChamarGridAgendamento();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir: " + ex.Message);
            }
        }

        private void btnPesqInd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCodAgend.Text, out int codAgend) || codAgend <= 0)
            {
                MessageBox.Show("Digite um código de agendamento válido.");
                return;
            }
            try
            {
                CmdSql.Clear();
                CmdSql.Append("SELECT a.DataAgend, a.StatusAgend, p.cpfPaciente, ");
                CmdSql.Append("m.crmMedico, m.nomeMedico, m.especialidade ");
                CmdSql.Append("FROM Agendamento AS a ");
                CmdSql.Append("INNER JOIN Paciente AS p ON p.idPaciente = a.idPaciente_Agend ");
                CmdSql.Append("LEFT JOIN Medico AS m ON m.idMedico = a.idMedico_Agend ");
                CmdSql.Append("WHERE a.codAgend = @codAgend");

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.Add("@codAgend", MySqlDbType.Int32).Value = codAgend;
                Conexao.StrSql = CmdSql.ToString();

                DataSet DS = Conexao.RetornarDataSet();

                if (DS.Tables.Count == 0 || DS.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Agendamento não localizado.");
                    return;
                }

                DataRow row = DS.Tables[0].Rows[0];
                DateTime DataHora = Convert.ToDateTime(row["DataAgend"]);

                txtCRM.Text = row["crmMedico"].ToString();
                txtCPF.Text = row["cpfPaciente"].ToString();
                DateAgend.Value = DataHora.Date;
                HorarioAgend.Value = DataHora;
                txtStatus.Text = row["StatusAgend"].ToString();

                lblNome.Text = row.IsNull("nomeMedico") ? "..." : row["nomeMedico"].ToString();
                lblEspec.Text = row.IsNull("especialidade") ? "..." : row["especialidade"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao Pesquisar o agendamento: " + ex.Message);
            }
        }

        private void btnPesqGeral_Click(object sender, EventArgs e)
        {
            ChamarGridAgendamento();

            Width = 741;
            Height = 482;

        }
    }
}

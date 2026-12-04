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

namespace Gestao_Hospitalar
{
    public partial class ListAtendMes : Form
    {
        ClsConexao Conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();
        public ListAtendMes()
        {
            InitializeComponent();

            ClsMenu.ConfigurarMenu(this, menuStrip1);
        }
        private void ChamarGrid()
        {
            try
            {
                CmdSql.Clear();

                // Seleciona os dados dos atendimentos
                CmdSql.Append("SELECT a.CodAgend, m.nomeMedico, ");
                CmdSql.Append("p.nomePaciente, m.especialidade, ");
                CmdSql.Append("a.DataAtend ");
                CmdSql.Append("FROM Atendimento AS a ");

                // Relaciona os medicos
                CmdSql.Append("INNER JOIN Medico AS m ");
                CmdSql.Append("ON a.idMedico_Atend = m.idMedico ");

                // Relaciona os pacientes
                CmdSql.Append("INNER JOIN Paciente AS p ");
                CmdSql.Append("ON a.idPaciente_Atend = p.idPaciente ");

                // Filtra pelo mes e ano selecionados
                CmdSql.Append("WHERE MONTH(a.DataAtend) = @mes ");
                CmdSql.Append("AND YEAR(a.DataAtend) = @ano ");

                // Ordena pela data do atendimento
                CmdSql.Append("ORDER BY a.DataAtend ASC");

                Conexao.Cmd.Parameters.Clear();

                Conexao.Cmd.Parameters.AddWithValue(
                    "@mes", dtpMesAtend.Value.Month);

                Conexao.Cmd.Parameters.AddWithValue(
                    "@ano", dtpMesAtend.Value.Year);

                Conexao.StrSql = CmdSql.ToString();

                DataSet DS = Conexao.RetornarDataSet();

                dtAtendMes.DataSource = DS.Tables[0];

                // Altera os nomes das colunas
                dtAtendMes.Columns["CodAgend"].HeaderText = "Cod. Agend.";
                dtAtendMes.Columns["nomeMedico"].HeaderText = "Médico";
                dtAtendMes.Columns["nomePaciente"].HeaderText = "Paciente";
                dtAtendMes.Columns["especialidade"].HeaderText = "Especialidade";
                dtAtendMes.Columns["DataAtend"].HeaderText = "Data e Hora";

                // Formata a data
                dtAtendMes.Columns["DataAtend"].DefaultCellStyle.Format =
                    "dd/MM/yyyy HH:mm";

                // Configura o grid
                dtAtendMes.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dtAtendMes.ReadOnly = true;
                dtAtendMes.AllowUserToAddRows = false;
                dtAtendMes.RowHeadersVisible = false;

                dtAtendMes.ClearSelection();

                // Exibe a quantidade total de atendimentos
                lblTotalAtend.Text = "Total de atendimentos: " +
                    DS.Tables[0].Rows.Count;
            }
            catch (Exception ex)
            {
                dtAtendMes.DataSource = null;
                lblTotalAtend.Text = "Total de atendimentos: --";

                MessageBox.Show(
                    "Erro ao carregar atendimentos: " + ex.Message);
            }
        }

        // Atualiza ao alterar o mes ou ano
        private void dtpMesAtend_ValueChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                ChamarGrid();
            }
        }

        // Atualiza ao entrar no formulario
        private void ListAtendMes_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                ChamarGrid();
            }
        }
    }
}

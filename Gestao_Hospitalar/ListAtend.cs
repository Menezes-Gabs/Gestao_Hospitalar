using MySql.Data.MySqlClient;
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
    public partial class ListAtend : Form
    {
        ClsConexao Conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();
        public ListAtend()
        {
            InitializeComponent();

            ClsMenu.ConfigurarMenu(this, menuStrip1);
        }

        private void ChamarGrid()
        {
            try
            {
                CmdSql.Clear();

                // Seleciona os atendimentos realizados no dia
                CmdSql.Append("SELECT a.CodAgend, m.nomeMedico, ");
                CmdSql.Append("m.especialidade, p.nomePaciente, a.DataAtend ");
                CmdSql.Append("FROM Atendimento AS a ");

                // Relaciona as tabelas
                CmdSql.Append("INNER JOIN Medico AS m ");
                CmdSql.Append("ON a.idMedico_Atend = m.idMedico ");

                CmdSql.Append("INNER JOIN Paciente AS p ");
                CmdSql.Append("ON a.idPaciente_Atend = p.idPaciente ");

                // Filtra pela data selecionada
                CmdSql.Append("WHERE DATE(a.DataAtend) = @dataAtend ");

                // Ordena por especialidade e horario
                CmdSql.Append("ORDER BY m.especialidade ASC, a.DataAtend ASC");

                Conexao.Cmd.Parameters.Clear();

                Conexao.Cmd.Parameters.Add("@dataAtend", MySqlDbType.Date).Value =
                dtpAgendAtend.Value.Date;

                Conexao.StrSql = CmdSql.ToString();

                DataSet DS = Conexao.RetornarDataSet();

                dtAtendimento.DataSource = DS.Tables[0];

                // Altera os nomes das colunas
                dtAtendimento.Columns["CodAgend"].HeaderText = "Cod. Agend.";
                dtAtendimento.Columns["nomeMedico"].HeaderText = "Nome Médico";
                dtAtendimento.Columns["especialidade"].HeaderText = "Especialidade";
                dtAtendimento.Columns["nomePaciente"].HeaderText = "Paciente";
                dtAtendimento.Columns["DataAtend"].HeaderText = "Horário";

                // Exibe somente o horario do atendimento
                dtAtendimento.Columns["DataAtend"].DefaultCellStyle.Format = "HH:mm";

                // Ajusta as colunas
                dtAtendimento.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dtAtendimento.ReadOnly = true;
                dtAtendimento.AllowUserToAddRows = false;
                dtAtendimento.RowHeadersVisible = false;

                dtAtendimento.ClearSelection();                                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar atendimentos: " + ex.Message);
            }
        }

        private void ListAtend_Load(object sender, EventArgs e)
        {
            dtpAgendAtend.Value = DateTime.Today;
        }

        // Atualiza a listagem ao selecionar outra data
        private void dtpDataAtend_ValueChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                ChamarGrid();
            }
        }

        // Atualiza a listagem ao retornar ao formulario
        private void ListAtend_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                ChamarGrid();
            }
        }
    }
}

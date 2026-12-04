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
    public partial class ListAgend : Form
    {
        public ListAgend()
        {
            InitializeComponent();
            ClsMenu.ConfigurarMenu(this, menuStrip1);
        }
        ClsConexao Conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();

        private void ChamarGrid()
        {
            try
            {
                CmdSql.Clear();
                CmdSql.Append("SELECT a.codAgend, m.nomeMedico, m.especialidade, a.DataAgend ");
                CmdSql.Append("FROM Agendamento AS a ");
                CmdSql.Append("INNER JOIN Medico AS m ON a.idMedico_Agend = m.idMedico ");
                CmdSql.Append("ORDER BY m.nomeMedico");

                Conexao.Cmd.Parameters.Clear();
                Conexao.StrSql = CmdSql.ToString();

                DataSet DS = Conexao.RetornarDataSet();

                dtAgendamento.DataSource = DS.Tables[0];

                dtAgendamento.Columns["codAgend"].HeaderText = "Cod Agend.";
                dtAgendamento.Columns["nomeMedico"].HeaderText = "Nome Médico";
                dtAgendamento.Columns["especialidade"].HeaderText = "Especialidade";
                dtAgendamento.Columns["DataAgend"].HeaderText = "Data";

                dtAgendamento.Columns["DataAgend"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar agendamentos: " + ex.Message);
            }
        }
        private void ListAgend_Load(object sender, EventArgs e)
        {
            ChamarGrid();
        }
    }
}

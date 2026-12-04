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
    public partial class ListMedicoEspec : Form
    {
        ClsConexao Conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();

        public ListMedicoEspec()
        {
            InitializeComponent();

            ClsMenu.ConfigurarMenu(this, menuStrip1);
        }
        private void ChamarGrid()
        {
            try
            {
                CmdSql.Clear();

                // Seleciona os dados dos médicos
                CmdSql.Append("SELECT especialidade, nomeMedico, crmMedico ");
                CmdSql.Append("FROM Medico ");

                // Ordena por especialidade e nome do médico
                CmdSql.Append("ORDER BY especialidade ASC, nomeMedico ASC");

                Conexao.Cmd.Parameters.Clear();
                Conexao.StrSql = CmdSql.ToString();

                DataSet DS = Conexao.RetornarDataSet();

                dtAgendamento.DataSource = DS.Tables[0];

                // Altera os nomes das colunas
                dtAgendamento.Columns["especialidade"].HeaderText = "Especialidade";
                dtAgendamento.Columns["nomeMedico"].HeaderText = "Nome Médico";
                dtAgendamento.Columns["crmMedico"].HeaderText = "CRM";

                // Configurações do grid
                dtAgendamento.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

                dtAgendamento.ReadOnly = true;
                dtAgendamento.AllowUserToAddRows = false;
                dtAgendamento.RowHeadersVisible = false;

                dtAgendamento.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar médicos: " + ex.Message);
            }
        }

        private void ListEspecMedica_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                ChamarGrid();
            }
        }
    }
}
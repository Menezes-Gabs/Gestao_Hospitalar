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
    public partial class ListMedico : Form
    {
        public ListMedico()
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
                CmdSql.Append("SELECT * FROM Medico ");
                CmdSql.Append("ORDER BY nomeMedico");

                Conexao.Cmd.Parameters.Clear();
                Conexao.StrSql = CmdSql.ToString();

                DataSet DS = Conexao.RetornarDataSet();
                
                dtMedicos.DataSource = DS.Tables[0];

                dtMedicos.Columns["idMedico"].Visible = false;
                dtMedicos.Columns["nascMedico"].Visible = false;
                dtMedicos.Columns["emailMedico"].Visible = false;

                dtMedicos.Columns["crmMedico"].HeaderText = "CRM";
                dtMedicos.Columns["nomeMedico"].HeaderText = "Nome";
                dtMedicos.Columns["especialidade"].HeaderText = "Espec.";
                dtMedicos.Columns["celularMedico"].HeaderText = "Celular";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar médicos: " + ex.Message);
            }
        }        
        private void ListMedico_Load(object sender, EventArgs e)
        {
            ChamarGrid();
        }
    }
}

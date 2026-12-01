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
    public partial class ListFrmMedico : Form
    {
        ClsConexao Conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();

        public ListFrmMedico()
        {
            InitializeComponent();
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

                DataGridMedico.Visible = true;
                DataGridMedico.DataSource = DS.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar médicos: " + ex.Message);
            }
        }

        private void ListFrmMedico_Load(object sender, EventArgs e)
        {
            ChamarGrid();
        }
    }
}

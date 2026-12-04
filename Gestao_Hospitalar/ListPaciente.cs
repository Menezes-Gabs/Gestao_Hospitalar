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
    public partial class ListPaciente : Form
    {
        public ListPaciente()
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
                CmdSql.Append("SELECT * FROM Paciente ");
                CmdSql.Append("ORDER BY nomePaciente");

                Conexao.Cmd.Parameters.Clear();
                Conexao.StrSql = CmdSql.ToString();

                DataSet DS = Conexao.RetornarDataSet();
                dtPacientes.DataSource = DS.Tables[0];

                // Oculta o ID do paciente
                dtPacientes.Columns["idPaciente"].Visible = false;

                // Personaliza os nomes das colunas
                dtPacientes.Columns["nomePaciente"].HeaderText = "Nome";
                dtPacientes.Columns["nascPaciente"].HeaderText = "Data de Nascimento";
                dtPacientes.Columns["generoPaciente"].HeaderText = "Gênero";
                dtPacientes.Columns["cpfPaciente"].HeaderText = "CPF";
                dtPacientes.Columns["fotoPaciente"].HeaderText = "Foto";

                // Formatação da data de nascimento
                dtPacientes.Columns["nascPaciente"].DefaultCellStyle.Format = "dd/MM/yyyy";

                // Padroniza o tamanho das linhas
                dtPacientes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                dtPacientes.RowTemplate.Height = 70;

                foreach (DataGridViewRow linha in dtPacientes.Rows)
                {
                    linha.Height = 70;
                }

                // Ajusta a imagem sem cortar ou distorcer
                DataGridViewImageColumn colunaFoto =
                    (DataGridViewImageColumn)dtPacientes.Columns["fotoPaciente"];

                colunaFoto.ImageLayout = DataGridViewImageCellLayout.Zoom;
                colunaFoto.DefaultCellStyle.NullValue = null;

                // Ajusta as colunas ao tamanho do grid
                dtPacientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dtPacientes.Columns["cpfPaciente"].FillWeight = 100;
                dtPacientes.Columns["nomePaciente"].FillWeight = 180;
                dtPacientes.Columns["nascPaciente"].FillWeight = 110;
                dtPacientes.Columns["fotoPaciente"].FillWeight = 80;
                dtPacientes.Columns["generoPaciente"].FillWeight = 90;

                // Configurações da listagem
                dtPacientes.AllowUserToAddRows = false;
                dtPacientes.AllowUserToResizeRows = false;
                dtPacientes.ReadOnly = true;
                dtPacientes.MultiSelect = false;
                dtPacientes.RowHeadersVisible = false;
                dtPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                // Remove a seleção automática
                dtPacientes.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar pacientes: " + ex.Message);
            }
        }

        private void ListPaciente_Load(object sender, EventArgs e)
        {
            ChamarGrid();
        }
    }
}

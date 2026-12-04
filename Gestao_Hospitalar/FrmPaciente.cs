
using MySql.Data.MySqlClient;
using Projetofinal_DellaTorrexxx;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestao_Hospitalar
{
    public partial class FrmPaciente : Form
    {
        ClsConexao Conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();

        public FrmPaciente()
        {
            InitializeComponent();

            ClsMenu.ConfigurarMenu(this, menuStrip1);
        }

        private void FrmPaciente_Load(object sender, EventArgs e)
        {
            pbPaciente.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void VoltaTamanho()
        {
            Height = 489;
            Width = 450;
        }

        private void LimparCampos()
        {
            txtCPF.Clear();
            txtNomeP.Clear();
            rdbFeminino.Checked = false;
            rdbMasculino.Checked = false;

            if (pbPaciente.Image != null)
            {
                pbPaciente.Image.Dispose();
                pbPaciente.Image = null;
            }

            dtpNascPac.Value = DateTime.Today;

            txtCPF.Focus();
        }

        private bool ValidarCampos()
        {
            string cpfLimpo = txtCPF.Text.Replace(".", "").Replace("-", "").Trim();

            // Verifica se os campos obrigatórios foram preenchidos
            if (!txtCPF.MaskCompleted ||
                string.IsNullOrWhiteSpace(txtNomeP.Text) ||
                (!rdbMasculino.Checked && !rdbFeminino.Checked) ||
                pbPaciente.Image == null)
            {
                MessageBox.Show("Preencha todos os campos obrigatórios (CPF, Nome, Gênero e Foto).");
                return false;
            }

            // Verifica os limites dos campos
            if (cpfLimpo.Length != 11 || txtNomeP.Text.Trim().Length > 50)
            {
                MessageBox.Show("CPF inválido ou nome acima do limite de 50 caracteres.");
                return false;
            }

            return true;
        }

        // Converte a imagem para bytes para salvar no banco
        private byte[] ImagemParaBytes(Image img)
        {
            if (img == null)
                return null;

            using (var ms = new MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }

        // Converte os bytes do banco novamente para imagem
        private Image BytesParaImagem(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return null;

            using (var ms = new MemoryStream(bytes))
            {
                using (var imgTemp = Image.FromStream(ms))
                {
                    return new Bitmap(imgTemp);
                }
            }
        }

        private void PreencherParametros()
        {
            string cpfLimpo = txtCPF.Text.Replace(".", "").Replace("-", "").Trim();

            string genero = rdbMasculino.Checked ? "Masculino" : "Feminino";

            byte[] fotoBytes = ImagemParaBytes(pbPaciente.Image);

            Conexao.Cmd.Parameters.Clear(); // limpeza de parametros anteriores

            Conexao.Cmd.Parameters.AddWithValue("@cpfPaciente", cpfLimpo);
            Conexao.Cmd.Parameters.AddWithValue("@nomePaciente", txtNomeP.Text.Trim());

            Conexao.Cmd.Parameters.Add("@fotoPaciente", MySqlDbType.LongBlob).Value =
                (object)fotoBytes ?? DBNull.Value;

            Conexao.Cmd.Parameters.AddWithValue("@nascPaciente", dtpNascPac.Value.Date);
            Conexao.Cmd.Parameters.AddWithValue("@generoPaciente", genero);
        }

        // EVENTOS DE CLICK - BOTOES
        // QUERY INSERT
        private void btnIncluir_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                CmdSql.Clear();

                CmdSql.Append("INSERT INTO Paciente (cpfPaciente, nomePaciente, generoPaciente, fotoPaciente, nascPaciente) ");
                CmdSql.Append("VALUES (@cpfPaciente, @nomePaciente, @generoPaciente, @fotoPaciente, @nascPaciente)");

                PreencherParametros();

                Conexao.StrSql = CmdSql.ToString();
                Conexao.ExecutarCmd();

                MessageBox.Show("Paciente cadastrado com sucesso!");

                LimparCampos();
                VoltaTamanho();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Duplicate entry"))
                    MessageBox.Show("Já existe um paciente cadastrado com esse CPF!");
                else
                    MessageBox.Show("Erro ao salvar: " + ex.Message);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            string cpfLimpo = txtCPF.Text.Replace(".", "").Replace("-", "").Trim();

            if (!txtCPF.MaskCompleted || cpfLimpo.Length != 11)
            {
                MessageBox.Show("Informe o CPF do paciente que deseja excluir.");
                return;
            }

            // danger zone -- confirmação do usuario
            if (MessageBox.Show("Deseja realmente excluir este paciente?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            try
            {
                CmdSql.Clear();
                CmdSql.Append("DELETE FROM Paciente WHERE cpfPaciente = @cpfPaciente");

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.AddWithValue("@cpfPaciente", cpfLimpo);

                Conexao.StrSql = CmdSql.ToString();

                int LinhasAfetadas = Conexao.ExecutarCmd();

                if (LinhasAfetadas > 0)
                {
                    MessageBox.Show("Paciente excluído com sucesso!");
                    LimparCampos();
                }
                else
                {
                    MessageBox.Show("Nenhum paciente encontrado com esse CPF.");
                }

                VoltaTamanho();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1451)
                    MessageBox.Show("Não é possível excluir: este paciente já possui agendamentos ou atendimentos registrados.");
                else
                    MessageBox.Show("Erro ao excluir: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir: " + ex.Message);
            }
        }

        private void btnPesqGeral_Click(object sender, EventArgs e)
        {
            ChamarGrid();

            Height = 489;
            Width = 918;
        }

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

                DataGridPaciente.Visible = true;
                DataGridPaciente.DataSource = DS.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar pacientes: " + ex.Message);
            }
        }

        private void btnPesqInd_Click(object sender, EventArgs e)
        {
            string cpfLimpo = txtCPF.Text.Replace(".", "").Replace("-", "").Trim();

            // Para pesquisar, somente o CPF é obrigatório
            if (!txtCPF.MaskCompleted || cpfLimpo.Length != 11)
            {
                MessageBox.Show("Informe o CPF do paciente para pesquisar.");
                txtCPF.Focus();
                return;
            }

            try
            {
                CmdSql.Clear();

                CmdSql.Append("SELECT p.nascPaciente, p.generoPaciente, p.fotoPaciente, p.nomePaciente, p.cpfPaciente ");
                CmdSql.Append("FROM Paciente AS p ");
                CmdSql.Append("WHERE p.cpfPaciente = @cpfPaciente");

                Conexao.StrSql = CmdSql.ToString();

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.AddWithValue("@cpfPaciente", cpfLimpo);

                DataSet DS = Conexao.RetornarDataSet();

                if (DS.Tables.Count == 0 || DS.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Paciente não localizado.");
                    return;
                }

                DataRow row = DS.Tables[0].Rows[0];

                txtCPF.Text = row["cpfPaciente"].ToString();
                txtNomeP.Text = row["nomePaciente"].ToString();

                if (!row.IsNull("nascPaciente"))
                {
                    DateTime dataNasc = Convert.ToDateTime(row["nascPaciente"]);
                    dtpNascPac.Value = dataNasc.Date;
                }

                string genero = row.IsNull("generoPaciente") ?
                    "" : row["generoPaciente"].ToString().Trim().ToUpper();

                rdbMasculino.Checked = (genero == "MASCULINO" || genero == "M");
                rdbFeminino.Checked = (genero == "FEMININO" || genero == "F");

                // Remove a imagem anterior
                if (pbPaciente.Image != null)
                {
                    pbPaciente.Image.Dispose();
                    pbPaciente.Image = null;
                }

                // Recupera a foto armazenada no banco
                if (!row.IsNull("fotoPaciente"))
                {
                    byte[] fotoBytes = row["fotoPaciente"] as byte[];
                    pbPaciente.Image = BytesParaImagem(fotoBytes);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao Pesquisar o paciente: " + ex.Message);
            }
        }

        // Seleciona a foto do paciente
        private void pbPaciente_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog arquivo = new OpenFileDialog())
            {
                arquivo.Title = "Selecione a foto do paciente";
                arquivo.Filter = "Arquivos de imagem|*.jpg;*.jpeg;*.png;*.bmp";
                arquivo.Multiselect = false;

                if (arquivo.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (Image imagem = Image.FromFile(arquivo.FileName))
                        {
                            Image novaImagem = new Bitmap(imagem);

                            if (pbPaciente.Image != null)
                            {
                                pbPaciente.Image.Dispose();
                            }

                            pbPaciente.Image = novaImagem;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao carregar a foto: " + ex.Message);
                    }
                }
            }
        }
    }
}

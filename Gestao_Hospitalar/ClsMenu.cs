using System;
using System.Windows.Forms;

namespace Gestao_Hospitalar
{
    //Mestre Carlos Video Aulas salvou este codigo    
    public static class ClsMenu
    {
        // MÉTODO 1 - Configuração inicial do menu
        // Recebe o formulário atual e seu componente MenuStrip.
        public static void ConfigurarMenu(Form atual, MenuStrip menu)
        {
            // Envia todos os itens do menu para serem configurados
            ConfigurarItens(atual, menu.Items);
        }

        // MÉTODO 2 - Configuração dos itens e submenus
        private static void ConfigurarItens(
            Form atual, ToolStripItemCollection itens)
        {
            // Percorre todos os componentes presentes no menu
            foreach (ToolStripItem item in itens)
            {
                // Verifica se o componente é um item de menu
                if (item is ToolStripMenuItem opcao)
                {
                    // Verifica se o item possui submenus
                    if (opcao.DropDownItems.Count > 0)
                    {
                        // Chama o próprio método para configurar
                        // os itens internos do submenu (recursividade)
                        ConfigurarItens(atual, opcao.DropDownItems);
                    }
                    else
                    {
                        // Associa automaticamente o evento Click.
                        // Não é necessário criar um evento individual
                        // para cada opção nos formulários
                        opcao.Click += (sender, e) =>
                        {
                            // Envia o nome do componente selecionado
                            // para o método responsável pela navegação
                            Navegar(atual, opcao.Name);
                        };
                    }
                }
            }
        }

        // MÉTODO 3 - SWITCH CASE
        // Identifica a opção selecionada pelo usuário e executa
        // a ação correspondente ao nome do componente
        private static void Navegar(Form atual, string opcao)
        {
            switch (opcao)
            {                
                // FORMULÁRIOS PRINCIPAIS                
                // Abre o formulário de agendamentos
                case "AgendamentoTSM":
                    AbrirFormulario<FrmAgendamento>(atual);
                    break;

                // Abre o formulário de cadastro de médicos
                case "MedicoTSM":
                    AbrirFormulario<FrmMedico>(atual);
                    break;

                // Abre o formulário de cadastro de pacientes
                case "PacienteTSM":
                    AbrirFormulario<FrmPaciente>(atual);
                    break;

                // Abre o formulário de atendimentos
                case "atendimentoTSM":
                    AbrirFormulario<frmAtendimento>(atual);
                    break;


                //listagens
                // Listagem dos médicos cadastrados
                case "ListMedico":
                    AbrirFormulario<ListMedico>(atual);
                    break;

                case "ListPaciente":
                    AbrirFormulario<ListPaciente>(atual);
                    break;

                // Listagem dos agendamentos realizados
                case "ListAgendamento":
                    AbrirFormulario<ListAgend>(atual);
                    break;

                // Listagem dos atendimentos por dia
                case "ListAtendimento":
                    AbrirFormulario<ListAtend>(atual);
                    break;

                // Listagem dos médicos por especialidade
                case "ListEspecMedica":
                    AbrirFormulario<ListMedicoEspec>(atual);
                    break;

                // Quantidade de atendimentos realizados por mês
                case "ListAtendimentoMensal":
                    AbrirFormulario<ListAtendMes>(atual);
                    break;
            }
        }

        // MÉTODO 4 - Abertura e reutilização dos formulários
        // O tipo genérico T permite utilizar o mesmo método
        // para abrir diferentes formulários do sistema.
        private static void AbrirFormulario<T>(Form atual)
            where T : Form, new()
        {
            // Verifica se o formulário selecionado já é o atual
            // Evita abrir outra instância da mesma tela
            if (atual is T)
                return;

            // Percorre todos os formulários abertos na aplicação           
            foreach (Form formulario in Application.OpenForms)
            {
                // Verifica se o formulário desejado já existe
                if (formulario is T)
                {
                    // Exibe o formulário existente
                    formulario.Show();

                    // Posiciona o formulário à frente dos demais
                    formulario.BringToFront();

                    // Oculta o formulário anterior
                    atual.Hide();

                    // Encerra o método para evitar duplicidade
                    return;
                }
            }

            // Cria uma nova instância do formulário
            T novoFormulario = new T();

            // Associa o evento de fechamento do formulário
            novoFormulario.FormClosed += (sender, e) =>
            {
                // Encerra toda a aplicação, incluindo
                // os formulários que estão ocultos
                if (e.CloseReason == CloseReason.UserClosing)
                {
                    Application.Exit();
                }
            };

            // Exibe o novo formulário
            novoFormulario.Show();

            // Oculta o formulário anterior
            atual.Hide();
        }
    }
}
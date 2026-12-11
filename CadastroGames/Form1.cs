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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
//Componentes para acessar arquivos e gerar JSON
using System.Text.Json;
using System.Text.Encodings.Web;

namespace CadastroGames
{
    public partial class Form1 : Form
    {
        // Guarda o caminho do arquivo quando o modo de edição estiver ativo
        private string arquivoEmEdicao = null;
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void ConfirmarCadastro_Click(object sender, EventArgs e)
        {
            // 1. Impede salvar se algum campo estiver vazio
            if (string.IsNullOrWhiteSpace(NomeJogo.Text) ||
                string.IsNullOrWhiteSpace(CategoriaBox.Text) ||
                string.IsNullOrWhiteSpace(PlataformaBox.Text))
            {
                MessageBox.Show("Preencha todos os campos antes de confirmar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Remove caracteres que o Windows proíbe em nomes de arquivos (como : / ? *)
            string nomeArquivo = NomeJogo.Text.Trim();
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                nomeArquivo = nomeArquivo.Replace(c.ToString(), "");
            }

            // 3. Define o caminho: Documentos\JogosWF\NomeDoJogo.txt
            string pastaDocumentos = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string caminhoArquivo = Path.Combine(pastaDocumentos, "JogosWF", $"{nomeArquivo}.txt");

            // 4. Monta o conteúdo que ficará dentro do arquivo
            string conteudo = $"Nome do Jogo: {NomeJogo.Text.Trim()}{Environment.NewLine}" +
                              $"Categoria: {CategoriaBox.Text}{Environment.NewLine}" +
                              $"Plataforma: {PlataformaBox.Text}";

            // Se estava editando e o nome do jogo mudou, remove o arquivo com o nome antigo
            if (!string.IsNullOrEmpty(arquivoEmEdicao) && File.Exists(arquivoEmEdicao) && arquivoEmEdicao != caminhoArquivo)
            {
                File.Delete(arquivoEmEdicao);
            }

            File.WriteAllText(caminhoArquivo, conteudo);

            // Sai do modo de edição após salvar
            arquivoEmEdicao = null;

            // 5. Salva o arquivo com o nome do jogo
            File.WriteAllText(caminhoArquivo, conteudo);

            // 6. Confirma e limpa os campos
            MessageBox.Show($"Arquivo '{nomeArquivo}.txt' salvo com sucesso!", "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Information);

            NomeJogo.Clear();
            CategoriaBox.SelectedIndex = -1;
            CategoriaBox.Text = string.Empty;
            PlataformaBox.SelectedIndex = -1;
            PlataformaBox.Text = string.Empty;
            NomeJogo.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Limpa o texto digitado em "Nome do Jogo"
            NomeJogo.Clear();

            // Limpa tanto o item selecionado quanto qualquer texto digitado nas ComboBox
            CategoriaBox.SelectedIndex = -1;
            CategoriaBox.Text = string.Empty;

            PlataformaBox.SelectedIndex = -1;
            PlataformaBox.Text = string.Empty;

            arquivoEmEdicao = null;

            // Coloca o cursor de volta no primeiro campo para facilitar o novo preenchimento
            NomeJogo.Focus();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cOnfirmarInscriçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1. Define a pasta inicial Documentos\JogosWF
            string pastaJogos = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "JogosWF");

            // 2. Configura a janela de seleção de arquivo (.txt)
            using (OpenFileDialog janelaAbrir = new OpenFileDialog())
            {
                janelaAbrir.Title = "Selecione o jogo cadastrado para confirmar inscrição";
                janelaAbrir.InitialDirectory = Directory.Exists(pastaJogos) ? pastaJogos : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                janelaAbrir.Filter = "Arquivos de Texto (*.txt)|*.txt";

                // 3. Se o usuário escolher um arquivo e clicar em "Abrir"
                if (janelaAbrir.ShowDialog() == DialogResult.OK)
                {
                    string caminhoTxt = janelaAbrir.FileName;
                    string[] linhas = File.ReadAllLines(caminhoTxt);

                    // Garante que o arquivo tenha as 3 linhas esperadas
                    if (linhas.Length < 3)
                    {
                        MessageBox.Show("O arquivo selecionado não está no formato esperado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 4. Extrai o texto que vem depois dos dois-pontos (:) em cada linha
                    Jogo jogoSelecionado = new Jogo
                    {
                        NomeDoJogo = linhas[0].Substring(linhas[0].IndexOf(':') + 1).Trim(),
                        Categoria = linhas[1].Substring(linhas[1].IndexOf(':') + 1).Trim(),
                        Plataforma = linhas[2].Substring(linhas[2].IndexOf(':') + 1).Trim()
                    };

                    // 5. Configura o JSON para ficar identado e manter acentos (ex: "Ação")
                    var opcoesJson = new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    };

                    string conteudoJson = JsonSerializer.Serialize(jogoSelecionado, opcoesJson);

                    // 6. Salva na mesma pasta trocando apenas a extensão .txt para .json
                    string caminhoJson = Path.ChangeExtension(caminhoTxt, ".json");
                    File.WriteAllText(caminhoJson, conteudoJson);

                    MessageBox.Show($"Inscrição confirmada!\nArquivo JSON gerado em:\n{caminhoJson}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string pastaJogos = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "JogosWF");

            using (OpenFileDialog janelaAbrir = new OpenFileDialog())
            {
                janelaAbrir.Title = "Selecione o jogo que deseja editar";
                janelaAbrir.InitialDirectory = Directory.Exists(pastaJogos) ? pastaJogos : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                janelaAbrir.Filter = "Arquivos de Texto (*.txt)|*.txt";

                if (janelaAbrir.ShowDialog() == DialogResult.OK)
                {
                    string caminhoTxt = janelaAbrir.FileName;
                    string[] linhas = File.ReadAllLines(caminhoTxt);

                    if (linhas.Length < 3)
                    {
                        MessageBox.Show("O arquivo selecionado não está no formato esperado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Preenche os campos da tela com as informações do arquivo
                    NomeJogo.Text = linhas[0].Substring(linhas[0].IndexOf(':') + 1).Trim();
                    CategoriaBox.Text = linhas[1].Substring(linhas[1].IndexOf(':') + 1).Trim();
                    PlataformaBox.Text = linhas[2].Substring(linhas[2].IndexOf(':') + 1).Trim();

                    // Marca este arquivo como o que está sendo editado no momento
                    arquivoEmEdicao = caminhoTxt;
                    NomeJogo.Focus();
                }
            }
        }

        private void excluirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1. Define a pasta inicial Documentos\JogosWF
            string pastaJogos = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "JogosWF");

            // 2. Configura a janela de seleção filtrando apenas arquivos .json
            using (OpenFileDialog janelaAbrir = new OpenFileDialog())
            {
                janelaAbrir.Title = "Selecione o arquivo JSON para desserializar e excluir";
                janelaAbrir.InitialDirectory = Directory.Exists(pastaJogos) ? pastaJogos : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                janelaAbrir.Filter = "Arquivos JSON (*.json)|*.json";

                if (janelaAbrir.ShowDialog() == DialogResult.OK)
                {
                    string caminhoJson = janelaAbrir.FileName;

                    try
                    {
                        // 3. Lê o texto do arquivo JSON e desserializa de volta para um objeto Jogo
                        string conteudoJson = File.ReadAllText(caminhoJson);
                        Jogo jogoDeserializado = JsonSerializer.Deserialize<Jogo>(conteudoJson);

                        if (jogoDeserializado == null)
                        {
                            MessageBox.Show("Não foi possível ler os dados do arquivo JSON.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // 4. Exibe os dados desserializados e pede confirmação para excluir
                        DialogResult confirmar = MessageBox.Show(
                            $"Dados encontrados no arquivo:\n\n" +
                            $"Nome do Jogo: {jogoDeserializado.NomeDoJogo}\n" +
                            $"Categoria: {jogoDeserializado.Categoria}\n" +
                            $"Plataforma: {jogoDeserializado.Plataforma}\n\n" +
                            $"Deseja realmente excluir este arquivo?",
                            "Confirmar Exclusão",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        // 5. Exclui o arquivo .json se o usuário clicar em "Sim"
                        if (confirmar == DialogResult.Yes)
                        {
                            // Cria a subpasta Documentos\JogosWF\Canceladas se ainda não existir
                            string pastaCanceladas = Path.Combine(pastaJogos, "Canceladas");
                            Directory.CreateDirectory(pastaCanceladas);

                            // Salva os dados que foram desserializados do JSON em um arquivo .txt na pasta Canceladas
                            string nomeArquivo = Path.GetFileNameWithoutExtension(caminhoJson) + ".txt";
                            string caminhoCancelado = Path.Combine(pastaCanceladas, nomeArquivo);

                            string conteudoDeserializado = $"INSCRIÇÃO CANCELADA{Environment.NewLine}" +
                                                           $"Nome do Jogo: {jogoDeserializado.NomeDoJogo}{Environment.NewLine}" +
                                                           $"Categoria: {jogoDeserializado.Categoria}{Environment.NewLine}" +
                                                           $"Plataforma: {jogoDeserializado.Plataforma}";

                            File.WriteAllText(caminhoCancelado, conteudoDeserializado);

                            // Remove o arquivo .json da pasta de inscrições confirmadas
                            File.Delete(caminhoJson);

                            MessageBox.Show("Inscrição cancelada e movida para o histórico de canceladas!", "Exclusão", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (JsonException)
                    {
                        MessageBox.Show("O arquivo selecionado não possui um formato JSON válido.", "Erro de Desserialização", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void inscriçõesConfirmadasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1. Aponta para a pasta Documentos\JogosWF
            string pastaJogos = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "JogosWF");

            // 2. Abre a janela filtrando apenas os arquivos serializados (.json)
            using (OpenFileDialog janelaAbrir = new OpenFileDialog())
            {
                janelaAbrir.Title = "Selecione uma inscrição confirmada";
                janelaAbrir.InitialDirectory = Directory.Exists(pastaJogos) ? pastaJogos : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                janelaAbrir.Filter = "Inscrições Confirmadas (*.json)|*.json";

                if (janelaAbrir.ShowDialog() == DialogResult.OK)
                {
                    string caminhoArquivo = janelaAbrir.FileName;
                    string nomeArquivo = Path.GetFileName(caminhoArquivo);

                    try
                    {
                        // 3. Lê e desserializa o arquivo JSON para exibir os dados
                        string conteudoJson = File.ReadAllText(caminhoArquivo);
                        Jogo jogo = JsonSerializer.Deserialize<Jogo>(conteudoJson);

                        if (jogo != null)
                        {
                            string info = $"INSCRIÇÃO CONFIRMADA\n\n" +
                                          $"Nome do Jogo: {jogo.NomeDoJogo}\n" +
                                          $"Categoria: {jogo.Categoria}\n" +
                                          $"Plataforma: {jogo.Plataforma}";

                            MessageBox.Show(info, $"Detalhes - {nomeArquivo}", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (JsonException)
                    {
                        MessageBox.Show("Erro ao ler o arquivo JSON selecionado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void incriçõesCanceladasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1. Aponta para a subpasta Documentos\JogosWF\Canceladas
            string pastaCanceladas = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "JogosWF", "Canceladas");
            Directory.CreateDirectory(pastaCanceladas);

            // 2. Abre a janela de seleção mostrando os arquivos desserializados (.txt)
            using (OpenFileDialog janelaAbrir = new OpenFileDialog())
            {
                janelaAbrir.Title = "Selecione uma inscrição cancelada";
                janelaAbrir.InitialDirectory = pastaCanceladas;
                janelaAbrir.Filter = "Inscrições Canceladas (*.txt)|*.txt";

                if (janelaAbrir.ShowDialog() == DialogResult.OK)
                {
                    string conteudo = File.ReadAllText(janelaAbrir.FileName);
                    string nomeArquivo = Path.GetFileName(janelaAbrir.FileName);

                    MessageBox.Show(conteudo, $"Detalhes - {nomeArquivo}", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
    public class Jogo
    {
        public string NomeDoJogo { get; set; }
        public string Categoria { get; set; }
        public string Plataforma { get; set; }
    }
}

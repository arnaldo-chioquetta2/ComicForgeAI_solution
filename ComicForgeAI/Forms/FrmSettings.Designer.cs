namespace ComicForgeAI.Forms
{
    partial class FrmSettings
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtMixtralKey, txtGeminiKey, txtOpenAiKey, txtGrogKey, txtMixtralModel, txtGeminiTextModel, txtGeminiImageModel, txtOpenAiTextModel, txtOpenAiImageModel, txtGrogModel;
        private System.Windows.Forms.ComboBox cbText, cbReview, cbImage, cbAnalysis;
        private System.Windows.Forms.NumericUpDown numIterations, numPages;
        private System.Windows.Forms.CheckBox chkVerifyResponse, chkUsePages, chkRender, chkPromptOnly;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            var table = new System.Windows.Forms.TableLayoutPanel { Dock = System.Windows.Forms.DockStyle.Fill, ColumnCount = 2, RowCount = 24, AutoScroll = true, Padding = new System.Windows.Forms.Padding(12) };
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 230)); table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100));
            System.Windows.Forms.TextBox T(bool password=false) { var t = new System.Windows.Forms.TextBox { Dock = System.Windows.Forms.DockStyle.Fill, UseSystemPasswordChar = password }; return t; }
            System.Windows.Forms.ComboBox C() { var c = new System.Windows.Forms.ComboBox { Dock = System.Windows.Forms.DockStyle.Fill, DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList }; c.Items.AddRange(new object[] { "Mixtral", "Gemini", "OpenAI", "GROG" }); return c; }
            txtMixtralKey=T(true); txtGeminiKey=T(true); txtOpenAiKey=T(true); txtGrogKey=T(true); cbText=C(); cbReview=C(); cbImage=C(); cbAnalysis=C();
            txtMixtralModel=T(); txtGeminiTextModel=T(); txtGeminiImageModel=T(); txtOpenAiTextModel=T(); txtOpenAiImageModel=T(); txtGrogModel=T();
            numIterations=new System.Windows.Forms.NumericUpDown{Dock=System.Windows.Forms.DockStyle.Left,Minimum=1,Maximum=50}; numPages=new System.Windows.Forms.NumericUpDown{Dock=System.Windows.Forms.DockStyle.Left,Minimum=0,Maximum=999};
            chkVerifyResponse=new System.Windows.Forms.CheckBox{Text="Ativar revisão automática",Dock=System.Windows.Forms.DockStyle.Left}; chkUsePages=new System.Windows.Forms.CheckBox{Text="Usar quantidade definida",Dock=System.Windows.Forms.DockStyle.Left}; chkRender=new System.Windows.Forms.CheckBox{Text="Renderizar internamente",Dock=System.Windows.Forms.DockStyle.Left}; chkPromptOnly=new System.Windows.Forms.CheckBox{Text="Exportar apenas prompts",Dock=System.Windows.Forms.DockStyle.Left};
            int r=0; void Row(string l, System.Windows.Forms.Control c){ table.Controls.Add(new System.Windows.Forms.Label{Text=l,Dock=System.Windows.Forms.DockStyle.Fill,TextAlign=System.Drawing.ContentAlignment.MiddleLeft},0,r); table.Controls.Add(c,1,r++); }
            Row("Chave Mixtral",txtMixtralKey); Row("Chave Gemini",txtGeminiKey); Row("Chave OpenAI",txtOpenAiKey); Row("Chave GROG",txtGrogKey); Row("Provedor texto",cbText); Row("Provedor revisão",cbReview); Row("Provedor imagem",cbImage); Row("Provedor análise",cbAnalysis); Row("Modelo Mixtral",txtMixtralModel); Row("Modelo Gemini texto",txtGeminiTextModel); Row("Modelo Gemini imagem",txtGeminiImageModel); Row("Modelo OpenAI texto",txtOpenAiTextModel); Row("Modelo OpenAI imagem",txtOpenAiImageModel); Row("Modelo GROG",txtGrogModel); Row("Máximo de iterações",numIterations); Row("Verificação da resposta",chkVerifyResponse); Row("Quantidade de páginas",numPages); Row("",chkUsePages); Row("",chkRender); Row("",chkPromptOnly);
            var buttons = new System.Windows.Forms.FlowLayoutPanel { Dock = System.Windows.Forms.DockStyle.Bottom, Height = 44, FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft };
            var ok = new System.Windows.Forms.Button { Text = "Salvar", Width = 100 }; ok.Click += Ok_Click; var cancel = new System.Windows.Forms.Button { Text = "Cancelar", Width = 100, DialogResult = System.Windows.Forms.DialogResult.Cancel };
            buttons.Controls.Add(ok); buttons.Controls.Add(cancel); Controls.Add(table); Controls.Add(buttons); Text = "Configurações"; Width = 760; Height = 620; StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        }
    }
}

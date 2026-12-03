using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Windows.Forms;

public class Suggestion {
    public int Start; public int Length; public string Before; public string After; public string Note;
    public override string ToString() { return "“"+Before+"” → “"+After+"”  |  posição "+(Start+1); }
}
public class Session {
    public int Version=2;
    public string Original="", Revised="";
    public List<string> History=new List<string>();
}
public static class Lab {
    public const int Limit=100000;
    public static readonly Regex Tokens=new Regex(@"[\p{L}\p{N}]+(?:[-’'][\p{L}\p{N}]+)*");
    public static readonly Regex Protected=new Regex(@"```[\s\S]*?(?:```|$)|`[^`\r\n]*(?:`|$)|""[^""]*(?:""|$)|“[^”]*(?:”|$)|«[^»]*(?:»|$)|https?://[^\s<>]+|\[[^\]]*\](?:\([^\r\n)]*\))?|\([^)]*\b(?:19|20)\d{2}[a-z]?[^)]*\)");
    static readonly string[,] Rules={
        {"com o objetivo de","para","Simplificação de finalidade; confira o encaixe da frase."},
        {"com a finalidade de","para","Simplificação de finalidade."},
        {"com o intuito de","para","Simplificação de finalidade."},
        {"a fim de","para","Mantém uma relação de finalidade; confirme no contexto."},
        {"no que diz respeito a","em relação a","Confira a preposição e eventual crase após a troca."},
        {"no que se refere a","em relação a","Confira a preposição e eventual crase após a troca."},
        {"por intermédio de","por meio de","Confira se o intermediário mantém o mesmo sentido."},
        {"na eventualidade de","no caso de","A alternativa pode reduzir a ênfase na possibilidade."},
        {"nos dias atuais","atualmente","Forma mais curta para referência ao presente."},
        {"no momento atual","atualmente","Confira se você se refere ao presente em geral ou a um instante específico."},
        {"em virtude de","por causa de","Alternativa menos formal; avalie a adequação ao gênero."},
        {"uma vez que","já que","Só aceite com sentido causal. Pode ser inadequado com sentido temporal."},
        {"tendo em vista que","considerando que","Pode alterar a nuance argumentativa. Confira o contexto."}
    };
    public static List<Suggestion> Suggest(string text) {
        var spans=Protected.Matches(text).Cast<Match>().ToList(); var found=new List<Suggestion>();
        // Reference section is excluded from automatic suggestions.
        Match refs=Regex.Match(text,@"(?im)^\s*(?:#{1,6}\s*)?(?:referências(?: bibliográficas)?|bibliografia)\s*:?\s*$");
        for(int i=0;i<Rules.GetLength(0);i++) {
            string after=Rules[i,1],note=Rules[i,2];
            foreach(Match m in Regex.Matches(text,@"(?<![\p{L}\p{N}_])"+Regex.Escape(Rules[i,0])+@"(?![\p{L}\p{N}_])",RegexOptions.IgnoreCase)) {
                if((refs.Success && m.Index>=refs.Index) || spans.Any(x=>m.Index<x.Index+x.Length && m.Index+m.Length>x.Index)) continue;
                string replacement=after;
                if(m.Value==m.Value.ToUpperInvariant()) replacement=after.ToUpperInvariant();
                else if(char.IsUpper(m.Value[0])) replacement=char.ToUpper(after[0])+after.Substring(1);
                found.Add(new Suggestion {Start=m.Index,Length=m.Length,Before=m.Value,After=replacement,Note=note});
            }
        }
        return found.OrderBy(x=>x.Start).ToList();
    }
    public static string Apply(string text,Suggestion s) {
        if(s.Start<0 || s.Start+s.Length>text.Length || text.Substring(s.Start,s.Length)!=s.Before) throw new InvalidOperationException("O texto mudou. Atualize a análise antes de aplicar a sugestão.");
        return text.Remove(s.Start,s.Length).Insert(s.Start,s.After);
    }
    public static string Metrics(string text) {
        var words=Tokens.Matches(text).Cast<Match>().Select(x=>x.Value.ToLowerInvariant()).ToList();
        // Decimal dots do not end sentences; abbreviations remain a documented approximation.
        var lengths=Regex.Split(text,@"(?<!\d)[.!?]+(?:\s+|$)|[.!?]+(?=\s+[A-ZÁÉÍÓÚÂÊÔÃÕÇ])|\r?\n").Select(x=>Tokens.Matches(x).Count).Where(x=>x>0).ToList();
        double mean=lengths.Count==0?0:lengths.Average();
        double sd=lengths.Count==0?0:Math.Sqrt(lengths.Average(x=>(x-mean)*(x-mean)));
        int paragraphs=Regex.Split(text.Trim(),@"(?:\r?\n\s*){2,}").Count(x=>!string.IsNullOrWhiteSpace(x));
        string stop=" a o as os um uma uns umas de da do das dos em na no nas nos e ou que se para por com ao aos à às é são foi ser como mais não sua seu suas seus esse essa isso este esta também pelo pela pelos pelas já ";
        var frequent=words.Where(x=>x.Length>3 && !stop.Contains(" "+x+" ")).GroupBy(x=>x).Where(g=>g.Count()>=3).OrderByDescending(g=>g.Count()).ThenBy(g=>g.Key).Take(12).Select(g=>g.Key+" ("+g.Count()+")");
        string[] connectors={"portanto","contudo","entretanto","além disso","porém","assim","desse modo","nesse sentido","por conseguinte","ademais"};
        var connect=connectors.Select(x=>new {Word=x,Count=Regex.Matches(text,@"\b"+x+@"\b",RegexOptions.IgnoreCase).Count}).Where(x=>x.Count>0).Select(x=>x.Word+" ("+x.Count+")");
        return "Palavras: "+words.Count+"    |    Caracteres: "+text.Length+"    |    Parágrafos: "+paragraphs+
            "\r\nFrases/trechos estimados: "+lengths.Count+"    |    Média: "+mean.ToString("0.0")+" palavras\r\nVariação do comprimento (desvio-padrão): "+sd.ToString("0.0")+
            "    |    Trechos acima de 35 palavras: "+lengths.Count(x=>x>35)+
            "\r\n\r\nPALAVRAS FREQUENTES (3 ou mais ocorrências)\r\n"+(frequent.Any()?string.Join(", ",frequent):"Nenhuma no filtro atual.")+
            "\r\n\r\nCONECTORES DO CATÁLOGO\r\n"+(connect.Any()?string.Join(", ",connect):"Nenhum encontrado.")+
            "\r\n\r\nContagens aproximadas. Parágrafos são separados por linhas em branco. Abreviações, listas e referências podem afetar a segmentação. Repetição pode ser necessária em textos técnicos. Estas medidas não identificam autoria.";
    }
    public static string Sensitive(string a,string b) {
        string pattern=@"\b\d+(?:[.,]\d+)*(?:\s*%)?|“[^”]*”|""[^""]*""|\([^)]*\b(?:19|20)\d{2}[a-z]?[^)]*\)|\[[^\]]*\]|https?://[^\s<>]+";
        var left=Regex.Matches(a,pattern).Cast<Match>().Select(x=>x.Value).ToList();
        var right=Regex.Matches(b,pattern).Cast<Match>().Select(x=>x.Value).ToList();
        return left.SequenceEqual(right)?"Números e citações reconhecidos: sequência preservada. Isso não verifica fatos ou todas as referências.":"ATENÇÃO: mudou a sequência de números, citações ou links reconhecidos. Confira os destaques nos dois textos.";
    }
    public static string Report(Session s) { return "TEXTO NATURAL — RELATÓRIO OFFLINE\r\n"+DateTime.Now.ToString("yyyy-MM-dd HH:mm")+"\r\n\r\nORIGINAL\r\n"+s.Original+"\r\n\r\nREVISÃO\r\n"+s.Revised+"\r\n\r\nANÁLISE DO ORIGINAL\r\n"+Metrics(s.Original)+"\r\n\r\nANÁLISE DA REVISÃO\r\n"+Metrics(s.Revised)+"\r\n\r\n"+Sensitive(s.Original,s.Revised)+"\r\n\r\nHISTÓRICO DE AÇÕES\r\n"+string.Join("\r\n",s.History)+"\r\n\r\nSem teste de detector ou garantia de classificação. Edições manuais ficam no texto final; o histórico registra ações, não cada tecla."; }
    public static Session Read(string json) {
        var s=new JavaScriptSerializer {MaxJsonLength=4000000}.Deserialize<Session>(json);
        if(s==null || s.Version!=2 || s.Original==null || s.Revised==null || s.History==null || s.Original.Length>Limit || s.Revised.Length>Limit || s.History.Count>10000 || s.History.Any(x=>x==null)) throw new InvalidDataException("Sessão inválida ou incompatível."); return s;
    }
    public static string Json(Session s) {return new JavaScriptSerializer {MaxJsonLength=4000000}.Serialize(s);}
    public static void Tests() {
        Action<bool,string> check=(ok,msg)=>{if(!ok)throw new Exception(msg);};
        string text="Com o objetivo de estudar 12 amostras, a fim de comparar. “a fim de” (Silva, 2026)\n\nReferências\nCom o objetivo de pesquisar.";
        var list=Suggest(text); check(list.Count==2,"Sugestões/proteção");
        string revised=Apply(text,list[1]); revised=Apply(revised,list[0]);
        check(revised.StartsWith("Para estudar 12 amostras, para comparar."),"Aplicação por posição");
        check(Suggest("“a fim de” `a fim de` [a fim de](url) (A fim de, 2026)").Count==0,"Áreas protegidas");
        check(Suggest("Com o objetivo de estudar.").Single().After=="Para","Maiúscula");
        bool stale=false; try {Apply("Outro texto",list[0]);}catch(InvalidOperationException){stale=true;} check(stale,"Sugestão desatualizada");
        check(Metrics("").Contains("Palavras: 0"),"Vazio"); check(Metrics("Olá mundo.\n\nOutro texto.").Contains("Parágrafos: 2"),"Parágrafos");
        check(Sensitive("12 (Silva, 2026)","13 (Silva, 2026)").StartsWith("ATENÇÃO"),"Proteção numérica");
        var session=new Session {Original=text,Revised=revised}; session.History.Add("Aceita");
        var copy=Read(Json(session)); check(copy.Revised==revised && copy.History.Count==1,"Sessão UTF-8");
        bool invalid=false; try{Read("{\"Version\":9}");}catch(InvalidDataException){invalid=true;} check(invalid,"Validação de sessão");
    }
}

public class LabForm : Form {
    RichTextBox original=Editor(),revised=Editor(),analysis=Editor(),history=Editor();
    ListBox suggestions=new ListBox {Dock=DockStyle.Fill,HorizontalScrollbar=true};
    Label status=new Label {Dock=DockStyle.Fill},detail=new Label {Dock=DockStyle.Fill};
    TabControl tabs=new TabControl {Dock=DockStyle.Fill};
    Session session=new Session(); HashSet<string> rejected=new HashSet<string>();
    bool changing=false,dirty=false,active=false; string analyzed="";
    static RichTextBox Editor() {return new RichTextBox {Dock=DockStyle.Fill,Font=new Font("Segoe UI",11),DetectUrls=false,AcceptsTab=true,MaxLength=Lab.Limit,BorderStyle=BorderStyle.FixedSingle};}
    public LabForm() {
        Text="Texto Natural — laboratório offline"; Size=new Size(1200,850); MinimumSize=new Size(980,720); StartPosition=FormStartPosition.CenterScreen;
        Font=new Font("Segoe UI",10); BackColor=Color.FromArgb(246,247,249);
        var root=new TableLayoutPanel {Dock=DockStyle.Fill,Padding=new Padding(18),ColumnCount=1,RowCount=7}; Controls.Add(root);
        foreach(int h in new[]{38,30,42}) root.RowStyles.Add(new RowStyle(SizeType.Absolute,h));
        root.RowStyles.Add(new RowStyle(SizeType.Percent,55)); root.RowStyles.Add(new RowStyle(SizeType.Absolute,42)); root.RowStyles.Add(new RowStyle(SizeType.Percent,45)); root.RowStyles.Add(new RowStyle(SizeType.Absolute,48));
        root.Controls.Add(new Label {Text="Texto Natural",Font=new Font("Segoe UI",21,FontStyle.Bold),AutoSize=true},0,0);
        root.Controls.Add(new Label {Text="Revisão assistida em português. Offline, sem API e sem estimativa de autoria.",Dock=DockStyle.Fill},0,1);
        var top=new FlowLayoutPanel {Dock=DockStyle.Fill}; root.Controls.Add(top,0,2);
        Button(top,"Novo texto",NewText); Button(top,"Abrir texto",OpenText); Button(top,"Iniciar revisão",StartReview); Button(top,"Abrir sessão",OpenSession); Button(top,"Salvar sessão",()=>{SaveSession();}); Button(top,"Exemplo",Example);
        var columns=new TableLayoutPanel {Dock=DockStyle.Fill,ColumnCount=2,RowCount=2}; columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50)); columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50)); columns.RowStyles.Add(new RowStyle(SizeType.Absolute,26)); columns.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        columns.Controls.Add(new Label {Text="ORIGINAL",AutoSize=true},0,0); columns.Controls.Add(new Label {Text="REVISÃO EDITÁVEL",AutoSize=true},1,0); columns.Controls.Add(original,0,1); columns.Controls.Add(revised,1,1); root.Controls.Add(columns,0,3);
        revised.ReadOnly=true;
        var actions=new FlowLayoutPanel {Dock=DockStyle.Fill}; root.Controls.Add(actions,0,4);
        Button(actions,"Atualizar análise",RefreshAnalysis); Button(actions,"Comparar",Compare); Button(actions,"Copiar revisão",()=>{if(revised.TextLength>0)Clipboard.SetText(revised.Text);}); Button(actions,"Exportar TXT",()=>Export(false)); Button(actions,"Exportar relatório",()=>Export(true));
        root.Controls.Add(tabs,0,5);
        var page=new TabPage("Sugestões"); tabs.TabPages.Add(page);
        var area=new TableLayoutPanel {Dock=DockStyle.Fill,RowCount=3,ColumnCount=1}; area.RowStyles.Add(new RowStyle(SizeType.Percent,100)); area.RowStyles.Add(new RowStyle(SizeType.Absolute,45)); area.RowStyles.Add(new RowStyle(SizeType.Absolute,40)); page.Controls.Add(area);
        area.Controls.Add(suggestions,0,0); area.Controls.Add(detail,0,1);
        var accept=new FlowLayoutPanel {Dock=DockStyle.Fill}; area.Controls.Add(accept,0,2); Button(accept,"Aceitar selecionada",Accept); Button(accept,"Rejeitar selecionada",Reject); Button(accept,"Reconsiderar rejeitadas",()=>{rejected.Clear();RefreshAnalysis();});
        analysis.ReadOnly=true; history.ReadOnly=true; Tab("Análise e comparação",analysis); Tab("Histórico",history);
        status.Text="Cole um texto à esquerda e clique em Iniciar revisão. Use Exemplo para conhecer o fluxo."; root.Controls.Add(status,0,6);
        suggestions.SelectedIndexChanged+=delegate {var s=suggestions.SelectedItem as Suggestion; detail.Text=s==null?"":s.Note; if(s!=null && revised.Text==analyzed){revised.Select(s.Start,s.Length); revised.ScrollToCaret();}};
        original.TextChanged+=delegate {if(!changing)dirty=true;};
        revised.TextChanged+=delegate {if(!changing){rejected.Clear();dirty=true;status.Text="Revisão alterada. Atualize a análise para renovar métricas e sugestões.";suggestions.Items.Clear();detail.Text="";}};
        FormClosing+=delegate(object sender,FormClosingEventArgs e){if(!MayDiscard())e.Cancel=true;};
    }
    void Tab(string title,Control c){var t=new TabPage(title);t.Controls.Add(c);tabs.TabPages.Add(t);}
    void Button(FlowLayoutPanel p,string label,Action action){var b=new Button {Text=label,AutoSize=true,Height=32};p.Controls.Add(b);b.Click+=delegate{try{action();}catch(Exception ex){MessageBox.Show(this,ex.Message,"Não foi possível concluir",MessageBoxButtons.OK,MessageBoxIcon.Information);}};}
    bool MayDiscard(){return !dirty || MessageBox.Show(this,"Há alterações que não foram salvas em uma sessão. Deseja descartá-las?","Alterações não salvas",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes;}
    static void Validate(string text){if(text.Length>Lab.Limit)throw new InvalidDataException("Use até 100 mil caracteres por sessão.");}
    void SetTexts(string a,string b,bool started){changing=true;original.Text=a;revised.Text=b;original.ReadOnly=started;revised.ReadOnly=!started;active=started;changing=false;}
    void AddHistory(string value){session.History.Add(DateTime.Now.ToString("HH:mm:ss")+" — "+value);dirty=true;}
    void Sync(){Validate(original.Text);Validate(revised.Text);session.Original=original.Text;session.Revised=revised.Text;}
    void StartReview(){if(string.IsNullOrWhiteSpace(original.Text)){status.Text="Cole um texto no painel Original.";return;}Validate(original.Text);if(active && !MayDiscard())return; session=new Session();rejected.Clear();SetTexts(original.Text,original.Text,true);AddHistory("Revisão iniciada; original preservado.");RefreshAnalysis();}
    void RefreshAnalysis(){if(!active){status.Text="Clique em Iniciar revisão primeiro.";return;}Sync();analyzed=revised.Text;suggestions.Items.Clear();foreach(var s in Lab.Suggest(analyzed))if(!rejected.Contains(Key(s)))suggestions.Items.Add(s);analysis.Text="ORIGINAL\r\n"+Lab.Metrics(original.Text)+"\r\n\r\nREVISÃO\r\n"+Lab.Metrics(revised.Text)+"\r\n\r\n"+Lab.Sensitive(original.Text,revised.Text);history.Text=string.Join("\r\n",session.History);detail.Text=suggestions.Items.Count==0?"Nenhuma sugestão pendente. Você pode editar a revisão livremente.":"Selecione uma sugestão para localizar o trecho e ler a observação.";status.Text=suggestions.Items.Count+" sugestão(ões) pendente(s). "+Lab.Sensitive(original.Text,revised.Text);}
    string Key(Suggestion s){return s.Start+"|"+s.Before;}
    void Accept(){var s=suggestions.SelectedItem as Suggestion;if(s==null)return;if(analyzed!=revised.Text)throw new InvalidOperationException("Atualize a análise.");string next=Lab.Apply(revised.Text,s);Validate(next);changing=true;revised.Text=next;changing=false;AddHistory("Aceita na posição "+(s.Start+1)+": “"+s.Before+"” → “"+s.After+"”.");var shifted=new HashSet<string>();foreach(string key in rejected){int split=key.IndexOf('|');int pos=int.Parse(key.Substring(0,split));if(pos>s.Start)pos+=s.After.Length-s.Length;shifted.Add(pos+key.Substring(split));}rejected=shifted;RefreshAnalysis();}
    void Reject(){var s=suggestions.SelectedItem as Suggestion;if(s==null)return;rejected.Add(Key(s));AddHistory("Rejeitada na posição "+(s.Start+1)+": “"+s.Before+"” → “"+s.After+"”.");RefreshAnalysis();}
    void Compare(){if(!active)return;RefreshAnalysis();int prefix=0;string a=original.Text,b=revised.Text;while(prefix<Math.Min(a.Length,b.Length)&&a[prefix]==b[prefix])prefix++;int suffix=0;while(suffix<a.Length-prefix && suffix<b.Length-prefix && a[a.Length-1-suffix]==b[b.Length-1-suffix])suffix++;Highlight(original,prefix,a.Length-prefix-suffix);Highlight(revised,prefix,b.Length-prefix-suffix);analysis.AppendText("\r\n\r\nCOMPARAÇÃO VISUAL\r\n"+(a==b?"Os textos são idênticos.":"Azul: intervalo entre a primeira e a última diferença (pode incluir partes iguais). Amarelo: números e citações reconhecidos, com prioridade sobre azul. O histórico detalha as sugestões aceitas."));tabs.SelectedIndex=1;}
    void Highlight(RichTextBox box,int start,int length){int pos=box.SelectionStart;box.SelectAll();box.SelectionBackColor=Color.White;if(length>0){box.Select(start,length);box.SelectionBackColor=Color.FromArgb(216,235,249);}foreach(Match m in Regex.Matches(box.Text,@"\b\d+(?:[.,]\d+)*(?:\s*%)?|“[^”]*”|""[^""]*""|\([^)]*\b(?:19|20)\d{2}[^)]*\)|\[[^\]]*\]")){box.Select(m.Index,m.Length);box.SelectionBackColor=Color.FromArgb(255,239,175);}box.Select(Math.Min(pos,box.TextLength),0);}
    string LoadFile(string path){if(new FileInfo(path).Length>4000000)throw new InvalidDataException("Arquivo muito grande (máximo 4 MB).");return File.ReadAllText(path,new UTF8Encoding(false,true));}
    void NewText(){if(!MayDiscard())return;session=new Session();rejected.Clear();SetTexts("","",false);suggestions.Items.Clear();analysis.Clear();history.Clear();detail.Text="";dirty=false;status.Text="Cole um novo texto e clique em Iniciar revisão.";original.Focus();}
    void OpenText(){using(var d=new OpenFileDialog {Filter="Texto UTF-8 (*.txt;*.md)|*.txt;*.md"})if(d.ShowDialog()==DialogResult.OK){string text=LoadFile(d.FileName);Validate(text);if(!MayDiscard())return;session=new Session();SetTexts(text,"",false);rejected.Clear();suggestions.Items.Clear();analysis.Clear();history.Clear();detail.Text="";dirty=true;status.Text="Texto carregado. Clique em Iniciar revisão.";}}
    void Example(){if(!MayDiscard())return;session=new Session();SetTexts("Com o objetivo de avaliar o projeto, foram analisadas 12 amostras (Silva, 2026). Além disso, o projeto permitiu comparar resultados. O projeto ainda precisa de testes.\n\nUma vez que os dados são preliminares, a conclusão exige cuidado. A citação “com o objetivo de avaliar” deve permanecer intacta.","",false);dirty=false;StartReview();status.Text="Exemplo fictício carregado. Selecione uma sugestão e aceite ou rejeite.";}
    void OpenSession(){using(var d=new OpenFileDialog {Filter="Sessão Texto Natural (*.json)|*.json"})if(d.ShowDialog()==DialogResult.OK){Session loaded=Lab.Read(LoadFile(d.FileName));if(!MayDiscard())return;session=loaded;rejected.Clear();SetTexts(loaded.Original,loaded.Revised,true);RefreshAnalysis();dirty=false;status.Text="Sessão recuperada. Sugestões foram recalculadas; rejeições anteriores permanecem no histórico.";}}
    bool SaveSession(){if(!active){status.Text="Inicie uma revisão antes de salvar a sessão.";return false;}Sync();using(var d=new SaveFileDialog {Filter="Sessão Texto Natural (*.json)|*.json",FileName="revisao.textonatural.json"})if(d.ShowDialog()==DialogResult.OK){File.WriteAllText(d.FileName,Lab.Json(session),new UTF8Encoding(true));dirty=false;status.Text="Sessão salva com original, revisão e histórico.";return true;}return false;}
    void Export(bool report){if(!active){status.Text="Inicie uma revisão antes de exportar.";return;}Sync();using(var d=new SaveFileDialog {Filter="Texto UTF-8 (*.txt)|*.txt",FileName=report?"relatorio-revisao.txt":"texto-revisado.txt"})if(d.ShowDialog()==DialogResult.OK){File.WriteAllText(d.FileName,report?Lab.Report(session):revised.Text,new UTF8Encoding(true));status.Text="Arquivo exportado. Salve também a sessão para retomar o trabalho.";}}
    [STAThread] public static int Main(string[] args){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);if(args.Length>0 && args[0]=="--test"){try{Lab.Tests();using(var f=new LabForm()){f.Example();f.suggestions.SelectedIndex=0;f.Accept();if(!f.revised.Text.StartsWith("Para avaliar"))throw new Exception("Fluxo da interface");f.Compare();f.Sync();if(Lab.Read(Lab.Json(f.session)).Original!=f.original.Text)throw new Exception("Sessão da interface");f.dirty=false;}File.WriteAllText("testes-v2.txt","PASSOU: regras, proteção, posições, métricas, números, sessão e fluxo da interface.");return 0;}catch(Exception ex){File.WriteAllText("testes-v2.txt",ex.ToString());return 1;}}if(args.Length>0 && args[0]=="--preview"){using(var f=new LabForm()){f.Example();f.Show();Application.DoEvents();using(var bmp=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(bmp,new Rectangle(0,0,f.Width,f.Height));bmp.Save("preview-v2.png");}f.dirty=false;}return 0;}Application.Run(new LabForm());return 0;}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

// Local, offline check for mechanical patterns that a revision introduced.
// It compares counts before and after: a pattern already present in the
// original is the author's choice and is never reported. Quotations, URLs
// and code are blanked out first, so quoted material does not count.
// The catalogue is our own wording, informed by the public pattern lists
// credited in TERCEIROS.md; it is a reading aid, not an authorship detector.
public static class StylePatterns {
    class Pattern { public string Name, Hint; public Regex Rx; public bool Fidelity; }
    const RegexOptions Opt = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Multiline;
    static Pattern P(string name, string hint, string words, bool fidelity = false) {
        return new Pattern { Name = name, Hint = hint, Fidelity = fidelity, Rx = new Regex(@"(?<![\p{L}\p{N}])(?:" + words + @")(?![\p{L}\p{N}])", Opt) };
    }
    static Pattern Raw(string name, string hint, string regex) {
        return new Pattern { Name = name, Hint = hint, Rx = new Regex(regex, Opt) };
    }
    static readonly Pattern[] Catalogue = {
        P("Ênfase vazia", "anuncia que algo importa em vez de dizer o quê",
          @"vale (?:a pena )?(?:ressaltar|destacar|pontuar|lembrar|salientar)|é (?:importante|fundamental|essencial) (?:ressaltar|destacar|salientar|notar|frisar)|cabe (?:ressaltar|salientar|destacar|frisar)"),
        P("Conectivo empilhado", "liga frases sem acrescentar relação lógica",
          @"além disso|ademais|outrossim|nesse sentido|dito isso|posto isso|diante desse cenário|nesse contexto"),
        P("Locução no lugar de verbo simples", "\"serve como\", \"conta com\" costumam ser só \"é\" ou \"tem\"",
          @"serve como|servem como|atua como|atuam como|conta com|contam com|se configura como|se configuram como"),
        P("Vocabulário inflado", "palavra de efeito sem conteúdo concreto",
          @"crucial|cruciais|robust[oa]s?|holístic[oa]s?|sinergias?|disruptiv[oa]s?|potencializ\w*|ecossistemas?|jornadas? (?:do cliente|de sucesso|de transformação)"),
        P("Decalque do inglês corporativo", "tradução literal de jargão",
          @"alavanc\w*|endereç\w* (?:o|os|a|as|esse|essa|este|esta) (?:problemas?|quest(?:ão|ões)|desafios?)|entreg\w* valor|no final do dia"),
        P("Importância inflada", "diz que algo importa sem dizer o que faz",
          @"desempenh\w* (?:um )?papel (?:fundamental|crucial|essencial|central|decisivo|importante)|pilar fundamental|momento decisivo|não (?:pode|deve) ser (?:subestimad|ignorad)\w*"),
        Raw("Contraste forçado", "\"não apenas… mas também\" infla duas informações simples",
          @"(?<![\p{L}])não (?:apenas|só|somente)(?![\p{L}])[^.!?\r\n]{1,90}?(?<![\p{L}])(?:mas|como) também(?![\p{L}])|(?<![\p{L}])não (?:é|se trata de) (?:apenas|só|somente)(?![\p{L}])[^.!?\r\n]{1,60}?,\s*(?:é|trata-se)(?![\p{L}])"),
        Raw("Gerúndio que finge análise", "gerúndio solto no fim da frase",
          @",\s*(?:destacando|reforçando|evidenciando|simbolizando|ressaltando|sublinhando|consolidando|fomentando|promovendo|refletindo)(?![\p{L}])"),
        P("Falsa revelação", "anuncia franqueza ou segredo antes de um ponto comum",
          @"a verdade é que|a realidade é que|não é segredo que|não é novidade que|o segredo é|o que ninguém (?:te )?conta|a questão real é"),
        P("Abertura ou fecho de redação", "fórmula que não carrega informação",
          @"no mundo atual|no cenário atual|na era digital|em um mundo (?:cada vez mais|em constante)|mais do que nunca|desde os primórdios|em suma|em síntese|em conclusão|em última análise|o futuro é promissor|desafios e oportunidades"),
        P("Objeção que ninguém fez", "responde a uma leitura que o texto não sugere",
          @"não estou dizendo que|isso não significa que|não se trata de dizer que"),
        P("Autoridade vaga", "atribui a especialistas ou estudos sem nome; se não estava no original, é afirmação nova",
          @"(?:especialistas|estudos|pesquisas|analistas) (?:acreditam|afirmam|apontam|indicam|mostram|sugerem|revelam)", true),
        Raw("Travessão", "o modelo usa travessão como conector universal",
          @"(?<!^[ \t]*)[—–](?=\s)"),
        Raw("Formatação acrescentada", "negrito, título Markdown ou emoji que o original não tinha",
          @"\*\*[^*\r\n]+\*\*|^#{1,6}[ \t]|[\uD83C-\uD83E][\uDC00-\uDFFF]|[☀-➿]")
    };

    static string Blank(string text) {
        // Quotations, URLs and code belong to the source; ignore them.
        return Lab.Protected.Replace(text ?? "", m => new string(' ', m.Length));
    }

    public static List<string> Introduced(string before, string after) {
        string a = Blank(before), b = Blank(after); var lines = new List<string>();
        foreach (var p in Catalogue) {
            var x = p.Rx.Matches(a).Cast<Match>().Select(m => m.Value.Trim().ToLowerInvariant()).ToList();
            var y = p.Rx.Matches(b).Cast<Match>().Select(m => m.Value.Trim().ToLowerInvariant()).ToList();
            if (y.Count <= x.Count) continue;
            // Name the occurrences that are new, not every occurrence.
            var remaining = new List<string>(x); var added = new List<string>();
            foreach (var v in y) { if (!remaining.Remove(v)) added.Add(v); }
            string sample = string.Join(" | ", added.Distinct().Take(4).Select(v => v.Length > 50 ? v.Substring(0, 50) + "…" : v));
            lines.Add((p.Fidelity ? "ATENÇÃO — " : "") + p.Name + ": " + x.Count + " → " + y.Count + (sample.Length > 0 ? " (" + sample + ")" : "") + ". " + Char.ToUpper(p.Hint[0]) + p.Hint.Substring(1) + ".");
        }
        return lines;
    }

    public static string Report(string before, string after) {
        var lines = Introduced(before, after);
        return lines.Count == 0 ? "" : "Padrões mecânicos que a revisão acrescentou (contagem antes → depois; trechos entre aspas não contam):\r\n" + string.Join("\r\n", lines);
    }

    public static void Tests() {
        Func<string, string, bool> flags = (a, b) => Introduced(a, b).Count > 0;
        if (flags("Além disso, o prazo mudou.", "Além disso, o prazo mudou.")) throw new Exception("Estilo: padrão já existente não é novo");
        if (!flags("O prazo mudou.", "Além disso, o prazo mudou.")) throw new Exception("Estilo: conectivo acrescentado");
        if (!flags("A equipe ajuda.", "A equipe desempenha um papel crucial.")) throw new Exception("Estilo: importância inflada");
        if (!flags("O time vende e atende.", "O time não apenas vende, mas também atende.")) throw new Exception("Estilo: contraste forçado");
        if (!flags("O relatório saiu.", "O relatório — documento extenso — saiu.")) throw new Exception("Estilo: travessão");
        if (flags("Ela cumprimentou.", "— Bom dia, disse ela.")) throw new Exception("Estilo: travessão de diálogo");
        if (flags("Texto.", "Texto “além disso” citado.")) throw new Exception("Estilo: citação não conta");
        if (!Introduced("Vendas subiram.", "Estudos mostram que vendas subiram.").Any(l => l.StartsWith("ATENÇÃO"))) throw new Exception("Estilo: autoridade vaga é alerta de fidelidade");
        if (!flags("Resultado.", "**Resultado.**")) throw new Exception("Estilo: negrito acrescentado");
        if (Report("a", "a").Length != 0) throw new Exception("Estilo: relatório vazio");
    }
}

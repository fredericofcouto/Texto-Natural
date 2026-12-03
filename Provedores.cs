using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

public class OpenAiResponse { public string status; public OpenAiItem[] output; public OpenAiUsage usage; }
public class OpenAiItem { public string type; public OpenAiText[] content; }
public class OpenAiText { public string type, text; }
public class OpenAiUsage { public int total_tokens; }
public class ClaudeResponse { public ClaudeBlock[] content; public string stop_reason; public ClaudeUsage usage; }
public class ClaudeBlock { public string type, text; }
public class ClaudeUsage { public int input_tokens, output_tokens; }
public class ChatResponse { public ChatChoice[] choices; public ChatUsage usage; }
public class ChatChoice { public string finish_reason; public ChatMessage message; }
public class ChatMessage { public string content; }
public class ChatUsage { public int total_tokens; }
public class XaiResponse { public string status; public XaiOutput[] output; public XaiUsage usage; }
public class XaiOutput { public string type; public XaiContent[] content; }
public class XaiContent { public string type, text; }
public class XaiUsage { public int total_tokens; }
public class CohereResponse { public CohereMessage message; public CohereUsage usage; public string finish_reason; }
public class CohereMessage { public CohereContent[] content; }
public class CohereContent { public string type, text; }
public class CohereUsage { public CohereTokens tokens; }
public class CohereTokens { public int input_tokens, output_tokens; }

public static class ApiProviders {
    public static readonly string[] Names = { "Gemini", "OpenAI (ChatGPT)", "Claude", "OpenRouter", "DeepSeek", "Groq", "Mistral", "xAI (Grok)", "Meta Model API", "Amazon Bedrock", "Microsoft Foundry", "Cohere" };
    const int MaxResponseBytes = 2 * 1024 * 1024;
    public static bool IsKnown(string provider) { return Names.Contains(provider); }
    public static bool IsKnownHistoryProvider(string provider) { return IsKnown(provider) || provider == "Compatível OpenAI"; }
    public static string Code(string provider) {
        switch (provider) {
            case "OpenAI (ChatGPT)": return "openai"; case "Claude": return "claude"; case "OpenRouter": return "openrouter";
            case "DeepSeek": return "deepseek"; case "Groq": return "groq"; case "Mistral": return "mistral";
            case "xAI (Grok)": return "xai"; case "Meta Model API": return "meta"; case "Amazon Bedrock": return "bedrock";
            case "Microsoft Foundry": return "foundry"; case "Cohere": return "cohere"; case "Compatível OpenAI": return "compatible";
            default: return "gemini";
        }
    }
    public static string DefaultModel(string provider) {
        switch (provider) {
            case "Gemini": return Gemini.DefaultModel; case "OpenAI (ChatGPT)": return "gpt-6-luna"; case "Claude": return "claude-sonnet-5-5";
            case "OpenRouter": return "openai/gpt-luna-latest"; case "DeepSeek": return "deepseek-flash"; case "Groq": return "openai/gpt-oss-120b";
            case "Mistral": return "mistral-large-latest"; case "xAI (Grok)": return "grok-4.7"; case "Meta Model API": return "muse-spark-1.3";
            case "Amazon Bedrock": return "openai.gpt-oss-120b-1:0"; case "Microsoft Foundry": return "gpt-4.1-mini"; case "Cohere": return "command-a-plus-05-2026";
            default: return "";
        }
    }
    public static string SettingLabel(string provider) { return provider == "Microsoft Foundry" ? "URL do recurso Azure" : provider == "Amazon Bedrock" ? "Região AWS" : "Destino"; }
    public static string SettingHint(string provider) { return provider == "Microsoft Foundry" ? "Ex.: https://meu-recurso.openai.azure.com" : provider == "Amazon Bedrock" ? "Ex.: us-east-1" : "Destino fixo do provedor; não editável"; }
    public static bool NeedsSetting(string provider) { return provider == "Microsoft Foundry" || provider == "Amazon Bedrock"; }
    public static string ValidateModel(string provider, string model) {
        if (provider == "Gemini") return Gemini.Model(model);
        if ((!IsKnown(provider) && provider != "Compatível OpenAI") || string.IsNullOrWhiteSpace(model) || model.Length > 160 || model.Contains("://") || !Regex.IsMatch(model, @"^[A-Za-z0-9._:/-]+$")) throw new InvalidDataException("Informe um identificador de modelo ou implantação válido para o provedor selecionado.");
        return model;
    }
    public static string ValidateKey(string key) {
        key = (key ?? "").Trim();
        if (key.Length == 0 || key.Length > 4096 || key.Any(Char.IsControl)) throw new InvalidDataException("A chave deve conter de 1 a 4.096 caracteres e não pode conter quebras de linha ou caracteres de controle.");
        return key;
    }
    public static string ValidateAzureResource(string endpoint) {
        Uri uri;
        if (!Uri.TryCreate((endpoint ?? "").Trim(), UriKind.Absolute, out uri) || uri.Scheme != Uri.UriSchemeHttps || !uri.IsDefaultPort || !String.IsNullOrEmpty(uri.UserInfo) || !String.IsNullOrEmpty(uri.Query) || !String.IsNullOrEmpty(uri.Fragment)) throw new InvalidDataException("Use a URL HTTPS do recurso Azure, sem usuário, senha, porta, parâmetros ou fragmentos.");
        string host = uri.Host.ToLowerInvariant();
        bool validHost = Regex.IsMatch(host, @"^[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?\.openai\.azure\.com$") || Regex.IsMatch(host, @"^[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?\.services\.ai\.azure\.com$");
        string path = uri.AbsolutePath.TrimEnd('/');
        if (!validHost || !(path == "" || path == "/openai/v1")) throw new InvalidDataException("A URL deve ser o domínio oficial de um recurso Azure OpenAI/Foundry e não pode conter caminhos personalizados.");
        return "https://" + host + "/openai/v1";
    }
    public static string ValidateAwsRegion(string region) {
        region = (region ?? "").Trim().ToLowerInvariant();
        if (!Regex.IsMatch(region, @"^(?:af|ap|ca|eu|il|me|mx|sa|us)(?:-[a-z0-9]+)+-\d$")) throw new InvalidDataException("Informe uma região AWS válida, por exemplo us-east-1 ou eu-west-1.");
        return region;
    }
    static string Url(string provider, string setting) {
        switch (provider) {
            case "OpenAI (ChatGPT)": return "https://api.openai.com/v1/responses";
            case "Claude": return "https://api.anthropic.com/v1/messages";
            case "OpenRouter": return "https://openrouter.ai/api/v1/chat/completions";
            case "DeepSeek": return "https://api.deepseek.com/chat/completions";
            case "Groq": return "https://api.groq.com/openai/v1/chat/completions";
            case "Mistral": return "https://api.mistral.ai/v1/chat/completions";
            case "xAI (Grok)": return "https://api.x.ai/v1/responses";
            case "Meta Model API": return "https://api.meta.ai/v1/chat/completions";
            case "Amazon Bedrock": return "https://bedrock-runtime." + ValidateAwsRegion(setting) + ".amazonaws.com/openai/v1/chat/completions";
            case "Microsoft Foundry": return ValidateAzureResource(setting) + "/chat/completions";
            case "Cohere": return "https://api.cohere.com/v2/chat";
            default: throw new InvalidDataException("Provedor não reconhecido.");
        }
    }
    static void ValidateInput(string input, string style, string objective, string authorMaterial, string key) {
        if (string.IsNullOrWhiteSpace(input)) throw new InvalidDataException("Cole um texto antes de revisar.");
        if (input.Length > 24000) throw new InvalidDataException("Use até 24 mil caracteres por revisão.");
        if ((style ?? "").Length > 1500) throw new InvalidDataException("A amostra de estilo deve ter até 1.500 caracteres.");
        if ((objective ?? "").Length > 1000) throw new InvalidDataException("As orientações editoriais devem ter até 1.000 caracteres.");
        if ((authorMaterial ?? "").Length > 20000) throw new InvalidDataException("O material do autor deve ter até 20 mil caracteres.");
        ValidateKey(key);
    }
    public static Task<RewriteResult> Rewrite(string provider, string input, string style, string objective, string authorMaterial, string tone, string strength, string model, string key, string setting, CancellationToken cancellation, bool zeroLero = true, string[] manual = null) {
        if (provider == "Gemini") return Gemini.Rewrite(input, style, objective, authorMaterial, tone, strength, model, ValidateKey(key), cancellation, zeroLero, manual);
        ValidateInput(input, style, objective, authorMaterial, key); ValidateModel(provider, model);
        string url = Url(provider, setting);
        var shield = Shield.Create(input, manual); var json = new JavaScriptSerializer { MaxJsonLength = 4000000 };
        string user = json.Serialize(new { texto = shield.Text, materialDoAutor = authorMaterial, objetivo = objective, amostraEstilo = style });
        string instructions = Gemini.Instructions(tone, strength, zeroLero);
        switch (provider) {
            case "OpenAI (ChatGPT)": return SendOpenAI(model, key, instructions, user, shield, input, cancellation, json, url);
            case "Claude": return SendClaude(model, key, instructions, user, shield, input, cancellation, json, url);
            case "xAI (Grok)": return SendXai(model, key, instructions, user, shield, input, cancellation, json, url);
            case "Cohere": return SendCohere(model, key, instructions, user, shield, input, cancellation, json, url);
            default: return SendChat(model, key, instructions, user, shield, input, cancellation, json, url, provider);
        }
    }
    static async Task<RewriteResult> SendOpenAI(string model, string key, string instructions, string user, Shield shield, string original, CancellationToken cancellation, JavaScriptSerializer json, string url) {
        var payload = new { model = model, instructions = instructions, input = user, max_output_tokens = 8192, store = false };
        var result = await Send(url, key, "bearer", json.Serialize(payload), cancellation).ConfigureAwait(false);
        var r = json.Deserialize<OpenAiResponse>(result);
        if (r == null || r.status != "completed" || r.output == null) throw new InvalidDataException("OpenAI não concluiu a resposta. Nenhum resultado parcial foi aplicado.");
        string text = String.Concat(r.output.Where(x => x != null && x.type == "message" && x.content != null).SelectMany(x => x.content).Where(x => x != null && x.type == "output_text").Select(x => x.text ?? "")).Trim();
        return Finish(text, r.usage == null ? 0 : r.usage.total_tokens, shield, original);
    }
    static async Task<RewriteResult> SendClaude(string model, string key, string instructions, string user, Shield shield, string original, CancellationToken cancellation, JavaScriptSerializer json, string url) {
        var payload = new { model = model, max_tokens = 8192, system = instructions, messages = new[] { new { role = "user", content = user } } };
        var result = await Send(url, key, "claude", json.Serialize(payload), cancellation).ConfigureAwait(false); var r = json.Deserialize<ClaudeResponse>(result);
        if (r == null || r.content == null || r.stop_reason == "max_tokens") throw new InvalidDataException("Claude não concluiu a resposta. Nenhum resultado parcial foi aplicado.");
        string text = String.Concat(r.content.Where(x => x != null && x.type == "text").Select(x => x.text ?? "")).Trim();
        return Finish(text, r.usage == null ? 0 : r.usage.input_tokens + r.usage.output_tokens, shield, original);
    }
    static async Task<RewriteResult> SendChat(string model, string key, string instructions, string user, Shield shield, string original, CancellationToken cancellation, JavaScriptSerializer json, string url, string provider) {
        var payload = new { model = model, messages = new[] { new { role = "system", content = instructions }, new { role = "user", content = user } }, max_tokens = 8192 };
        string result = await Send(url, key, provider == "Microsoft Foundry" ? "azure" : "bearer", json.Serialize(payload), cancellation).ConfigureAwait(false); var r = json.Deserialize<ChatResponse>(result);
        if (r == null || r.choices == null || r.choices.Length == 0 || r.choices[0].finish_reason != "stop" || r.choices[0].message == null) throw new InvalidDataException(provider + " não concluiu a resposta ou retornou um formato não suportado. Nenhum resultado parcial foi aplicado.");
        return Finish(r.choices[0].message.content, r.usage == null ? 0 : r.usage.total_tokens, shield, original);
    }
    static async Task<RewriteResult> SendXai(string model, string key, string instructions, string user, Shield shield, string original, CancellationToken cancellation, JavaScriptSerializer json, string url) {
        var payload = new { model = model, instructions = instructions, input = user, max_output_tokens = 8192, store = false };
        string result = await Send(url, key, "bearer", json.Serialize(payload), cancellation).ConfigureAwait(false); var r = json.Deserialize<XaiResponse>(result);
        if (r == null || r.status != "completed" || r.output == null) throw new InvalidDataException("xAI não concluiu a resposta. Nenhum resultado parcial foi aplicado.");
        string text = String.Concat(r.output.Where(x => x != null && x.type == "message" && x.content != null).SelectMany(x => x.content).Where(x => x != null && x.type == "output_text").Select(x => x.text ?? "")).Trim();
        return Finish(text, r.usage == null ? 0 : r.usage.total_tokens, shield, original);
    }
    static async Task<RewriteResult> SendCohere(string model, string key, string instructions, string user, Shield shield, string original, CancellationToken cancellation, JavaScriptSerializer json, string url) {
        var payload = new { model = model, messages = new[] { new { role = "system", content = instructions }, new { role = "user", content = user } }, max_tokens = 8192 };
        string result = await Send(url, key, "bearer", json.Serialize(payload), cancellation).ConfigureAwait(false); var r = json.Deserialize<CohereResponse>(result);
        if (r == null || r.message == null || r.message.content == null || r.finish_reason != "COMPLETE") throw new InvalidDataException("Cohere não concluiu a resposta. Nenhum resultado parcial foi aplicado.");
        string text = String.Concat(r.message.content.Where(x => x != null && x.type == "text").Select(x => x.text ?? "")).Trim(); int tokens = r.usage == null || r.usage.tokens == null ? 0 : r.usage.tokens.input_tokens + r.usage.tokens.output_tokens;
        return Finish(text, tokens, shield, original);
    }
    public static async Task<string> ReadBounded(HttpContent content, CancellationToken cancellation) {
        using (var stream = await content.ReadAsStreamAsync().ConfigureAwait(false)) using (var output = new MemoryStream()) {
            byte[] buffer = new byte[8192]; int read;
            while ((read = await stream.ReadAsync(buffer, 0, buffer.Length, cancellation).ConfigureAwait(false)) > 0) {
                if (output.Length + read > MaxResponseBytes) throw new InvalidDataException("A resposta do provedor excede o limite seguro de 2 MB.");
                output.Write(buffer, 0, read);
            }
            return new UTF8Encoding(false, true).GetString(output.ToArray());
        }
    }
    static async Task<string> Send(string url, string key, string kind, string body, CancellationToken cancellation) {
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        using (var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(120) })
        using (var req = new HttpRequestMessage(HttpMethod.Post, url)) {
            if (kind == "bearer") req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", ValidateKey(key));
            if (kind == "azure") req.Headers.Add("api-key", ValidateKey(key));
            if (kind == "claude") { req.Headers.Add("x-api-key", ValidateKey(key)); req.Headers.Add("anthropic-version", "2023-06-01"); }
            req.Content = new StringContent(body, Encoding.UTF8, "application/json");
            using (var response = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, cancellation).ConfigureAwait(false)) {
                if (!response.IsSuccessStatusCode) {
                    int code = (int)response.StatusCode; string vendor = VendorName(url);
                    string cause = code == 401 || code == 403 ? "autenticação ou permissão recusada" : code == 429 ? "limite de uso ou cota atingido" : code == 400 ? "solicitação recusada; confira modelo e parâmetros" : code == 404 ? "endpoint, implantação ou modelo não encontrado" : code >= 300 && code < 400 ? "redirecionamento bloqueado por segurança; confira a URL oficial" : "serviço indisponível ou solicitação recusada";
                    throw new InvalidOperationException(vendor + ": " + cause + " (HTTP " + code + "). Nenhuma tentativa automática foi feita.");
                }
                return await ReadBounded(response.Content, cancellation).ConfigureAwait(false);
            }
        }
    }
    static string VendorName(string url) { Uri u = new Uri(url); switch (u.Host) { case "api.openai.com": return "OpenAI"; case "api.anthropic.com": return "Anthropic"; case "openrouter.ai": return "OpenRouter"; case "api.deepseek.com": return "DeepSeek"; case "api.groq.com": return "Groq"; case "api.mistral.ai": return "Mistral"; case "api.x.ai": return "xAI"; case "api.meta.ai": return "Meta"; case "api.cohere.com": return "Cohere"; default: return "Provedor selecionado"; } }
    static RewriteResult Finish(string output, int tokens, Shield shield, string input) {
        if (String.IsNullOrWhiteSpace(output)) throw new InvalidDataException("O provedor retornou um texto vazio."); output = output.Trim();
        if (output.Contains("[[REVISAO_NAO_SUPORTADA]]")) throw new InvalidDataException("Este tipo de conteúdo exige revisão especializada. O aplicativo não reescreve documentos normativos originais, instruções de segurança crítica ou textos que exigem correspondência literal.");
        output = shield.Restore(output); double ratio = (double)Lab.Tokens.Matches(output).Count / Math.Max(1, Lab.Tokens.Matches(input).Count); string warning = Lab.Sensitive(input, output);
        if (ratio < 0.65 || ratio > 1.5) warning += " A extensão mudou bastante: confira possíveis omissões ou acréscimos.";
        return new RewriteResult { Text = output, Tokens = tokens, ProtectedCount = shield.Tags.Count, Warning = warning };
    }
    public static void Tests() {
        if (Names.Length != 12 || Names.Distinct().Count() != Names.Length || Names.Any(p => String.IsNullOrEmpty(Code(p))) || DefaultModel("OpenAI (ChatGPT)").Length == 0 || DefaultModel("Claude").Length == 0) throw new Exception("Lista de provedores/modelos");
        ValidateModel("OpenAI (ChatGPT)", "gpt-6-luna"); ValidateModel("Claude", "claude-sonnet-5-5"); ValidateModel("Amazon Bedrock", "provider.model:0");
        if (ValidateAzureResource("https://my-ai.openai.azure.com") != "https://my-ai.openai.azure.com/openai/v1") throw new Exception("Azure resource normalization");
        if (ValidateAwsRegion("us-east-1") != "us-east-1") throw new Exception("AWS region");
        string[] badAzure = { "http://my-ai.openai.azure.com", "https://example.com", "https://my-ai.openai.azure.com.evil.test", "https://user@my-ai.openai.azure.com", "https://my-ai.openai.azure.com/path" };
        foreach (string x in badAzure) { bool rejected = false; try { ValidateAzureResource(x); } catch (InvalidDataException) { rejected = true; } if (!rejected) throw new Exception("Azure URL allowlist " + x); }
        foreach (string x in new[] { "localhost", "us-east-1.evil", "http://us-east-1" }) { bool rejected = false; try { ValidateAwsRegion(x); } catch (InvalidDataException) { rejected = true; } if (!rejected) throw new Exception("AWS region validation " + x); }
        bool keyRejected = false; try { ValidateKey("abc\r\nX-Evil: y"); } catch (InvalidDataException) { keyRejected = true; } if (!keyRejected) throw new Exception("API key control chars");
        string original = "12 citações (Silva, 2026)."; var s = Shield.Create(original); if (Finish(s.Text, 9, s, original).ProtectedCount == 0) throw new Exception("Proteção comum a provedores");
    }
}

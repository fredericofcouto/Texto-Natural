# Texto Natural — revisão editorial com IA

Aplicativo Windows **Texto Natural 1.0.1**, desenvolvido por **Frederico Couto**, para revisão editorial com APIs de Gemini, OpenAI (ChatGPT), Claude, OpenRouter, DeepSeek, Groq, Mistral, xAI (Grok), Meta Model API, Amazon Bedrock, Microsoft Foundry e Cohere. Abra **Texto Natural 1.0.1.exe**. Esta versão é separada do laboratório offline e não depende de um modelo instalado no computador.

## Uso

1. Cole o texto à esquerda, abra TXT/MD em UTF-8 ou clique em Exemplo.
2. Escolha um registro — Natural, Acadêmico, Profissional, Conversacional, Jornalístico, Corporativo informal, Didático, Português simples, Crônica ou WhatsApp — e o nível de revisão. Leve prioriza mudanças pequenas; Equilibrada permite reformular frases; Ampla permite reorganizar a redação sem resumir. Registros antigos continuam aceitos ao abrir sessões salvas.
3. Opcional: informe público, finalidade e cuidados editoriais. Também é possível fornecer uma amostra de estilo e notas/fontes do autor. Esses campos são enviados ao provedor escolhido; a amostra orienta a voz, não fornece fatos.
4. Clique em **Revisar texto**. A versão sugerida aparece à direita, editável, e o original continua visível.
5. Consulte **Conferência** e **Mudanças por parágrafo**. Revise fatos, sentido, números e fontes antes de copiar, exportar ou salvar a sessão.

Em **Ferramentas de revisão**, **Carregar caso fixo** abre os exemplos fictícios do `corpus-editorial.json` para comparar versões do programa com entradas reproduzíveis. O ID do caso é preservado na geração, sessão e avaliação cega. O corpus não é um conjunto autenticado de textos humanos nem mede detecção de autoria.

O documento aceita até 100 mil caracteres; cada chamada revisa até 24 mil. Em **Ferramentas de revisão**, use **Revisar seleção** para tratar uma seção por vez. Apenas a seleção, os campos opcionais e as instruções editoriais são enviados ao provedor escolhido; o restante do documento não fornece contexto à chamada. O restante é recomposto literalmente no resultado. Confira a consistência entre seções. Após conferir, use **Usar revisão como próxima entrada** e selecione a seção seguinte. Cada chamada concluída aparece no histórico, com posição e extensão da seleção; não há indicador de percentual total do documento concluído. O aplicativo não faz chamadas ocultas, tentativas automáticas ou consultas a detectores. **Cancelar** interrompe a solicitação local; o provedor ainda pode ter processado e contabilizado o pedido. O prazo máximo de espera é de dois minutos.

## Conferência, proteção e histórico

- **Comparar / Conferir alterações** abre o original da geração e a proposta, com as mudanças destacadas dentro das frases. Aceitar mantém a proposta; Rejeitar restaura o trecho original; Reconsiderar volta ao estado pendente. **Aplicar decisões** atualiza a saída; mudanças pendentes mantêm a proposta. Para alterações extensas, o algoritmo limita memória e pode agrupar a diferença em um bloco maior.
- **Não alterar seleção** adiciona o trecho selecionado à lista de proteção. Também é possível digitar termos técnicos, um por linha. Todas as ocorrências literais, com as mesmas maiúsculas e acentos, são protegidas. Trechos multilinha são protegidos linha a linha. A proteção não impede edições manuais no resultado.
- Alertas locais comparam negações, sinais de certeza/obrigação, condições e possíveis nomes. São heurísticas: podem dar falso alerta ou deixar passar uma mudança de sentido. Os dois textos continuam disponíveis para leitura humana.
- A aba **Notas e fontes do autor** aceita até 20 mil caracteres de contexto fornecido por você. Esse material é enviado ao provedor escolhido e fica registrado na geração e na sessão. Inclua somente conteúdo que você pode compartilhar com esse serviço; notas ajudam a dar contexto, mas não verificam fatos por conta própria.
- **Histórico** mantém até 100 gerações por sessão: original enviado, resultado gerado, texto após decisões editoriais, notas e fontes, configuração, data com fuso, duração e tokens. Carregar um registro cria uma cópia editável da versão aplicada. O histórico registra as decisões tomadas no comparador, mas não cada tecla.
- **Salvar sessão** persiste a entrada atual, a saída editável, o caso fixo, o original vinculado à geração, material do autor, lista de proteção, histórico, avaliações cegas e registros externos. Sem salvar, os dados ficam apenas na memória. Sessões antigas abrem com a procedência marcada como não confirmada: não se inventa uma associação histórica que a versão antiga não registrava.
- **Verificações externas** é um registro manual de ferramenta, data, versão, resultado, significado e texto exato analisado. O aplicativo não acessa os sites, não calcula média entre pontuações e não usa os valores para orientar a reescrita.
- **Avaliar esta revisão** exporta uma ficha editorial junto ao original e à saída. Use `corpus-editorial.json` e `AVALIACAO-EDITORIAL.md` para comparar versões com casos fixos. A ficha começa como não avaliada; o programa não inventa notas de qualidade.
- **Avaliação cega A/B** sorteia qual texto aparece como A ou B e registra notas separadas de clareza e fidelidade. A identificação é revelada após salvar. Isso reduz uma fonte de expectativa, mas não é um estudo cego independente: peça avaliações de outras pessoas para obter evidência mais forte.

As sessões e exportações contêm os textos em formato legível. Arquivos salvos na pasta do OneDrive podem ser sincronizados por ele. O histórico ajuda a documentar o processo dentro do aplicativo, mas não certifica autoria.

## Integração e chave

As chamadas são feitas diretamente por HTTPS aos endereços oficiais incluídos no programa. Gemini usa `x-goog-api-key`; OpenAI e xAI usam Responses; Claude usa Messages; os demais usam Chat Completions compatível ou a API própria da Cohere. Microsoft Foundry aceita somente domínios de recurso Azure previstos; Amazon Bedrock aceita uma região e monta o endereço oficial automaticamente. Não há campo para endereço de servidor arbitrário nem servidor intermediário do Texto Natural.

Em **Configuração**, escolha o provedor, modelo e chave. Os identificadores iniciais são exemplos editáveis; nomes, disponibilidade, conta, permissões, preços e limites podem mudar. Microsoft Foundry pede a URL base do recurso Azure e Amazon Bedrock pede a região AWS. Cada provedor requer conta e credencial próprias; assinaturas de chat não significam necessariamente acesso à API. Cota, cobrança, retenção e termos variam entre provedores e contas. Confira o modelo selecionado no painel oficial do provedor antes de enviar texto.

A chave fica em `.private/<provedor>-key.dpapi`, criptografada com DPAPI para o usuário atual do Windows; provedor, modelo e configurações ficam em arquivos ao lado. Não compartilhe a pasta `.private`. Ela não acompanha o ZIP. Outro computador/usuário precisa configurar suas próprias chaves. A proteção não impede que malware executado na mesma conta ou alguém com acesso à sessão desbloqueada use a chave.

Uma chave válida não garante cota de geração. Uso e cobrança seguem a conta/projeto do provedor, o modelo e a disponibilidade do serviço. O aplicativo não altera faturamento, não compra créditos e não calcula preço. A aba Conferência mostra os tokens informados pela API, quando disponíveis; tokens não são valor monetário.

Os textos enviados estão sujeitos às condições de processamento e retenção do provedor e da conta usados. O aplicativo não configura essas condições. Localmente não há salvamento automático de textos. Sessões JSON contêm entrada, resultado, amostra de estilo, objetivo, provedor/modelo e opções, mas não as chaves; ficam em texto legível. Exportar salva somente o resultado, também legível. Testes locais não fazem chamadas API; um teste ao vivo usa somente texto fictício e pode consumir cota.

## Revisão e limites

A instrução editorial faz um inventário interno de afirmações, agentes, datas, números, causalidade, condições, avisos, fontes e grau de certeza; depois confere se o conteúdo foi preservado e se a versão revisada introduziu algo sem respaldo. Essa conferência é feita pelo modelo escolhido na mesma chamada, não é uma validação factual independente. Os registros oferecem orientações específicas para gêneros diferentes. A opção Zero-Lero acrescenta uma revisão editorial opcional que considera padrões de escrita pt-BR em contexto. Não pede erros propositais nem trejeitos falsos. O aplicativo não tem como alvo reduzir pontuação em detectores e não promete classificação de autoria.

O aplicativo pede ao modelo escolhido que não reescreva conteúdo normativo legal original, contratos ou cláusulas que sejam a própria fonte normativa, instruções de segurança crítica ou textos que exijam correspondência literal. Nesses casos, o resultado é rejeitado. Como essa identificação depende do modelo, confira qualquer revisão de conteúdo especializado.

Números, citações reconhecidas, URLs, código e seção Referências/Bibliografia são substituídos temporariamente por marcadores. Cada marcador precisa voltar exatamente uma vez e na ordem original; caso contrário, a resposta é rejeitada e o resultado anterior permanece. O mecanismo não reconhece todos os formatos de citação nem verifica fatos ou equivalência semântica. Confira a revisão.

Respostas truncadas ou bloqueadas não são aplicadas. Alterações expressivas de extensão geram aviso. A comparação agrupa parágrafos removidos e adicionados para facilitar a leitura; ela não é um diff palavra por palavra nem um verificador factual. Em documentos com mais de 250 parágrafos, o alinhamento usa a posição dos parágrafos e pode confundir trechos deslocados.

O resultado é uma sugestão de edição. Não há pontuação de IA, certificação de autoria ou garantia contra detectores. As métricas são aproximadas e servem apenas para apoiar a revisão. As fontes externas do relatório fornecido não foram todas auditadas.

### Humanizar (PT-BR)

As orientações de fidelidade factual, adaptação por gênero e revisão contextual de padrões editoriais foram inspiradas na skill [`humanizar`](https://github.com/fabricioctelles/skills/tree/main/skills/humanizar) v1.7.0, licenciada sob Apache-2.0. O aplicativo usa uma adaptação própria e resumida no prompt enviado ao modelo escolhido; não inclui os arquivos de referência nem reproduz a skill completa. As instruções foram adaptadas para uma única chamada e para uma revisão conservadora do texto fornecido. A autoria, a versão e a licença do projeto de origem são reconhecidas em TERCEIROS.md.

### Zero-Lero

A metodologia editorial opcional foi adaptada do repositório [ViniciusStanula/Zero-Lero](https://github.com/ViniciusStanula/Zero-Lero), sob licença MIT. O código não copia a skill integral: usa um resumo de suas ideias centrais na instrução enviada ao provedor selecionado. O upstream informa amostra humana de 11 textos (~23.750 palavras), validação GPT-5.5 com 10 textos (~4.659 palavras), viés para opinião/crônica e validação Gemini pendente. Suas taxas são evidência exploratória, não garantias para esta aplicação ou para um usuário individual. A atribuição e o texto MIT completo estão em TERCEIROS.md.

## Referências consultadas para a implementação

- Referência de fluxo: https://www.zerogpt.com/ai-humanizer
- Geração e conclusão de respostas: https://ai.google.dev/api/generate-content
- Modelos: https://ai.google.dev/api/models
- Autenticação: https://ai.google.dev/gemini-api/docs/api-key
- OpenAI Responses API: https://developers.openai.com/api/reference/resources/responses/methods/create
- Claude Messages API: https://platform.claude.com/docs/en/api/messages/create
- Modelos Claude: https://platform.claude.com/docs/en/models/overview

## Código e teste

Código da interface e Gemini: Nuvem.cs; histórico, proteção e revisão: Revisao.cs; adaptadores de provedores: Provedores.cs; utilidades: Laboratorio.cs; metadados de versão: AssemblyInfo.cs. Requer .NET Framework 4.x no Windows. Executável sem assinatura digital. Leia também `REVISAO-SEGURANCA.md` e `HISTORICO-VERSOES.md`. Compilação:

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /main:CloudForm /out:"Texto Natural 1.0.1.exe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Core.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll /reference:System.Net.Http.dll Nuvem.cs Laboratorio.cs Revisao.cs Provedores.cs AssemblyInfo.cs
```

`--test` executa testes locais, sem internet. `--live-test` envia uma revisão curta fictícia ao Google usando a chave configurada; pode consumir cota/cobrança e grava o resultado em teste-api.txt. O pacote contém os resultados da validação realizada, sem credenciais.

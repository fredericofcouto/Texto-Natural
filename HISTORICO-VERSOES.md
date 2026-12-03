# Histórico de versões — Texto Natural

As versões do aplicativo seguem **MAJOR.MINOR.PATCH**: mudanças grandes de compatibilidade aumentam MAJOR; recursos novos aumentam MINOR; correções aumentam PATCH. O número do arquivo de sessão é separado e controla a compatibilidade dos dados salvos.

## 1.1.0 — 3 de dezembro de 2026

Versão MINOR porque acrescenta um recurso (a checagem local de padrões); as demais mudanças são correções. A revisão de segurança publicada cobre a 1.0.1 e ainda não foi refeita para esta versão.

- Avisos da interface que citavam só Google/Gemini agora se referem ao provedor selecionado.
- Na abertura, cada provedor usa o próprio modelo salvo ou o padrão dele (o `model.txt` legado vale só para o Gemini); erros de leitura da configuração aparecem na barra de status em vez de apagar a chave silenciosamente.
- Abrir sessão ou carregar uma geração do histórico avisa quando o provedor muda; sessões de um provedor removido mantêm o provedor atual.
- Marcadores de proteção só são reconhecidos com o código aleatório da própria chamada.
- TLS 1.2 garantido sem desativar versões mais novas.
- `build.ps1` compila o aplicativo e roda as verificações locais (36) na pasta `build\`.
- Instrução editorial Zero-Lero ficou concreta: exemplos de ênfases vazias, conectivos empilhados, locuções longas, vocabulário inflado, decalques do inglês, contrastes forçados, falsas revelações e fórmulas de abertura e fecho. Pede para não remover ressalvas, fontes ou atribuições nem acrescentar negrito, títulos, emoji ou travessões.
- Nova checagem local (`Estilo.cs`): a Conferência e a tela de alterações avisam quando a revisão acrescentou padrões mecânicos que não estavam no original; autoridade vaga nova ("estudos mostram") aparece como alerta de fidelidade.

## 1.0.1 — 2 de novembro de 2026

- Registrada a autoria de **Frederico Couto** na interface, no guia, no README e nos metadados do executável.
- Revisão de segurança e pacote atualizados para esta versão; nenhum provedor ou comportamento de envio de texto foi alterado.

## 1.0.0 — 2 de novembro de 2026

Primeira entrega multimodelo numerada.

- Adicionados Gemini, OpenAI, Claude, OpenRouter, DeepSeek, Groq, Mistral, xAI, Meta Model API, Amazon Bedrock, Microsoft Foundry e Cohere.
- Cada serviço guarda a própria chave localmente com DPAPI, vinculada ao usuário atual do Windows.
- Removido o endereço arbitrário de API. Destinos fixos para serviços conhecidos; URL Azure e região AWS validadas.
- Desativados redirecionamentos HTTP, limitadas respostas a 2 MB e mantido o limite de 120 segundos sem repetição automática.
- Mantidos os recursos de revisão editorial: registro e intensidade, instruções de contexto, trechos protegidos, revisão por seleção, comparação de alterações, histórico, sessões, exportação e avaliações editoriais.
- Incluídos guia de provedores e revisão de segurança na distribuição; o pacote não inclui `.private` nem chaves.
- A interface e os metadados do executável exibem a versão 1.0.0.

### Riscos e limites registrados nesta versão

- Textos de entrada são enviados ao provedor selecionado e estão sujeitos às políticas da conta desse provedor.
- Sessões JSON e exportações TXT contêm texto legível; proteja esses arquivos e backups.
- A chave já exposta em conversa precisa ser revogada e substituída pelo titular no painel do provedor.
- Executável sem assinatura digital; a revisão de segurança não é certificação nem garantia absoluta.
- O endpoint Gemini Generate Content usado nesta versão é considerado legado pelo Google; a migração para Interactions fica registrada para uma atualização posterior.

Consulte [REVISAO-SEGURANCA.md](REVISAO-SEGURANCA.md), [PROVEDORES.md](PROVEDORES.md) e [GUIA-GEMINI.md](GUIA-GEMINI.md) para detalhes. Cada nova entrega deve acrescentar uma entrada datada neste arquivo e atualizar a documentação de segurança quando houver mudança relevante.

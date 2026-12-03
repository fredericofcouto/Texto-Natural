# Provedores de IA no Texto Natural

O aplicativo conecta diretamente às APIs destes provedores. Ele não inclui uma chave nem paga por uso. Cada pessoa precisa criar uma conta compatível, obter sua própria credencial e conferir o preço, a cota, a região e as condições de tratamento de dados.

| Provedor | Formato usado | Ajuste adicional | Observações |
|---|---|---|---|
| Google Gemini | Generate Content | Modelo | API separada do aplicativo/site Gemini; confira a disponibilidade do modelo na conta. O Google marca Generate Content como legado e recomenda Interactions para projetos novos; a versão atual mantém Generate Content por compatibilidade e deve migrar em uma atualização posterior. |
| OpenAI (ChatGPT) | Responses API | Modelo | A assinatura do ChatGPT não é automaticamente uma chave de API. |
| Anthropic Claude | Messages API | Modelo | A conta da API Anthropic é separada dos planos do chat. |
| OpenRouter | Chat Completions | Modelo do catálogo OpenRouter | Um serviço intermediário de roteamento: leia as políticas e escolha o modelo e o provedor de destino. |
| DeepSeek | Chat Completions | Modelo | O nome de modelo pode mudar; confira a lista oficial atual. |
| Groq | Chat Completions | Modelo | Catálogo e limites podem mudar; confira as depreciações antes de escolher. |
| Mistral | Chat Completions | Modelo | Conta e cobrança conforme Mistral AI. |
| xAI (Grok) | Responses API | Modelo | O aplicativo envia `store=false`; isso reduz armazenamento solicitado pela aplicação, mas não substitui os termos do serviço. |
| Meta Model API | Chat Completions | Modelo | Requer credencial da API de modelos da Meta, não apenas acesso ao Meta AI de consumidor. |
| Amazon Bedrock | Chat Completions compatível | ID do modelo e região AWS | O modelo precisa estar habilitado/disponível na região. Usa chave de API Bedrock como Bearer; credenciais AWS SigV4 não são implementadas. |
| Microsoft Foundry | Chat Completions compatível | URL do recurso e implantação/modelo | A URL aceita é validada para os sufixos oficiais de recurso Azure e o caminho é fixo. Autenticação por chave `api-key`; OAuth/Entra não está implementado. |
| Cohere | Chat API v2 | Modelo | Usa a resposta própria da Cohere, não o formato Chat Completions. |

Os modelos sugeridos no campo são apenas valores iniciais e podem ficar desatualizados. Os identificadores são editáveis. Antes de usar, confira o ID diretamente no console/documentação do provedor e o preço estimado na própria conta.

## Referências oficiais

- [Google Gemini API: Generate Content](https://ai.google.dev/api/generate-content) e [referência geral da API](https://ai.google.dev/api)
- [OpenAI Responses API](https://developers.openai.com/api/reference/resources/responses/methods/create)
- [Anthropic Messages API](https://platform.claude.com/docs/en/api/messages/create)
- [OpenRouter: API e base URL](https://openrouter.ai/developers)
- [DeepSeek: primeiro uso e modelos atuais](https://api-docs.deepseek.com/guides/agent_integrations/)
- [Groq: compatibilidade e descontinuações de modelos](https://console.groq.com/docs/deprecations)
- [Mistral Chat API](https://docs.mistral.ai/api)
- [xAI Responses API e modelos](https://docs.x.ai/developers/models/grok-4.7)
- [Meta Model API: referência](https://dev.meta.ai/docs/api-reference)
- [Amazon Bedrock Chat Completions](https://docs.aws.amazon.com/bedrock/latest/userguide/inference-chat-completions.html)
- [Microsoft Foundry Chat API](https://learn.microsoft.com/en-us/rest/api/aifoundry/azureopenai/chat)
- [Cohere Chat API v2](https://docs.cohere.com/v2/reference/chat)

Endpoints, modelos, autenticação e tarifas são serviços externos e podem mudar sem atualização do aplicativo. A implementação atual não oferece troca automática de provedor, descoberta automática de modelos nem comparação de preço.

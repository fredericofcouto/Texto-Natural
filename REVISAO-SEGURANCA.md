# Revisão de segurança — Texto Natural 1.0.1

**Data da revisão:** 2 de novembro de 2026. **Versão coberta:** 1.0.1.

**SHA-256 do executável revisado:** `3ac3c8f96eb75fd2810d9a59709d1cbf95c59ad06f5a51d8acd5bbd38921c964`.

**Escopo:** inspeção estática do código do aplicativo multimodelo e testes locais. Não foram feitas chamadas a provedores, testes de invasão, análise dinâmica de tráfego, auditoria de contas dos provedores ou validação independente do executável. Esta revisão reduz riscos conhecidos; não certifica segurança completa.

## Alterações aplicadas

- **Destinos de rede controlados:** removido o endpoint OpenAI-compatível arbitrário. A maioria dos provedores usa endereço HTTPS fixo no código. Microsoft Foundry aceita somente HTTPS, sem porta, credenciais embutidas, query ou fragmento, em domínios com sufixos de recurso Azure permitidos; o caminho `/openai/v1` é acrescentado pelo aplicativo. Amazon Bedrock recebe apenas um identificador de região validado e o programa constrói o host oficial.
- **Redirecionamentos desativados:** chamadas não seguem redirecionamentos HTTP, evitando que um redirecionamento de servidor envie a credencial a outro host.
- **Credenciais por provedor:** chaves separadas por serviço, guardadas com DPAPI no escopo do usuário atual do Windows. A validação rejeita chaves vazias, grandes demais e com caracteres de controle. A credencial não é gravada em sessões nem no ZIP distribuído.
- **Limite de resposta:** respostas de API acima de 2 MB são rejeitadas. A chamada tem espera máxima de 120 segundos e não há repetição automática.
- **Erros sem corpo remoto:** mensagens de erro mostram o serviço/código e uma categoria geral; não exibem a resposta bruta do provedor, que poderia conter conteúdo sensível.
- **Privacidade da xAI:** o pedido usa `store=false` na Responses API. A política e a configuração da conta do provedor ainda prevalecem.
- **Aviso no aplicativo:** a tela de configuração explica que texto e campos de apoio são enviados ao provedor e que sessões e exportações ficam legíveis em disco.

## Como os dados são tratados

1. A entrada, o material do autor, o objetivo editorial e a amostra de estilo são enviados diretamente por HTTPS ao provedor escolhido. O Texto Natural não opera um servidor intermediário.
2. A chave é descriptografada para uso pelo processo e enviada no cabeçalho de autenticação esperado pelo provedor. DPAPI protege o arquivo em repouso para o usuário atual, mas não protege contra malware ou outra pessoa usando a sessão desbloqueada da mesma conta.
3. Sessões `.json`, exportações `.txt` e arquivos de avaliação contêm texto em formato legível. Eles podem ser copiados, indexados por backup ou sincronizados se forem salvos em OneDrive. Proteja esses arquivos como documentos confidenciais.
4. O comportamento de retenção, treinamento, localização de processamento, exclusão, faturamento e suporte depende do serviço, plano, região e configurações de cada conta. O programa não consegue garantir que o provedor descarte imediatamente o texto.
5. O executável é distribuído sem assinatura digital. Antes de abrir uma cópia recebida de terceiros, confirme a origem; antivírus e políticas do Windows continuam relevantes.

## Itens que continuam exigindo cuidado

- Uma chave de API já compartilhada em conversa, captura de tela, repositório, e-mail ou registro deve ser revogada e substituída no painel do respectivo provedor. Defina limites de uso e alertas de cobrança quando disponíveis.
- Não envie dados pessoais, segredos comerciais, informações de saúde, credenciais ou texto protegido sem autorização e revisão das condições do provedor.
- A proteção DPAPI é vinculada ao perfil Windows. Não copie `.private` para compartilhar o programa; a pasta também pode conter credenciais criptografadas, e backups antigos podem preservar arquivos que foram removidos depois.
- O identificador de modelo é editável e a lista de modelos muda. Use somente o endpoint oficial e confira a disponibilidade e o custo na conta.
- As conexões com Azure e AWS são limitadas a domínios/regiões previstos, mas a disponibilidade real do recurso, DNS, certificado, conta e política de rede depende do ambiente externo.

## Verificações realizadas

- Compilação da interface de produção sem erros.
- 34 verificações locais aprovadas, incluindo lista de provedores, validação de região/URL Azure, rejeição de destinos inválidos, validação de chaves, proteção de trechos e regressão editorial.
- Teste interno da versão multimodelo aprovado sem chamada externa.
- Arquivo de distribuição gerado sem a pasta `.private`; a revisão de empacotamento deve ser refeita sempre que o ZIP for recriado.

## Avaliação

O risco de enviar acidentalmente chave e texto a um endereço arbitrário foi reduzido ao remover a URL livre e restringir os poucos destinos configuráveis. Chaves continuam protegidas localmente por DPAPI. O principal risco residual é o próprio processamento remoto do texto e o acesso local à conta/arquivos. Nenhum executável conectado a APIs pode ser descrito como “completamente seguro”; o resultado desta revisão é uma redução verificável de riscos, não uma garantia absoluta.

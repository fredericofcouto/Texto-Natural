# Avaliação editorial reproduzível

O arquivo `corpus-editorial.json` contém exemplos fictícios fixos em português. Não são textos humanos autenticados nem um benchmark de autoria. Use o mesmo corpus e as mesmas opções para comparar versões do programa. Não substitua este corpus por exemplos escolhidos depois de observar resultados.

Carregue o caso pelo botão **Carregar caso fixo**. Use as mesmas opções editoriais ao comparar versões e não troque o conjunto de casos depois de ver os resultados. O ID do caso acompanha as gerações, sessões e avaliações cegas.

Para cada caso, registre a versão do programa, provedor, modelo, data, registro, intensidade, opções editoriais, saída integral, duração e tokens. As gerações guardam esses dados na sessão. **Notas e fontes do autor** podem fornecer contexto e conteúdo de referência à chamada; o registro da geração preserva exatamente o material enviado. O formulário **Avaliar esta revisão** exporta uma ficha editorial junto aos textos.

Confira manualmente: (1) fatos e sentido preservados; (2) clareza melhor, igual ou pior; (3) omissões ou acréscimos; (4) números, citações e referências intactos e associados à afirmação correta. Qualquer mudança factual não autorizada reprova a candidata, mesmo quando o estilo melhora. **Avaliação cega A/B** oculta temporariamente qual painel é original ou revisão, sorteia a posição e registra notas de clareza e fidelidade; ela ajuda a reduzir expectativa, mas não substitui avaliadores independentes e uma sessão individual não é evidência geral. Compare os resultados sem identificar qual versão produziu cada texto quando possível.

A duração e os tokens são observados, não estimativas de preço. Uma única execução não estabelece velocidade ou qualidade típica. Relate resultados por caso, gênero e provedor. Este pacote foi verificado com testes locais; não contém avaliação de qualidade feita pelos modelos nem chamadas pagas de avaliação.

Resultados de detectores podem ser anotados manualmente em **Verificações externas**, incluindo texto exato, ferramenta, data, versão e significado do resultado. Não são somados, normalizados ou usados como metas de reescrita. O produto avalia fidelidade e qualidade editorial; não treina nem ajusta o revisor para alterar classificações de detectores.

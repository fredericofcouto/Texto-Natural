# Atribuição de terceiros

## Zero-Lero

O projeto Texto Natural adapta uma parte da metodologia editorial de [Zero-Lero](https://github.com/ViniciusStanula/Zero-Lero), copyright 2026 Vinicius Stanula, sob licença MIT. O repositório original contém uma skill em Markdown e referências editoriais; não contém um modelo de humanização, serviço de API, detector ou biblioteca de código executável. Nesta integração, os princípios estão resumidos como instrução editorial opcional enviada ao Gemini. Os arquivos originais do repositório não são copiados nem modificados aqui.

As regras do upstream foram resumidas e adaptadas, não implementadas como detector automático. O upstream relata que a calibração humana usa 11 textos (~23.750 palavras) predominantemente de opinião/crônica, que o corpus externo GPT-5.5 contém 10 textos (~4.659 palavras), e que os dados de Gemini continuam pendentes. O upstream reconhece viés de gênero e que algumas regras são específicas do modelo. Portanto, as afirmações de taxa-base e desempenho do repositório não devem ser extrapoladas ao Gemini, ao texto individual do usuário ou à detecção universal.

### Licença MIT

Copyright (c) 2026 Vinicius Stanula

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

## Humanizar — Escrita Viva em Português Brasileiro

As orientações de fidelidade factual, adaptação por gênero e revisão contextual de padrões editoriais foram inspiradas na skill [`humanizar`](https://github.com/fabricioctelles/skills/tree/main/skills/humanizar), versão 1.7.0, copyright ft.ia.br, disponibilizada sob a licença Apache-2.0. O Texto Natural contém uma adaptação própria e resumida dessas ideias na instrução editorial enviada ao provedor selecionado; não inclui os arquivos de referência nem reproduz a skill completa. A adaptação foi ajustada para uma única chamada, preservar o texto-fonte e não usar pontuação de detectores como critério.

Repositório e licença de origem: https://github.com/fabricioctelles/skills · https://www.apache.org/licenses/LICENSE-2.0

## Catálogos de padrões de escrita de IA

A instrução editorial concreta (exemplos de ênfases vazias, conectivos empilhados, decalques do inglês, contrastes forçados etc.) e a checagem local em `Estilo.cs` foram informadas pela leitura destes catálogos públicos, todos sob licença MIT:

- [blader/humanizer](https://github.com/blader/humanizer), baseado no guia "Signs of AI writing" da Wikipedia (WikiProject AI Cleanup).
- [Esl1h/humanize-br](https://github.com/Esl1h/humanize-br), em português do Brasil, incluindo a separação entre padrões para corrigir e para vigiar.
- [eurafaeldecarvalho/humanizer-pt-br](https://github.com/eurafaeldecarvalho/humanizer-pt-br), em português do Brasil.

O Texto Natural não copia arquivos, textos de catálogo nem código desses repositórios. As expressões regulares e a redação dos avisos são próprias; as expressões vigiadas são construções comuns da língua. A checagem só aponta padrões que a revisão acrescentou em relação ao original e não é detector de autoria.

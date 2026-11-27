# Rascunho: post do LinkedIn para o lançamento da Caixa-Preta

> Rascunho para o dono revisar. Nada foi publicado no LinkedIn.

**Formato:** carrossel em PDF (post de documento). Arquivo: [`carrossel/carrossel-caixa-preta.pdf`](carrossel/carrossel-caixa-preta.pdf), com 5 slides de 1080 × 1350; as prévias ficam em `carrossel/png/`. A fonte é [`carrossel/slides.html`](carrossel/slides.html), e `pwsh docs/divulgacao/carrossel/build-carousel.ps1` gera o PDF de novo. No LinkedIn: **Começar publicação → Adicionar documento**, com o título "Caixa-Preta: por que meu PC desliga sozinho". O slide 3 usa dados de exemplo e diz isso.

**Link:** vai no primeiro comentário, logo depois de publicar (o slide 5 e o texto avisam). O LinkedIn entrega menos os posts com link externo no texto. Comentário sugerido: `Site e download: https://ogabrielsilva.github.io/caixa-preta-pc-monitor/ · Código: https://github.com/oGabrielSilva/caixa-preta-pc-monitor`

---

## Versão principal (pt-BR, no tom dos posts do dono: vereda-cli, decifra.js, Inspectre)

Depois de uma queda, meu PC começou a desligar e reiniciar sozinho. Fui no Visualizador de Eventos e a única coisa que o Windows diz é Kernel-Power 41: o sistema reiniciou sem ser desligado direito. O porquê, nada. Fonte? Placa-mãe? Temperatura? Chute.

Resolvi parar de chutar e construir a ferramenta que eu queria ter: a Caixa-Preta.

A ideia é a do gravador de voo de avião. Ela fica gravando os sensores do PC o tempo todo e, quando ele cai, você tem o que aconteceu antes da queda:

1. Temperaturas, consumo, carga e as tensões da fonte (+12 V, +5 V e +3,3 V), uma vez por segundo;
2. Os últimos segundos não se perdem quando a energia corta;
3. Cada desligamento inesperado vira um incidente com a causa provável (fonte, superaquecimento, placa-mãe ou software) e o que pesou a favor e contra;
4. Um mini painel sempre por cima das janelas, que fica vermelho quando algo sai do normal.

Tudo local. Sem nuvem, sem conta, sem telemetria.

Aprendizados:

- SQLite em modo WAL aguenta o corte de energia sem perder o que já foi gravado.
- O coletor roda como serviço do Windows, com privilégio pra ler o hardware. O painel não tem privilégio nenhum, só lê o banco.
- Janela com borda de redimensionar vira presa do Snap do Windows quando você arrasta pro canto da tela. Tive que tirar a borda nativa e fazer o redimensionamento na mão.

Stack: .NET 10, Nuxt 4, Nuxt UI, SQLite, WebView2, LibreHardwareMonitor.

É gratuita e open source (MIT), pra Windows 11. Link nos comentários. Se testar, me conta o que ela achou no seu PC. Feedback é muito bem-vindo.

#dotnet #nuxt #opensource #windows #hardware

---
## Versão curta em inglês (opcional)

Does your PC shut down or restart on its own? Windows logs that it happened, not why. Caixa-Preta ("black box") is a free, open-source (MIT) hardware monitor for Windows 11 that records temperatures, power and power supply rails once per second, survives the power cut, and points to the likely cause of each unexpected shutdown, showing the evidence for and against. Everything stays on your machine. Built with .NET 10 and Nuxt 4.

👇 Link in the first comment.

#dotnet #opensource #windows

---
## Antes de postar

- [x] Repositório `oGabrielSilva/caixa-preta-pc-monitor` público, com o código enviado.
- [x] GitHub Pages ligado (Source: **GitHub Actions**).
- [x] Release publicada com o instalador (a mais recente é a `v1.0.2`, que corrige o mini painel nos cantos e embaixo da barra de tarefas).
- [x] Página abrindo no link, e o botão de download levando à página de versões, de onde o instalador é baixado.
- [x] Sem o caso real por enquanto (decisão do dono); o trecho para contá-lo foi tirado.
- [x] Tags Open Graph no ar: título, descrição e imagem 1200 × 630 respondendo.
- [ ] Prévia do link conferida no próprio LinkedIn, por exemplo no [Post Inspector do LinkedIn](https://www.linkedin.com/post-inspector/), para a imagem do Open Graph aparecer.

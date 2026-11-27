# Rascunho: post do LinkedIn para o lançamento da Caixa-Preta

> Rascunho para o dono revisar. Nada foi publicado no LinkedIn.

**Formato:** carrossel em PDF (post de documento). Arquivo: [`carrossel/carrossel-caixa-preta.pdf`](carrossel/carrossel-caixa-preta.pdf), com 5 slides de 1080 × 1350; as prévias ficam em `carrossel/png/`. A fonte é [`carrossel/slides.html`](carrossel/slides.html), e `pwsh docs/divulgacao/carrossel/build-carousel.ps1` gera o PDF de novo. No LinkedIn: **Começar publicação → Adicionar documento**, com o título "Caixa-Preta: por que meu PC desliga sozinho". O slide 3 usa dados de exemplo e diz isso.

**Link:** vai no primeiro comentário, logo depois de publicar (o slide 5 avisa). O LinkedIn entrega menos os posts com link externo no texto. Comentário sugerido: `Site e download: https://ogabrielsilva.github.io/caixa-preta-pc-monitor/ · Código: https://github.com/oGabrielSilva/caixa-preta-pc-monitor`

---

## Versão principal (pt-BR, cerca de 800 caracteres)

Seu PC desliga ou reinicia sozinho? O Windows registra um "desligamento inesperado", mas não diz por quê.

Depois de uma queda, o meu passou a fazer isso. Então construí a Caixa-Preta, um gravador de voo para o PC:

• Grava uma vez por segundo as temperaturas, o consumo e as tensões da fonte (+12 V, +5 V e +3,3 V), sem perder os últimos segundos quando a energia cai.
• Detecta cada desligamento inesperado e aponta a causa provável (fonte, superaquecimento, placa-mãe ou software), mostrando o que pesou a favor e contra.
• Um mini painel sempre à vista acende em vermelho quando algo sai do normal.
• Tudo fica na sua máquina: sem nuvem, sem conta, sem telemetria.

Gratuita e de código aberto (MIT), para Windows 11. Feita com .NET 10 e Nuxt 4.

Se testar, me conta o que ela encontrou. 👇 Link no primeiro comentário.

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

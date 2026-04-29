# ⚔️ JogoDeCartaCLI

> Um jogo de cartas por turnos rodando inteiramente no terminal, construído em C# com .NET 8.

---

## 📌 Sobre o Projeto

**JogoDeCartaCLI** é um projeto de estudo desenvolvido com o objetivo de praticar fundamentos de **programação orientada a objetos** em C#, aplicando na prática conceitos como encapsulamento, separação de responsabilidades, enumeradores, coleções genéricas e controle de fluxo.

O jogo permite que dois jogadores se enfrentem em partidas por turnos, utilizando cartas de ataque, magia e defesa — tudo via linha de comando.

---

## 🎮 Como Funciona

Ao iniciar, o jogador é apresentado ao menu principal com três opções:

```
1 - Iniciar novo Jogo
2 - Ver o Deck do game
3 - Fechar jogo
```

Ao iniciar uma partida, ambos os jogadores recebem nomes e um deck é distribuído automaticamente. A cada turno, cada jogador **puxa 3 cartas aleatórias** da sua mão e escolhe como agir. O jogo continua até que a vida de um dos jogadores chegue a zero.

---

## 🃏 Sistema de Cartas

Cada carta possui os seguintes atributos:

| Atributo     | Tipo     | Descrição                              |
|--------------|----------|----------------------------------------|
| `Titulo`     | `string` | Nome da carta                          |
| `Descricao`  | `string` | Efeito ou descrição narrativa          |
| `Dano`       | `int`    | Valor do dano ou cura aplicado         |
| `TipoDeDano` | `Tipo`   | Define a natureza da carta             |

### Tipos disponíveis (`enum Tipo`):

- 🔥 **Magia** — Dano ou efeito baseado em Mana
- ⚔️ **Físico** — Dano baseado em Vigor
- 🛡️ **Defesa** — Absorção ou reversão de dano

---

## 👤 Atributos do Jogador

```csharp
Vida   = 100  // Pontos de vida
Vigor  = 50   // Amplifica dano físico
Mana   = 50   // Amplifica dano mágico
```

---

## 🗂️ Estrutura do Projeto

```
JogoDeCartaCLI-OriginalBeta/
│
├── src/
│   ├── Models/
│   │   ├── CartaService/
│   │   │   ├── Carta.cs                 # Modelo da carta
│   │   │   ├── CartasDoJogo.cs          # Deck base e lógica de embaralhamento
│   │   │   ├── ApresentacaoDeCartas.cs  # Renderização das cartas no console
│   │   │   └── ManipulacaoDeCartas.cs   # (em desenvolvimento)
│   │   ├── Game.cs                      # Ponto de entrada e menu principal
│   │   ├── Jogador.cs                   # Modelo e ações do jogador
│   │   ├── Time.cs                      # Controle de tempo por round
│   │   └── Tipo.cs                      # Enum de tipos de carta
│   │
│   └── RunGame/
│       └── Partida.cs                   # Gerencia o loop da partida
│
└── Program.cs                           # Entrada da aplicação
```

---

## 🧠 Conceitos Praticados

- **Programação Orientada a Objetos** — Encapsulamento, construtores sobrecarregados, herança implícita
- **Coleções genéricas** — `List<T>`, `Dictionary<TKey, TValue>`, arrays
- **Enumeradores** — `enum Tipo` para categorizar cartas
- **Aleatoriedade controlada** — `Random` para seleção de cartas e embaralhamento
- **Separação de responsabilidades** — Camadas distintas para apresentação, lógica e dados
- **Console I/O** — Leitura de entrada do usuário e formatação com cores no terminal

---

## ⚙️ Tecnologias

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

---

## 🚀 Como Executar

**Pré-requisito:** .NET 8 SDK instalado.

```bash
# Clone o repositório
git clone https://github.com/seu-usuario/JogoDeCartaCLI.git

# Navegue até a pasta do projeto
cd JogoDeCartaCLI/JogoDeCartaCLI-OriginalBeta

# Execute
dotnet run
```

---

## 📋 Status do Projeto

> 🔨 Funcionalidades pendentes ou em revisão:

- [ ] Lógica de ataque completamente funcional (`Atacar` e `Enfeiticar`)
- [ ] Implementação de `ManipulacaoDeCartas`
- [ ] Sistema de timer integrado à partida
- [ ] Efeito especial das cartas de Defesa
- [ ] Refatoração geral da classe `ApresentacaoDeCartas`
- [ ] Desenvolver uma `UI` para o projeto

---

## 👨‍💻 Autor

Desenvolvido por **Glener Chrystian**

[![GitHub](https://img.shields.io/badge/GitHub-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/GlenerDev)

---

# Jogo Pong — C# Windows Forms, POO e Threads

Aplicação desktop desenvolvida em **C#** com **Windows Forms** que implementa o clássico jogo **Pong** para dois jogadores locais. O projeto foi construído como trabalho prático aplicando princípios de **Programação Orientada a Objetos (POO)** e **programação concorrente com Threads**.

---

## Funcionalidades

- **Iniciar Jogo:** inicia a partida e coloca a bola em movimento contínuo.
- **Pausar / Retomar:** suspende a execução da thread do jogo preservando o estado atual da partida.
- **Reiniciar Jogo:** zera a pontuação, centraliza os elementos e inicia uma nova partida.
- **Placar em tempo real:** exibe a pontuação atualizada de ambos os jogadores.
- **Física e colisões:** rebate nas bordas superior/inferior e nas raquetes (com variação de ângulo conforme o ponto de impacto e aumento progressivo de velocidade).
- **Condição de vitória:** a partida encerra automaticamente quando um jogador atinge **5 pontos**.

---

## Controles

| Jogador | Subir | Descer |
| :--- | :---: | :---: |
| **Jogador 1** (esquerda) | `W` | `S` |
| **Jogador 2** (direita) | `↑` (Seta para Cima) | `↓` (Seta para Baixo) |

---

## Estrutura do Projeto

```text
JogoPong/
├── Models/
│   ├── Bola.cs              # Posição, velocidade, movimentação e rebatimento da bola
│   ├── Raquete.cs           # Posição, movimentação vertical e validação dos limites da arena
│   └── Jogador.cs           # Nome, pontuação e associação com a respectiva raquete
├── Engine/
│   └── Jogo.cs              # Regras da partida, colisões, pontuação e controle da thread
├── UI/
│   └── PainelJogo.cs        # Panel customizado com DoubleBuffered para evitar flickering
├── FormularioPrincipal.cs   # Interface gráfica, captura de teclado e renderização
├── FormularioPrincipal.Designer.cs
└── Program.cs               # Ponto de entrada da aplicação
```

---

## Conceitos Aplicados

### Programação Orientada a Objetos (POO)
- **Encapsulamento:** atributos protegidos e modificados apenas por métodos que garantem a integridade do estado do jogo.
- **Associação e Composição:** `Jogador` possui uma `Raquete`; `Jogo` compõe dois `Jogador`es e uma `Bola`.
- **Herança:** `FormularioPrincipal` herda de `Form` e `PainelJogo` herda de `Panel` (habilitando *Double Buffering*).
- **Separação de responsabilidades:** regras de negócio e física isoladas da camada de interface gráfica, comunicando-se por eventos.

### Programação Concorrente (Threads)
- **Thread dedicada (`ThreadProcessamentoPong`):** executa o loop contínuo do jogo (~60 FPS) de forma independente da thread da interface.
- **Sincronização e pausa:** uso de `ManualResetEventSlim` para pausar/retomar sem consumir CPU, `lock` para proteção do estado compartilhado e `volatile` para visibilidade imediata das teclas e flags de controle.
- **Atualização thread-safe da UI:** comunicação com os controles do Windows Forms via `BeginInvoke`, evitando travamentos e *deadlocks*.
- **Encerramento seguro:** finalização limpa da thread no evento `FormClosing` com `Join`, garantindo que nenhum processo fique ativo após fechar a janela.

---

## Pré-requisitos

- **Sistema Operacional:** Windows 10 ou 11
- **IDE:** Visual Studio (com a carga de trabalho *Desenvolvimento para desktop com .NET*)
- **Runtime:** .NET Framework 4.x ou .NET 8.0 *(ajuste conforme a versão utilizada no projeto)*

---

## Como Executar

1. Clone este repositório:
   ```bash
   git clone [https://github.com/SEU_USUARIO/SEU_REPOSITORIO.git](https://github.com/SEU_USUARIO/SEU_REPOSITORIO.git)
   ```
2. Abra o arquivo de solução (`.sln`) no **Visual Studio**.
3. Aguarde a restauração das dependências, se houver.
4. Pressione **F5** (ou clique no botão **Iniciar**) para compilar e executar a aplicação.

---

## Demonstração

- **Vídeo demonstrativo:** [Inserir link do vídeo]

*(Opcional: adicione capturas de tela na pasta `docs/` do repositório e exiba aqui usando `![Tela do Jogo](docs/print.png)`)*

---

## Autores

- **[Seu Nome Completo]** — [Link do GitHub](https://github.com/SEU_USUARIO)
- **[Nome do Integrante 2]** *(remova se for trabalho individual)*

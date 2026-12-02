# Colónia em Marte

Jogo de estratégia por turnos para 2 a 4 jogadores, feito em C# e jogado na consola através de comandos de texto. Cada jogador gere uma colónia, constrói módulos num mapa 8x8, gere recursos e tenta ser o primeiro a atingir **15 colonos**.

## Como correr

### Requisitos
- [.NET SDK 6.0](https://dotnet.microsoft.com/download) ou superior

### Passos

```bash
# 1. Criar um projeto de consola (se ainda não tiveres um)
dotnet new console -n ColoniaMarte
cd ColoniaMarte

# 2. Substituir o conteúdo de Program.cs pelo código deste projeto

# 3. Executar
dotnet run
```

O programa lê comandos do teclado (um por linha). Para **terminar**, basta enviar uma linha vazia.

## O mapa

Mapa de 8x8. As colunas vão de `A` a `H` e as linhas de `1` a `8` (ex.: `B2`).

| Símbolo | Terreno   | Notas                          |
|---------|-----------|--------------------------------|
| `.`     | Planície  | Permite módulos `S` e `H`      |
| `~`     | Gelo      | Permite módulos `X` (água)     |
| `^`     | Minério   | Permite módulos `X` (metal)    |
| `#`     | Cratera   | Não se pode construir          |

### Bases

| Jogador | Base | Símbolo no mapa |
|---------|------|-----------------|
| 1       | B2   | `B1`            |
| 2       | G7   | `B2`            |
| 3       | G2   | `B3`            |
| 4       | B7   | `B4`            |

## Comandos

| Comando | Descrição |
|---------|-----------|
| `RJ <nome>` | Registar um jogador |
| `LJ` | Listar jogadores (nome, jogos, vitórias, empates, derrotas) |
| `IJ <j1> <j2> [j3] [j4]` | Iniciar um jogo com 2 a 4 jogadores registados |
| `DJ` | Mostrar o mapa e o estado atual do jogo |
| `CM <jogador> <módulo> <coordenada>` | Construir um módulo (`S`, `X` ou `H`) |
| `TR <jogador> <origem> <destino>` | Trocar 2 unidades de um recurso por 1 de outro (`E`, `A` ou `M`) |
| `DM <jogador> <coordenada>` | Demolir um módulo próprio |
| `TT` | Terminar o turno |

### Exemplo de sessão

```
RJ Ana
RJ Rui
IJ Ana Rui
DJ
CM Ana S C2
CM Ana H B3
TT
```

## Regras

### Recursos
Cada jogador começa com **4 de Energia (E)**, **4 de Água (A)** e **4 de Metal (M)**.

### Módulos

| Módulo | Nome | Terreno | Custo | Efeito no fim do turno |
|--------|------|---------|-------|------------------------|
| `S` | Painel solar | Planície | 2 M | +2 Energia |
| `X` | Extrator | Gelo ou Minério | 2 M + 1 E | +2 Água (gelo) ou +2 Metal (minério) |
| `H` | Habitat | Planície | 2 M + 2 A | Gera colonos (ver abaixo) |

###

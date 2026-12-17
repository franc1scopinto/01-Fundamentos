# 🍎 Manipulação de Listas (List) em C#

## 📌 Sobre o projeto

Este projeto consiste na exploração e manipulação de listas utilizando a linguagem C#.

Foram desenvolvidos exemplos práticos com listas de frutas e números inteiros, permitindo compreender como criar, percorrer, consultar, adicionar, inserir e remover elementos de uma coleção.

O projeto também permite que o utilizador introduza 10 números inteiros, que são armazenados numa lista e apresentados posteriormente no terminal.

## 🎯 Objetivo

Compreender o funcionamento das listas (`List<T>`) em C# e aprender a manipular coleções de dados dinamicamente, utilizando diferentes estruturas de repetição e métodos.

## ⚙️ Funcionalidades

### Parte 1 — Manipulação de frutas

- Declarar e inicializar uma lista de frutas.
- Percorrer a lista utilizando `foreach`.
- Percorrer a lista utilizando `for`.
- Consultar um elemento através do seu índice.
- Adicionar elementos utilizando `Add()`.
- Adicionar vários elementos utilizando `AddRange()`.
- Inserir elementos numa posição específica utilizando `Insert()`.
- Remover elementos utilizando `Remove()`.
- Verificar a existência de elementos utilizando `Contains()`.

### Parte 2 — Entrada de números pelo utilizador

- Criar uma lista vazia de números inteiros.
- Solicitar 10 números ao utilizador.
- Converter os valores introduzidos para inteiros.
- Armazenar os números na lista utilizando `Add()`.
- Limpar o terminal utilizando `Console.Clear()`.
- Apresentar todos os números introduzidos utilizando `foreach`.

## 🧠 Conceitos aplicados

| Conceito / Método | Aplicação no projeto |
|---|---|
| `List<string>` | Criar uma lista de frutas. |
| `List<int>` | Criar uma lista de números inteiros. |
| `foreach` | Percorrer todos os elementos de uma lista. |
| `for` | Percorrer uma lista através dos índices. |
| `Count` | Obter a quantidade de elementos. |
| Índices `[ ]` | Aceder a elementos específicos. |
| `Add()` | Adicionar um elemento ao final da lista. |
| `AddRange()` | Adicionar vários elementos de uma coleção. |
| `Insert()` | Inserir um elemento numa posição específica. |
| `Remove()` | Remover um elemento pelo seu valor. |
| `Contains()` | Verificar se determinado elemento existe. |
| `int.Parse()` | Converter uma string para inteiro. |
| `Console.ReadLine()` | Receber dados introduzidos pelo utilizador. |
| `Console.Clear()` | Limpar o conteúdo do terminal. |
| `var` | Inferir automaticamente o tipo de uma variável. |

## 🔄 Funcionamento do programa

### Parte 1 — Lista de frutas

1. É criada uma lista com quatro frutas.
2. Os elementos são apresentados utilizando `foreach`.
3. A lista é percorrida novamente utilizando `for`.
4. É consultado um elemento específico através do índice.
5. É adicionada uma fruta utilizando `Add()`.
6. São adicionadas várias frutas utilizando `AddRange()`.
7. É inserido um elemento numa posição específica utilizando `Insert()`.
8. É removido um elemento utilizando `Remove()`.
9. É verificada a existência de um elemento através de `Contains()`.

### Parte 2 — Lista de números inteiros

1. É criada uma lista vazia de números inteiros.
2. O ciclo `for` solicita 10 números ao utilizador.
3. Cada número introduzido é convertido para inteiro.
4. Os números são armazenados na lista utilizando `Add()`.
5. O terminal é limpo através de `Console.Clear()`.
6. Os números armazenados são apresentados utilizando `foreach`.

## 💻 Exemplo de execução

```text
Insira o 1º número:
10

Insira o 2º número:
25

Insira o 3º número:
30

...

Insira o 10º número:
100

10
25
30
...
100
```

## 📚 O que aprendi?

- Criar listas de diferentes tipos de dados.
- Percorrer coleções utilizando `for` e `foreach`.
- Compreender a utilização dos índices.
- Consultar a quantidade de elementos com `Count`.
- Adicionar, inserir e remover elementos.
- Verificar a existência de elementos numa lista.
- Receber dados do utilizador e armazená-los numa coleção.
- Converter valores introduzidos para números inteiros.
- Trabalhar com listas de forma dinâmica.

## ⚠️ Dificuldades encontradas

Entender o conceito de Array numa primeira fase
Declaração de array em C#
Manipulação de Array

OBS: As dificuldades citadas já foram superadas
## 🚀 Melhorias futuras

- Permitir que o utilizador escolha a quantidade de números.
- Calcular a soma e a média dos números introduzidos.
- Identificar o maior e o menor número da lista.
- Ordenar os números em ordem crescente e decrescente.
- Pesquisar e remover números específicos.

## 📊 Estado do projeto

Em desenvolvimento — versão atualizada.
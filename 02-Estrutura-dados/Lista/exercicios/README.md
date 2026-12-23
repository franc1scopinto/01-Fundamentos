# Exercício 05 — Análise de Números com Listas

## Sobre o projeto

Este exercício consiste em desenvolver um programa em C# que permite ao utilizador inserir 10 números inteiros, armazená-los numa lista e realizar algumas operações matemáticas com os valores introduzidos.

O objetivo é praticar a utilização de listas (`List<T>`) e aprender a percorrer os seus elementos para obter informações.

## Objetivos

- Praticar a criação e manipulação de listas.
- Receber dados introduzidos pelo utilizador.
- Percorrer os elementos de uma lista.
- Realizar operações matemáticas com os valores armazenados.
- Identificar o maior e o menor número de uma lista.

## Funcionalidades

O programa permite:

1. Solicitar ao utilizador a introdução de 10 números.
2. Armazenar os números numa lista de inteiros.
3. Mostrar todos os números introduzidos.
4. Calcular e apresentar a soma dos números.
5. Calcular e apresentar a média.
6. Identificar e apresentar o maior número.
7. Identificar e apresentar o menor número.

## Conceitos e recursos utilizados

| Conceito | Aplicação |
|---|---|
| `List<int>` | Criar uma lista para armazenar números inteiros. |
| `for` | Repetir a entrada de dados 10 vezes. |
| `Console.ReadLine()` | Receber os números introduzidos pelo utilizador. |
| `int.Parse()` | Converter os dados recebidos em números inteiros. |
| `Add()` | Adicionar os números à lista. |
| `foreach` | Percorrer e apresentar os elementos da lista. |
| `Sum()` | Calcular a soma dos números. |
| `Count` | Obter a quantidade de elementos da lista. |
| `Max()` | Encontrar o maior número. |
| `Min()` | Encontrar o menor número. |
| `Console.Clear()` | Limpar o ecrã durante a introdução dos números. |

## Funcionamento

Primeiro, o programa cria uma lista de inteiros vazia. Em seguida, utiliza um ciclo `for` para solicitar ao utilizador 10 números, adicionando cada valor à lista através do método `Add()`.

Depois da entrada dos dados, utiliza o `foreach` para apresentar os números armazenados.

Para realizar os cálculos, utiliza os métodos `Sum()`, `Max()` e `Min()`. A média é calculada dividindo a soma dos números pela quantidade de elementos existentes na lista (`Count`).

O programa também demonstra uma segunda forma de calcular a soma, utilizando uma variável acumuladora e um ciclo `foreach`.

## O que aprendi

Com este exercício, pratiquei a utilização de listas em C#, a entrada de dados através do utilizador e a realização de operações matemáticas sobre os elementos de uma coleção.

Também compreendi que uma mesma operação, como calcular a soma, pode ser realizada de diferentes maneiras: utilizando métodos disponíveis no C# ou implementando a lógica manualmente através de ciclos.

## Melhorias futuras

- Validar os dados introduzidos para evitar erros quando o utilizador não inserir um número inteiro.
- Permitir que o utilizador escolha quantos números pretende inserir.
- Calcular a média com casas decimais.
- Apresentar os números por ordem crescente ou decrescente.
- Identificar os números pares e ímpares.

## Estado do exercício

**Concluído** — Exercício desenvolvido para praticar listas, ciclos e operações matemáticas em C#.
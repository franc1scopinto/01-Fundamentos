# 🔢 Verificador de Número Par ou Ímpar em C#

## 📌 Sobre o projeto

Este projeto consiste no desenvolvimento de um programa em C# que verifica se um número inteiro introduzido pelo utilizador é par ou ímpar.

A aplicação utiliza o operador módulo (%) para verificar o resto da divisão do número por 2.

## 🎯 Objetivo

Praticar estruturas condicionais, variáveis, operadores aritméticos e entrada e saída de dados utilizando C#.

## ⚙️ Funcionalidades

- Solicitar um número inteiro ao utilizador.
- Verificar se o número é par ou ímpar.
- Apresentar o resultado no terminal.

## 🧠 Conceitos aplicados

| Conceito | Aplicação no projeto |
|---|---|
| `Console.WriteLine()` | Apresentar mensagens no terminal. |
| `Console.ReadLine()` | Receber o número introduzido pelo utilizador. |
| `int` | Armazenar o número inteiro. |
| `Convert.ToInt16()` | Converter a entrada para um inteiro de 16 bits. |
| `if` | Verificar se a condição é verdadeira. |
| `else` | Executar uma alternativa quando a condição é falsa. |
| Operador `%` | Obter o resto da divisão. |
| Operador `==` | Comparar dois valores. |
| Interpolação de strings | Apresentar o número no resultado. |

## 🔄 Funcionamento do programa

1. O programa solicita um número inteiro ao utilizador.
2. O valor introduzido é convertido para um número inteiro.
3. O operador `%` calcula o resto da divisão do número por 2.
4. Se o resto for igual a zero, o número é par.
5. Caso contrário, o número é ímpar.
6. O resultado é apresentado no terminal.

## 💻 Exemplo de execução

**Exemplo 1 — Número par**

```text
Insira um número:
8

O número: 8 é PAR
```

**Exemplo 2 — Número ímpar**

```text
Insira um número:
7

O número: 7 é impar
```

## 📚 O que aprendi?

- Receber dados introduzidos pelo utilizador.
- Converter strings em números inteiros.
- Utilizar o operador módulo (`%`).
- Comparar valores utilizando `==`.
- Construir estruturas condicionais com `if` e `else`.
- Compreender a diferença entre números pares e ímpares.

## ⚠️ Dificuldades encontradas

Nenhuma

## 🚀 Melhorias futuras

- Validar se o utilizador introduziu um número válido.
- Permitir verificar vários números sem reiniciar o programa.
- Criar um método separado para verificar se um número é par ou ímpar.

## 📊 Estado do projeto

Concluído — versão inicial.
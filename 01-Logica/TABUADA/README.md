# 🔢 Gerador de Tabuada em C#

## 📌 Sobre o projeto

Este projeto consiste no desenvolvimento de um programa em C# que gera a tabuada de um número inteiro escolhido pelo utilizador.

O programa apresenta a tabuada de multiplicação de 1 até 12 e permite que o utilizador escolha se pretende continuar a gerar outras tabuadas ou terminar a execução.

## 🎯 Objetivo

Praticar estruturas de repetição, estruturas condicionais, variáveis e manipulação de cadeias de caracteres (strings) utilizando C#.

## ⚙️ Funcionalidades

- Solicitar um número inteiro ao utilizador.
- Gerar a tabuada de multiplicação de 1 até 12.
- Permitir gerar várias tabuadas na mesma execução.
- Perguntar ao utilizador se pretende continuar.
- Terminar o programa quando o utilizador introduzir a letra N ou n.

## 🧠 Conceitos aplicados

| Conceito | Aplicação no projeto |
|---|---|
| `bool` | Controlar a repetição do programa. |
| `while` | Permitir gerar várias tabuadas. |
| `for` | Repetir a multiplicação de 1 até 12. |
| `int` | Armazenar o número introduzido. |
| `Convert.ToInt16()` | Converter a entrada para um número inteiro de 16 bits. |
| `Console.ReadLine()` | Receber informações do utilizador. |
| Interpolação de strings | Apresentar os resultados das multiplicações. |
| `if` | Verificar se o utilizador pretende terminar. |
| `break` | Interromper o ciclo quando a resposta é N ou n. |
| `string` | Armazenar a resposta do utilizador. |
| Índices de strings | Aceder ao primeiro carácter através de `pergunta[0]`. |
| Operador lógico `||` | Verificar duas condições alternativas. |

## 🔄 Funcionamento do programa

1. O programa inicia com a variável `cont` definida como `true`.
2. O ciclo `while` verifica se deve continuar a execução.
3. O utilizador introduz um número inteiro.
4. O ciclo `for` gera a tabuada desse número, de 1 até 12.
5. O programa pergunta se o utilizador pretende continuar.
6. Se a primeira letra da resposta for N ou n, o `break` interrompe o ciclo.
7. Caso contrário, o programa volta a solicitar outro número.

## 💻 Exemplo de execução

```text
Insira um número inteiro:
5

5X1=5
5X2=10
5X3=15
...
5X12=60

Continuar:
s

Insira um número inteiro:
7

7X1=7
7X2=14
...
7X12=84

Continuar:
n
```

## 📚 O que aprendi?

- Utilizar o ciclo `while` para repetir operações.
- Utilizar o ciclo `for` para gerar sequências.
- Trabalhar com variáveis booleanas.
- Utilizar condições para controlar a execução.
- Aceder a caracteres de uma string através dos índices.
- Utilizar `break` para interromper ciclos.
- Fatiamento de string em C#


## ⚠️ Dificuldades encontradas

- Fatiar uma cadeia de caracteres

## 🚀 Melhorias futuras

- Validar se o utilizador introduziu um número válido.
- Verificar se a resposta não está vazia antes de utilizar `pergunta[0]`.
- Permitir que o utilizador escolha até onde pretende gerar a tabuada.
- Melhorar a apresentação do menu.

## 📊 Estado do projeto

Concluído — versão inicial.
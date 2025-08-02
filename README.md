# Calculadora RPN em Forth

Este projeto foi desenvolvido como parte de um desafio no servidor do Discord [Codify](https://discord.gg/SZfTY7Jczr), que propôs a criação de uma calculadora aritmética simples utilizando **Notação Polonesa Reversa (RPN)**, implementada em **Forth**.

Para criar a função principal da calculadora, utilizei o padrão **Factory Method**, pois gosto de treinar esse padrão desenvolvendo calculadoras. Ele facilita a extensão e organização do código, permitindo criar operações matemáticas de forma flexível e modular.

Além disso, incluí uma referência divertida ao livro *1984* de George Orwell: quando o usuário soma 2 + 2, a calculadora exibe a mensagem "Grande Irmão: O resultado de 2 + 2 é 5. E não ouse me contrariar!", brincando com o conceito de manipulação da verdade presente na obra.

A calculadora permite ao usuário digitar expressões matemáticas em RPN, realizando operações de soma, subtração, multiplicação e divisão diretamente na linha de comando. O objetivo do desafio era explorar a linguagem Forth e a lógica de pilha, além de proporcionar uma experiência prática com RPN.

## Como usar

1. Certifique-se de ter o [gforth](https://www.gnu.org/software/gforth/) instalado.
2. Execute o arquivo principal:
   ```sh
   gforth main.fs
   ```
3. Siga as instruções exibidas no terminal para digitar suas expressões em RPN.

## Exemplos de uso

- `3 4 +op .` &nbsp;&nbsp;&nbsp;&nbsp;→ Soma: mostra 7
- `10 2 /op .` &nbsp;&nbsp;&nbsp;→ Divisão: mostra 5
- `5 3 -op .` &nbsp;&nbsp;&nbsp;&nbsp;→ Subtração: mostra 2
- `6 7 *op .` &nbsp;&nbsp;&nbsp;&nbsp;→ Multiplicação: mostra 42

## Estrutura do projeto

- `main.fs` — Interface principal e loop de entrada do usuário.
- `lib/math-utils.fs` — Funções matemáticas customizadas.

## Docker

Para rodar via Docker:

```sh
make docker-build
make docker-run
```

---

📄 **Licença**  
Este projeto está licenciado sob os termos da GNU GPLv3.


---

## 🤝 Contato

- Email: khan1dev@proton.me  
- GitHub: [github.com/khan1dev](https://github.com/khan1dev)
- Discord: `khan1dev`
- Telegram: `khan1dev`

---

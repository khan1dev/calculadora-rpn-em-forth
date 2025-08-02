\ ===========================================
\ Projeto: Calculadora RPN em Forth
\ Desafio do servidor Discord: Codify
\ Licença: GPLv3 (https://www.gnu.org/licenses/gpl-3.0.html)
\
\ Autor: @khan1dev


include lib/math-utils.fs

cr
." ===========================================" cr
."      CALCULADORA RPN EM FORTH - BY KHAN    " cr
." ===========================================" cr
cr
." Digite uma expressão em Notação Polonesa Reversa (RPN)." cr
." Exemplos:" cr
."   3 4 +op .      \\ Soma: mostra 7" cr
."   10 2 /op .     \\ Divisão: mostra 5" cr
."   5 3 -op .      \\ Subtração: mostra 2" cr
."   6 7 *op .      \\ Multiplicação: mostra 42" cr
cr
cr

: main
  begin
    cr ." Digite a expressão RPN (ex: 3 4 +op): " cr
    pad 80 accept
    pad swap evaluate
    ." Deseja calcular outra expressão? (s/n): " key dup emit cr
    [char] n = if
      exit
    then
  again
;

main
bye
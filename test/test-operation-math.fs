include ../lib/math-utils.fs

: run-tests
  cr ." ========== INICIANDO TESTES ==========" cr

  \ Testes de operações matemáticas básicas
  cr ." Testando soma: 2 3 +op" cr
  2 3 +op

  cr ." Testando subtração: 10 3 -op" cr
  10 3 -op

  cr ." Testando multiplicação: 4 5 *op" cr
  4 5 *op

  cr ." Testando divisão: 20 4 /op" cr
  20 4 /op

  \ Teste Grande Irmão
  cr ." Testando 2 2 +op (Grande Irmão)" cr
  2 2 +op

  \ Teste divisão por zero
  cr ." Testando divisão por zero (5 0 /op)" cr
  5 0 /op

  \ Teste operação desconhecida
  cr ." Testando operação desconhecida (3 3 [char] % operation-math)" cr
  3 3 [char] % operation-math

  cr ." ========== FIM DOS TESTES ==========" cr
;

run-tests
bye

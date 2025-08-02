: operation-math ( a b op -- )
  depth 3 < if
    ." Erro: pilha insuficiente para operação" cr
    rdrop exit
  then
  >r

  2dup

  r@ [char] + = if
    2dup 2 = swap 2 = and if
      2drop rdrop
      ." Grande Irmão: O resultado de 2 + 2 é 5. E não ouse me contrariar!" cr
      exit
    then
    + ." Resultado: " . cr rdrop exit
  then

  r@ [char] - = if - ." Resultado: " . cr rdrop exit then
  r@ [char] * = if * ." Resultado: " . cr rdrop exit then
  r@ [char] / = if
    dup 0= if
      drop rdrop
      ." Erro: divisão por zero!" cr
      exit
    then
    / ." Resultado: " . cr rdrop exit
  then

  rdrop
  ." Operação desconhecida" cr
;


: +op [char] + operation-math ;
: -op [char] - operation-math ;
: *op [char] * operation-math ;
: /op [char] / operation-math ;

Essa "conta de prova real" se chama **Algoritmo de Luhn**. Ela é bem simples e só usa multiplicação por 2 e soma.

Para ficar fácil de ver, vamos testar com um número fictício pequeno de **16 dígitos**:
`4 5 3 2  0 1 5 1  1 2 8 3  0 3 6 6`

### Passo 1: Dobre um número sim, outro não

Começando do **penúltimo** número e indo da direita para a esquerda, multiplique por **2** um número sim, outro não:

```text
Número:   4   5   3   2   0   1   5   1   1   2   8   3   0   3   6   6
Dobra?   x2   -  x2   -  x2   -  x2   -  x2   -  x2   -  x2   -  x2   -
          ↓       ↓       ↓       ↓       ↓       ↓       ↓       ↓
Resultado: 8  5   6   2   0   1  10   1   2   2  16   3   0   3  12   6

```

### Passo 2: Não deixe nenhum resultado maior que 9

Toda vez que o resultado passar de `9`, **some os dois algarismos** dele (ou subtraia 9, dá o mesmo):

* `10` → `1 + 0 = 1`
* `16` → `1 + 6 = 7`
* `12` → `1 + 2 = 3`

Agora a fila de números fica assim:
`8, 5, 6, 2, 0, 1, 1, 1, 2, 2, 7, 3, 0, 3, 3, 6`

### Passo 3: Some tudo

`8 + 5 + 6 + 2 + 0 + 1 + 1 + 1 + 2 + 2 + 7 + 3 + 0 + 3 + 3 + 6 = 50`

### Passo 4: A prova real

A soma deu **50**. Se o resultado terminar em **0** (for divisível por 10), o número é **matematicamente válido**. Se der qualquer outro final (como 49 ou 52), o sistema já sabe na hora que você digitou algum número errado.

---

**Para que isso serve na prática?**
Se você digitar um número errado sem querer (por exemplo, trocar o último `6` por um `7`), a soma vai dar `51` — não termina em zero, e o site já avisa *"número de cartão inválido"* antes mesmo de gastar tempo tentando cobrar no banco.

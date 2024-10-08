// test/test-validateArrayElements.mjs
import assert from 'node:assert';
import { validateArrayElements } from '../51650_T1_E1.mjs';

describe('validateArrayElements', () => {
    const elementValidator = {
        validators: [
            (n) => typeof n === 'number' && n > 0,  // Verificar se é um número positivo
            (n) => n % 2 === 0                     // Verificar se é um número par
        ],
    };

    const stringValidator = {
        validators: [
            (str) => typeof str === 'string',     // Verificar se é uma string
            (str) => str.length > 3,              // Verificar se o comprimento é maior que 3
        ],
    };
  
    const mixedValidator = {
        validators: [
            (val) => typeof val === 'number', 
            (val) => val >= 10 && val <= 100,    // Verificar se está entre 10 e 100
        ],
    };

    // Validador para verificar se todos os elementos são números primos positivos
    const primeValidator = {
        validators: [
            (n) => typeof n === 'number' && n > 1,   // Verificar se é um número positivo maior que 1
            (n) => {  // Função para verificar se é um número primo
                if (n < 2) return false;
                for (let i = 2; i <= Math.sqrt(n); i++) {
                    if (n % i === 0) return false;
                }
                return true;
            },
        ],
    };

    // Validador para verificar se todos os caracteres são consoantes maiúsculas
    const consonantValidator = {
        validators: [
            (char) => typeof char === 'string' && char.length === 1, // Verificar se é um único caracter
            (char) => /[BCDFGHJKLMNPQRSTVWXYZ]/.test(char),           // Verificar se é uma consoante maiúscula
        ],
    };

    // Validador para verificar se as strings têm mais de 3 caracteres e começam com uma letra maiúscula
    const capitalizedValidator = {
        validators: [
            (str) => typeof str === 'string',                   // Verificar se é uma string
            (str) => str.length > 3,                            // Verificar se o comprimento é maior que 3
            (str) => /^[A-Z]/.test(str),                        // Verificar se começa com uma letra maiúscula
        ],
    };

    // Testes para validadores de números
    it('deve retornar true para um array de números pares positivos', () => {
        const arr1 = [2, 4, 6]; 
        assert.strictEqual(validateArrayElements(arr1, elementValidator), true);
    });

    it('deve retornar false para um array que contém números negativos', () => {
        const arr2 = [2, -4, 6]; 
        assert.strictEqual(validateArrayElements(arr2, elementValidator), false);
    });

    it('deve retornar false para um array de números ímpares', () => {
        const arr3 = [1, 3, 5];  
        assert.strictEqual(validateArrayElements(arr3, elementValidator), false);
    });

    // Testes para validadores de strings
    it('deve retornar true para um array de strings com comprimento maior que 3', () => {
        const strArr1 = ['anaconda', 'SSSSSSSSSSSSS', 'teste']; 
        assert.strictEqual(validateArrayElements(strArr1, stringValidator), true);
    });

    it('deve retornar false para um array com strings curtas', () => {
        const strArr2 = ['oi', 'ok', 'anchovas'];
        assert.strictEqual(validateArrayElements(strArr2, stringValidator), false);
    });

    it('deve retornar false para um array que contém valores que não são strings', () => {
        const strArr3 = [123, 'abc', 'RBF'];
        assert.strictEqual(validateArrayElements(strArr3, stringValidator), false);
    });

    // Testes para validadores mistos
    it('deve retornar true para um array de números entre 10 e 100', () => {
        const mixedArr1 = [21, 26, 40, 99];  
        assert.strictEqual(validateArrayElements(mixedArr1, mixedValidator), true);
    });


    it('deve retornar false para um array com números fora do intervalo', () => {
        const mixedArr2 = [0, 143, 288, 374];   
        assert.strictEqual(validateArrayElements(mixedArr2, mixedValidator), false);
    });


    it('deve retornar false para um array que contém valores que não são números', () => {
        const mixedArr3 = [40, 'BU', 18];   
        assert.strictEqual(validateArrayElements(mixedArr3, mixedValidator), false);
    });


    // Novos Testes

    // Teste para números primos positivos
    it('deve retornar true para um array de números primos positivos', () => {
        const primeArr1 = [2, 3, 5, 7, 11];  
        assert.strictEqual(validateArrayElements(primeArr1, primeValidator), true);
    });

    it('deve retornar false para um array que contém números não primos ou negativos', () => {
        const primeArr2 = [2, 4, 5, -7];   
        assert.strictEqual(validateArrayElements(primeArr2, primeValidator), false);
    });

    // Teste para consoantes maiúsculas
    it('deve retornar true para um array de consoantes maiúsculas', () => {
        const consonantArr1 = ['B', 'C', 'D', 'F'];  
        assert.strictEqual(validateArrayElements(consonantArr1, consonantValidator), true);
    });


    it('deve retornar false para um array que contém números ou vogais', () => {
        const consonantArr2 = ['A', 'B', 'C', 2];   
        assert.strictEqual(validateArrayElements(consonantArr2, consonantValidator), false);
    });

    it('deve retornar false para um array que contém números ou vogais', () => {
        const consonantArr2 = ['A', 'b', 'C', 'L'];   
        assert.strictEqual(validateArrayElements(consonantArr2, consonantValidator), false);
    });


    // Teste para strings com mais de 3 caracteres e começadas por letra maiúscula
    it('deve retornar true para um array de strings com mais de 3 caracteres e começadas por maiúscula', () => {
        const capitalizedArr1 = ['Teste', 'Exemplo', 'Texto'];  
        assert.strictEqual(validateArrayElements(capitalizedArr1, capitalizedValidator), true);
    });

    it('deve retornar false para um array que contém strings começadas por minúscula ou curtas', () => {
        const capitalizedArr2 = ['exemplo', 'Test', 'sim'];   
        assert.strictEqual(validateArrayElements(capitalizedArr2, capitalizedValidator), false);
    });

    it('deve retornar false para um array que contém strings começadas por minúscula ou curtas', () => {
        const capitalizedArr2 = [' ', 'Test', 'Sim'];   
        assert.strictEqual(validateArrayElements(capitalizedArr2, capitalizedValidator), false);
    });

    it('deve retornar false para um array que contém strings começadas por minúscula ou curtas', () => {
        const capitalizedArr2 = ['.', 'Test', 'Sim'];   
        assert.strictEqual(validateArrayElements(capitalizedArr2, capitalizedValidator), false);
    });
});

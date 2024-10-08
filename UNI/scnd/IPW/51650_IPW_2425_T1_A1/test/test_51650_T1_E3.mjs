// test/test-copyValidArrayElementsPrototype.mjs

import assert from 'node:assert';
import '../51650_T1_E3.mjs'; // Importa o módulo que modifica o Array.prototype

describe('Array.prototype.copyValidArrayElements', () => {
    const elementValidators = [
        {
            validators: [s => typeof s === 'string' && s.length > 2, s => s[0] === 'a'] // Valida se a string tem mais de 2 caracteres e começa com 'a'
        },
        {
            validators: [s => Number.isInteger(s)] // Valida se é um número inteiro
        }
    ];

    const elementValidators2 = [
        {
            validators: [
                s => typeof s === 'string' && s.includes('e'), // Valida se a string contém a letra 'e'
                s => s.length % 2 === 0                          // Valida se a string tem comprimento par
            ]
        },
        {
            validators: [
                n => typeof n === 'number' && Primo(n)      // Valida se é um número primo
            ]
        }
    ];

    function Primo(num) {
        if (num <= 1) return false;
        for (let i = 2; i <= Math.sqrt(num); i++) {
            if (num % i === 0) return false;
        }
        return true;
    }

    // Testes para o primeiro validador
    it('deve retornar um array vazio para strings que não atendem aos validadores', () => {
        const arr1 = ["a"];
        assert.deepStrictEqual(arr1.copyValidArrayElements(elementValidators), []);
    });

    it('deve retornar o inteiro para entrada válida de inteiro', () => {
        const arr2 = [123];
        assert.deepStrictEqual(arr2.copyValidArrayElements(elementValidators), [123]);
    });

    it('deve retornar strings e inteiros válidos que atendem aos validadores', () => {
        const arr3 = ["abc", 123];
        assert.deepStrictEqual(arr3.copyValidArrayElements(elementValidators), ["abc", 123]);
    });

    // Testes adicionais para validadores existentes
    it('deve retornar um array vazio para um array de strings curtas que não começam com "a"', () => {
        const arr4 = ["ab", "bcd", "xyz"];
        assert.deepStrictEqual(arr4.copyValidArrayElements(elementValidators), []);
    });

    it('deve retornar um array com as strings válidas que começam com "a"', () => {
        const arr5 = ["abobora", "banana", "almondegas"];
        assert.deepStrictEqual(arr5.copyValidArrayElements(elementValidators), ["abobora", "almondegas"]);
    });

    it('deve retornar um array vazio se o array de entrada estiver vazio', () => {
        const arr6 = [];
        assert.deepStrictEqual(arr6.copyValidArrayElements(elementValidators), []);
    });

    // Testes para o segundo validador
    it('deve retornar strings que contêm a letra "e" e têm comprimento par', () => {
        const arr7 = ["elefante", "gato", "cao", "sol"];
        assert.deepStrictEqual(arr7.copyValidArrayElements(elementValidators2), ["elefante"]);
    });

    it('deve retornar um array vazio se não houver strings que contenham "e" ou com comprimento ímpar', () => {
        const arr8 = ["gato", "sol", "lobo"];
        assert.deepStrictEqual(arr8.copyValidArrayElements(elementValidators2), []);
    });

    // Testes para verificar números primos
    it('deve retornar números primos válidos', () => {
        const arr9 = [2, 3, 4, 5, 10, 11];
        assert.deepStrictEqual(arr9.copyValidArrayElements(elementValidators2), [2, 3, 5, 11]);
    });

    it('deve retornar um array vazio para números que não são primos', () => {
        const arr10 = [4, 6, 8, 9, 10];
        assert.deepStrictEqual(arr10.copyValidArrayElements(elementValidators2), []);
    });

    it('deve retornar um array vazio se não houver elementos válidos', () => {
        const arr11 = [null, undefined, "gatchito"];
        assert.deepStrictEqual(arr11.copyValidArrayElements(elementValidators2), []);
    });
});

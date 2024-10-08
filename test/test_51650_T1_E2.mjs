import assert from 'node:assert';
import { copyValidArrayElements } from '../51650_T1_E2.mjs';

describe('copyValidArrayElements', () => {
    const elementValidators = [
        {
            validators: [
                s => typeof s === 'string' && s.length > 2, // Valida se a string tem mais de 2 caracteres
                s => s[0] === 'a'                            // Valida se a string começa com 'a'
            ],
        },
        {
            validators: [
                s => Number.isInteger(s)                     // Valida se é um número inteiro
            ]
        }
    ];

    const elementValidators2 = [
        {
            validators: [
                s => typeof s === 'string' && s.includes('z'), // Valida se a string contém a letra 'z'
                s => s.length > 4                              // Valida se a string tem mais de 4 caracteres
            ],
        },
        {
            validators: [
                s => typeof s === 'number' && s < 100,       // Valida se é um número e menor que 100
                s => s % 2 !== 0                               // Valida se o número é ímpar
            ]
        }
    ];

    // Testes para o primeiro conjunto de validadores (elementValidators)
    it('deve retornar um array vazio para strings que não atendem aos validadores', () => {
        const arr1 = ["a"];
        assert.deepStrictEqual(copyValidArrayElements(arr1, elementValidators), []);
    });

    it('deve retornar o inteiro para entrada válida de inteiro', () => {
        const arr2 = [123];
        assert.deepStrictEqual(copyValidArrayElements(arr2, elementValidators), [123]);
    });

    it('deve retornar strings e inteiros válidos que atendem aos validadores', () => {
        const arr3 = ["abc", 123];
        assert.deepStrictEqual(copyValidArrayElements(arr3, elementValidators), ["abc", 123]);
    });

    // Testes adicionais para validadores existentes
    it('deve retornar um array vazio para um array de strings curtas que não começam com "a"', () => {
        const arr4 = ["ab", "bcd", "xyz"];
        assert.deepStrictEqual(copyValidArrayElements(arr4, elementValidators), []);
    });

    it('deve retornar um array com as strings válidas que começam com "a"', () => {
        const arr5 = ["abobora", "banana", "almondegas"];
        assert.deepStrictEqual(copyValidArrayElements(arr5, elementValidators), ["abobora", "almondegas"]);
    });

    it('deve retornar um array vazio se o array de entrada estiver vazio', () => {
        const arr6 = [];
        assert.deepStrictEqual(copyValidArrayElements(arr6, elementValidators), []);
    });

    // Testes para o segundo conjunto de validadores (elementValidators2)
    it('deve retornar strings que contêm a letra "z" e têm mais de 4 caracteres', () => {
        const arr7 = ["pizza", "almondega", "banana", "zebra"];
        assert.deepStrictEqual(copyValidArrayElements(arr7, elementValidators2), ["pizza", "zebra"]);
    });

    it('deve retornar um array vazio se não houver strings com a letra "z"', () => {
        const arr8 = ["maca", "banana", "pera"];
        assert.deepStrictEqual(copyValidArrayElements(arr8, elementValidators2), []);
    });

    // Testes para o novo validador que verifica números ímpares menores que 100
    it('deve retornar números ímpares válidos menores que 100', () => {
        const arr9 = [99, 100, 75, 44, 33];
        assert.deepStrictEqual(copyValidArrayElements(arr9, elementValidators2), [99, 75, 33]);
    });

    it('deve retornar um array vazio para números que não são ímpares ou são maiores que 100', () => {
        const arr10 = [100, 44, 20, 102];
        assert.deepStrictEqual(copyValidArrayElements(arr10, elementValidators2), []);
    });
});

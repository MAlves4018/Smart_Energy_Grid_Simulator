// test/test-memoize.mjs

import assert from 'node:assert';
import { memoize } from '../51650_T1_E6.mjs';

describe('memoize', () => {

    // Teste para função pura de soma
    it('deve retornar a soma correta e usar o cache para chamadas repetidas', () => {
        function somar(a, b) {
            return a + b;
        }

        const somarMemorizada = memoize(somar);

        // Primeira chamada deve calcular a soma
        assert.strictEqual(somarMemorizada(2, 3), 5);
        assert.strictEqual(somarMemorizada(4, 1), 5);

        // Chamadas subsequentes devem usar o cache
        assert.strictEqual(somarMemorizada(2, 3), 5); // Cache
        assert.strictEqual(somarMemorizada(4, 1), 5); // Cache
    });

    // Teste para função de multiplicação
    it('deve retornar o produto correto e usar o cache para chamadas repetidas', () => {
        function multiplicar(a, b, c) {
            return a * b * c;
        }

        const multiplicarMemorizada = memoize(multiplicar);

        // Primeira chamada deve calcular o produto
        assert.strictEqual(multiplicarMemorizada(2, 3, 4), 24);
        assert.strictEqual(multiplicarMemorizada(1, 3, 4), 12);

        // Chamadas subsequentes devem usar o cache
        assert.strictEqual(multiplicarMemorizada(2, 3, 4), 24); // Cache
        assert.strictEqual(multiplicarMemorizada(1, 3, 4), 12); // Cache
    });

    // Teste para função de subtração
    it('deve retornar a subtração correta e usar o cache para chamadas repetidas', () => {
        function subtrair(a, b) {
            return a - b;
        }

        const subtrairMemorizada = memoize(subtrair);

        // Primeira chamada deve calcular a subtração
        assert.strictEqual(subtrairMemorizada(5, 3), 2);
        assert.strictEqual(subtrairMemorizada(10, 4), 6);

        // Chamadas subsequentes devem usar o cache
        assert.strictEqual(subtrairMemorizada(5, 3), 2); // Cache
        assert.strictEqual(subtrairMemorizada(10, 4), 6); // Cache
    });

    // Teste para calcular quadrados
    it('deve retornar o quadrado correto e usar o cache para chamadas repetidas', () => {
        function quadrado(a) {
            return a * a;
        }

        const quadradoMemorizado = memoize(quadrado);

        // Primeira chamada deve calcular o quadrado
        assert.strictEqual(quadradoMemorizado(3), 9);
        assert.strictEqual(quadradoMemorizado(4), 16);

        // Chamadas subsequentes devem usar o cache
        assert.strictEqual(quadradoMemorizado(3), 9); // Cache
        assert.strictEqual(quadradoMemorizado(4), 16); // Cache
    });

    // Teste para soma de quadrados
    it('deve retornar a soma de quadrados correta e usar o cache para chamadas repetidas', () => {
        function somaQuadrados(a, b) {
            return a * a + b * b;
        }

        const somaQuadradosMemorizada = memoize(somaQuadrados);

        // Primeira chamada deve calcular a soma de quadrados
        assert.strictEqual(somaQuadradosMemorizada(2, 3), 13); // 4 + 9
        assert.strictEqual(somaQuadradosMemorizada(1, 1), 2); // 1 + 1

        // Chamadas subsequentes devem usar o cache
        assert.strictEqual(somaQuadradosMemorizada(2, 3), 13); // Cache
        assert.strictEqual(somaQuadradosMemorizada(1, 1), 2); // Cache
    });

    // Teste para verificação de múltiplos argumentos e cache
    it('deve lidar com funções com diferentes números de argumentos', () => {
        function somar(a, b) {
            return a + b;
        }

        const somarMemorizada = memoize(somar);

        assert.strictEqual(somarMemorizada(2, 3), 5); // Computando
        assert.strictEqual(somarMemorizada(4, 2), 6); // Computando
        assert.strictEqual(somarMemorizada(2, 3), 5); // Cache
        assert.strictEqual(somarMemorizada(4, 2), 6); // Cache

        function multiplicar(a, b, c) {
            return a * b * c;
        }

        const multiplicarMemorizada = memoize(multiplicar);

        assert.strictEqual(multiplicarMemorizada(2, 3, 4), 24); // Computando
        assert.strictEqual(multiplicarMemorizada(1, 3, 4), 12); // Computando
        assert.strictEqual(multiplicarMemorizada(2, 3, 4), 24); // Cache
        assert.strictEqual(multiplicarMemorizada(1, 3, 4), 12); // Cache
    });
});

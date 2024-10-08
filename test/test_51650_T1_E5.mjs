// test/test-checkUsersValid.mjs

import assert from 'node:assert';
import { checkUsersValid } from '../51650_T1_E5.mjs';

describe('checkUsersValid', () => {

    it('deve retornar true quando todos os utilizadores fornecidos são válidos', () => {
        const bonsUtilizadores = [
            { id: 1 },
            { id: 2 },
            { id: 3 }
        ];

        const testeTodosValidos = checkUsersValid(bonsUtilizadores);

        const resultado = testeTodosValidos([
            { id: 1 },
            { id: 2 }
        ]);

        assert.strictEqual(resultado, true);
    });

    it('deve retornar false quando alguns utilizadores fornecidos não são válidos', () => {
        const bonsUtilizadores = [
            { id: 1 },
            { id: 2 },
            { id: 3 }
        ];

        const testeTodosValidos = checkUsersValid(bonsUtilizadores);

        const resultado = testeTodosValidos([
            { id: 1 },
            { id: 4 }
        ]);

        assert.strictEqual(resultado, false);
    });

    it('deve retornar true quando todos os utilizadores coincidem exatamente com os utilizadores válidos', () => {
        const bonsUtilizadores = [
            { id: 1 },
            { id: 2 },
            { id: 3 }
        ];

        const testeTodosValidos = checkUsersValid(bonsUtilizadores);

        const resultado = testeTodosValidos([
            { id: 1 },
            { id: 2 },
            { id: 3 }
        ]);

        assert.strictEqual(resultado, true);
    });

    it('deve retornar false se algum utilizador estiver ausente da lista válida', () => {
        const bonsUtilizadores = [
            { id: 1 },
            { id: 2 },
            { id: 3 }
        ];

        const testeTodosValidos = checkUsersValid(bonsUtilizadores);

        const resultado = testeTodosValidos([
            { id: 1 },
            { id: 2 },
            { id: 3 },
            { id: 4 } // Este id não é válido
        ]);

        assert.strictEqual(resultado, false);
    });

    it('deve retornar true para uma lista fornecida vazia', () => {
        const bonsUtilizadores = [
            { id: 1 },
            { id: 2 },
            { id: 3 }
        ];

        const testeTodosValidos = checkUsersValid(bonsUtilizadores);

        const resultado = testeTodosValidos([]);

        assert.strictEqual(resultado, true);
    });

    // Teste adicional: deve retornar false se a lista fornecida contiver apenas utilizadores inválidos
    it('deve retornar false se a lista fornecida contiver apenas utilizadores inválidos', () => {
        const bonsUtilizadores = [
            { id: 1 },
            { id: 2 },
            { id: 3 }
        ];

        const testeTodosValidos = checkUsersValid(bonsUtilizadores);

        const resultado = testeTodosValidos([
            { id: 4 },
            { id: 5 }
        ]);

        assert.strictEqual(resultado, false);
    });

    // Teste adicional: deve retornar true se a lista fornecida contiver utilizadores válidos em uma ordem diferente
    it('deve retornar true se a lista fornecida contiver utilizadores válidos em uma ordem diferente', () => {
        const bonsUtilizadores = [
            { id: 1 },
            { id: 2 },
            { id: 3 }
        ];

        const testeTodosValidos = checkUsersValid(bonsUtilizadores);

        const resultado = testeTodosValidos([
            { id: 3 },
            { id: 1 },
            { id: 2 }
        ]);

        assert.strictEqual(resultado, true);
    });
});

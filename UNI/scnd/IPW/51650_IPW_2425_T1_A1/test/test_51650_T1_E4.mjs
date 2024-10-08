// test/test-groupBy.mjs

import assert from 'node:assert';
import '../51650_T1_E4.mjs'; // Importa a função que adiciona groupBy ao Array.prototype

describe('Array.prototype.groupBy', () => {
  
  it('deve agrupar números em categorias par e ímpar', () => {
    const numeros = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
    const resultado = numeros.groupBy(n => (n % 2 === 0 ? 'par' : 'impar'));
    
    assert.deepStrictEqual(resultado, {
      impar: [1, 3, 5, 7, 9],
      par: [2, 4, 6, 8, 10]
    });
  });

  it('deve agrupar pessoas pela idade', () => {
    const pessoas = [
      { nome: "Alice", idade: 30 },
      { nome: "Bob", idade: 30 },
      { nome: "Charlie", idade: 25 },
      { nome: "David", idade: 35 }
    ];

    const resultado = pessoas.groupBy(pessoa => pessoa.idade);

    assert.deepStrictEqual(resultado, {
      30: [
        { nome: "Alice", idade: 30 },
        { nome: "Bob", idade: 30 }
      ],
      25: [
        { nome: "Charlie", idade: 25 }
      ],
      35: [
        { nome: "David", idade: 35 }
      ]
    });
  });

  it('deve retornar um objeto vazio para um array vazio', () => {
    const arrayVazio = [];
    const resultado = arrayVazio.groupBy(() => 'chave');
    
    assert.deepStrictEqual(resultado, {});
  });

  it('deve agrupar elementos pelo seu tipo', () => {
    const arrayMisturado = [1, 'maca', 2, 'banana', true, false];
    const resultado = arrayMisturado.groupBy(item => typeof item);
    
    assert.deepStrictEqual(resultado, {
      number: [1, 2],
      string: ['maca', 'banana'],
      boolean: [true, false]
    });
  });

  // Teste adicional: Agrupar strings por comprimento
  it('deve agrupar strings pelo seu comprimento', () => {
    const palavras = ['uma', 'maca', 'banana', 'laranja', 'kiwi'];
    const resultado = palavras.groupBy(palavra => palavra.length);
    
    assert.deepStrictEqual(resultado, {
      3: ['uma'],
      4: ['maca','kiwi'],
      6: ['banana'],
      7: ['laranja']
    });
  });

  // Teste adicional: Agrupar objetos por propriedade
  it('deve agrupar objetos por uma propriedade', () => {
    const produtos = [
      { nome: 'Produto A', categoria: 'Eletronicos' },
      { nome: 'Produto B', categoria: 'Eletronicos' },
      { nome: 'Produto C', categoria: 'Alimentos' },
      { nome: 'Produto D', categoria: 'Roupas' }
    ];

    const resultado = produtos.groupBy(produto => produto.categoria);
    
    assert.deepStrictEqual(resultado, {
      Eletronicos: [
        { nome: 'Produto A', categoria: 'Eletronicos' },
        { nome: 'Produto B', categoria: 'Eletronicos' }
      ],
      Alimentos: [
        { nome: 'Produto C', categoria: 'Alimentos' }
      ],
      Roupas: [
        { nome: 'Produto D', categoria: 'Roupas' }
      ]
    });
  });
});

export function memoize(func) {
    // Cache que armazena objetos com operandos e resultados
    const cache = [];

    return function(...args) {
        // Itera sobre o cache para encontrar se já existe um resultado para os argumentos fornecidos
        for (const entry of cache) {
            // Verifica se todos os operandos correspondem
            if (args.length === entry.args.length && args.every((arg, index) => arg === entry.args[index])) {
                //Mensagem comentada para facilitar leitura das respostas dos testes
                //console.log('Cached result:', entry.result);
                return entry.result;
            }
        }

        // Se não encontrar, calcula o resultado
        //Mensagem comentada para facilitar leitura das respostas dos testes
        //console.log('Computing...');
        const result = func(...args);

        
        // Armazena o resultado e os operandos no cache
        cache.push({ args, result });

        return result;
    };
}

/*Implementation 1
// Estrutura para armazenar a operação
class Operation {
    constructor(op1, op2,op3, result) {
        this.op1 = op1;
        this.op2 = op2;
        this.op3 = op3;
        this.result = result;
    }
    //usar as Rest Parameters
    // Método para comparar se os operandos de uma nova operação são iguais aos da operação armazenada
    isSameOperation(op1, op2,op3) {
        return this.op1 === op1 && this.op2 === op2 && this.op3 === op3;
    }
}

// Função memoize, agora utilizando a estrutura Operation
export function memoize(func) {
    // Cache agora armazena operações
    const cache = [];

    return function(op1, op2,op3) {
        // Verifica se a operação com os operandos já existe no cache
        for (let operation of cache) {
            if (operation.isSameOperation(op1, op2,op3)) {
                console.log('Cached result:', operation.result);
                return operation.result;
            }
        }

        // Se não encontrar, calcula o resultado

        //Mensagem comentada para facilitar leitura das respostas dos testes
        //console.log('Computing...');
        const result = func(op1, op2,op3);

        // Armazena a nova operação no cache
        cache.push(new Operation(op1, op2, result));

        return result;
    };
}*/

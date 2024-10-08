


 export function groupByy(transformer) {
    //Usar o reduce para combinar os elementos do array 
    //de acordo com a função de combinação transformer 
    //(Robots in disguise)
    return this.reduce((grouped, element) => {
      //Aplica a função transformer para receber a chave
      const key = transformer(element);
  
      //Verificamos se a chave já existe ou não
      //Existindo adicionamos, se não temos de criar um grupo 
      if (grouped[key]!= undefined) {//grouped[key] retorna o valor associado a Key no grupo 
        grouped[key].push(element);//Função comum ao stack que adiciona um elemento no fim de um array
      } else {
        grouped[key] = [element];//Adiciona ao grupo um arraz com o elemento
      }
      return grouped;
    }, {}); // Objeto inicial vazio {}
  };

  Array.prototype.groupBy= groupByy
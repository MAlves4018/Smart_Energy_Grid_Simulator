
  
export function validateArrayElements(arr, elementValidator){
    return arr.every(element => {
        return elementValidator.validators.every(validators=>validators(element));
        //"validators" é por causa da definição dos (.)Validator mas se um deles for !=validators ele dá mal.
        //é suposto usar elementValidator.validators.every?
    });
  }

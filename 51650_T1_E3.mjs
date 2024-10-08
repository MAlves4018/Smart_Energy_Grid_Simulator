import { copyValidArrayElements } from './51650_T1_E2.mjs';


export function arrayCopyValidArrayElements(elementValidators) {
  return copyValidArrayElements(this, elementValidators); 
}

Array.prototype.copyValidArrayElements = arrayCopyValidArrayElements;

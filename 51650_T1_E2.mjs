import { validateArrayElements } from './51650_T1_E1.mjs';


export function copyValidArrayElements(arr, elementValidators) {
    return arr.filter(element => 
        elementValidators.some(validatorGroup => 
            validateArrayElements([element], validatorGroup)
        )
    );
}

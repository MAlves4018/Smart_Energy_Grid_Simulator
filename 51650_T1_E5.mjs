

export function checkUsersValid(goodUsers2) {
    //Entre funções e funçõeszinhas retorna true sse todos os elementos da lista existem na lista original
    return function(suppliedUsers) {
        //(ler o debaixo 1o)
        return suppliedUsers.every(suppliedUser => {
            //Ver se o goodUser2 individual coresponde a pelo menos 1 de goodUsers
            return goodUsers2.some(goodUser => goodUser.id === suppliedUser.id);
        });
        //Ver se todos os goodUser2 pertencem a gooUsers
    };
}


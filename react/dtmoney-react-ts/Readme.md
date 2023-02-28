# Projeto básico para consultar futuramente.

## criado com template typescript no create-react-app:
npx create-react-app dt-money --template typescript

## instalado styled-components:
npm i styled-components

## instalado tipagem TS para styled-components:
npm i @types/styled-components -D
Também realizada edição no package.json para depêndencias de tipagem (@types) e typescript para devDependencies.

## Criado estilos globais com styled components
Arquivo ./src/styles/global.ts
Dentro desse arquivo definir todo estilo global da aplicação, reset css, fontes, variáveis, etc
Depois chamar esse componente no App.tsx

## Definido fonte personalizada
Linkar as referências do google fonts dentro do index.html (./public/).

## Definido favicon
Colocar o favicon na public e linkar no index.html

## Definido tamanho de fontes com acessibilidade
Colocar o tamanho em porcentagem dentro da tag html no css, com isso garantimos que quando utilizarmos o rem como unidade de medida ele seguirá sempre o tamanho proposto.
Ver mais no global.ts

--

# Criando front-end sem back-end
Utilizaremos uma API fictícia (fake API) para ambiente de desenvolvimento e testes, assim facilitando a criação do API antes de realmente termos uma API back-end. Técnica muito utilizada em desenvolvimento para garantir o bom funcionando da aplicação.
Ferramentas comuns:
1- Json Server - Não exeuta junto da aplicação.
2- MirageJs - API Fake dentro do front-end - 
3- MSW - Tem menos features que o mirageJs

## Configuração do mirageJs
npm i miragejs

Importar no index.tsx o createServer do MirageJs
`import { createServer } from 'miragejs';`
E depois inicializar o servidor e definir as rotas:
```
createServer({
  routes() {
    this.namespace = 'api';

    this.get('/transactions', () => {
      return [
        {
          id: 1,
          title: 'Transaction 1',
          amount: 400,
          type: 'deposit',
          category: 'Food',
          createdAt: new Date()
        }
      ]
    })
  }
});
```

# Cliente HTTP - Axios
Axios facilita as rotas e também o tratamento das respostas.
Permite interceptações nas requests e responses.
`npm i axios`

Criar um arquivo ./src/services/api.ts e colocar toda configuração necessária da API. Ver no arquivo para mais detalhes.
A chamada da api é bem mais simples que o fetch, bastando dizer o final da rota e não precisando converter em json.
Exemplo:
```
api.get('transactions')
      .then(response => console.log(response.data))
```

# Modais - React Modal
Traz funcionalidades prontas para modal, como ESC fechar um modal, clicar no fundo e fechar, acessibilidade, etc.
https://github.com/reactjs/react-modal
`npm i react-modal && npm i @types/react-modal -D`


## Polished - Pacote com helpers para modificar cores
`npm i polished`

## Aulas super importantes sobre botões, cores variáveis, etc: Cápitulo2, Aula 04 partes 06, 07

## INTL - Ferramente do navegador para formatar datas, moedas, etc. Conforme a timezone
Exemplo de moeda:
```
{new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL'
}).format(transaction.amount)}
```

# Contexto
Compartilhamento de estado entre vários componentes da aplicação, independente de onde estejam.

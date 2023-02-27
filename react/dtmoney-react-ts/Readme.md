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

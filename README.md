# Notas

Notas é uma agenda em formato Kanban para uma equipe. A ideia é reunir lembretes pessoais e atividades compartilhadas, como reuniões, no mesmo painel. Cada pessoa vê suas próprias notas privadas e as notas da equipe.

## Primeira versão

O aplicativo web vai rodar localmente e terá uma equipe por instalação. Cada conta cadastrada faz parte dessa equipe. Na demonstração, dois perfis do navegador podem usar contas diferentes na mesma instalação.

- Criar uma conta com nome, e-mail único e senha. Entrar com e-mail e senha e poder sair da conta.
- Criar uma nota com título, descrição opcional e visibilidade **Privada** ou **Equipe**. A opção inicial será **Privada**.
- Ver as notas nas colunas **A fazer**, **Em andamento** e **Concluída**. Novos cartões começam em **A fazer** e indicam se a nota é privada ou da equipe.
- Editar as próprias notas e mover seus cartões entre colunas. Os demais membros podem consultar as notas da equipe.
- Adicionar um lembrete opcional com data e hora. Quando o horário chegar, o painel sinaliza o lembrete enquanto a página estiver aberta. O lembrete segue a visibilidade da nota.

### Exemplos

Ana cria uma nota privada chamada “Revisar meu roteiro” para terça-feira às 9h. Ela é a única pessoa que consegue abrir a nota, inclusive quando alguém tenta acessá-la pelo endereço direto.

Ana cria uma nota de equipe chamada “Reunião de planejamento” para terça-feira às 14h. Bruno vê a mesma nota e o mesmo lembrete no painel dele. Ana pode editar a nota e movê-la para **Concluída** depois da reunião.

### Para versões futuras

- Alarme sonoro opcional e notificações quando o painel estiver fechado.

## Decisões técnicas

O ponto de partida será .NET 10 com ASP.NET Core e SQLite. O ASP.NET Core atende o cadastro e o painel no navegador. O SQLite permite guardar os dados localmente em um arquivo, sem configurar um servidor de banco de dados.

A Clean Architecture entra aos poucos, conforme cada camada ganha uma responsabilidade concreta.

- **Domínio** representa a nota e suas regras, como a diferença entre uma nota privada e uma nota da equipe.
- **Aplicação** executa casos de uso, como listar as notas que a pessoa autenticada pode ver.
- **Infraestrutura** grava e recupera as notas no SQLite.
- **Interface web** recebe o pedido do navegador e exibe o painel com os cartões nas colunas.

Os testes automatizados serão escritos com MSTest. O histórico Git terá commits pequenos e descritivos em português. Com os primeiros arquivos de código, o `.editorconfig` vai padronizar a formatação e o GitHub Actions vai compilar a solução e rodar os testes. Quando houver publicação no GitHub, o repositório será privado.

## Primeiro passo de implementação

Construir o fluxo de nota privada. Ana e Bruno criam contas. Ana cadastra uma nota privada e a vê na coluna **A fazer**. Bruno entra na conta dele e o servidor impede que ele leia a nota, mesmo com o endereço direto. Esse será o primeiro cenário de teste para a regra de visibilidade. Com esse fluxo funcionando, a próxima entrega será exibir uma nota de equipe para as duas contas.

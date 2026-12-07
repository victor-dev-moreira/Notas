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

Os testes automatizados usam MSTest. O histórico Git usa commits pequenos e descritivos em português. O `.editorconfig` padroniza a formatação, e o GitHub Actions compila a solução e roda os testes.

## O que já funciona

Cadastro com nome, e-mail e senha, entrada e saída da conta, criação de notas privadas e consulta de cartões na coluna **A fazer**. Nesta etapa local, o cadastro libera o acesso assim que a conta é criada. A próxima entrega será exibir uma nota de equipe para duas contas.

## Como rodar no Windows

Na pasta do projeto, com o SDK do .NET 10 instalado:

```powershell
dotnet run --project src/Notas.Web
```

Abra [o painel local](http://localhost:5180), crie uma conta de teste e salve uma nota privada. O SQLite cria o arquivo `src/Notas.Web/notas.db` na primeira execução. O arquivo e os dados das contas ficam no computador que roda a aplicação. A migração inicial prepara o banco automaticamente.

Para conferir a privacidade junto com o cadastro:

1. No primeiro perfil do navegador, crie uma conta de teste como Ana e salve uma nota privada.
2. Copie o endereço da nota. Em outro perfil, cadastre Bruno e abra o painel. A nota de Ana fica fora da lista.
3. Cole o endereço copiado com a sessão de Bruno. A página retorna **404**, pois a busca usa o código da nota junto com o código da conta conectada.

Para repetir a verificação automatizada:

```powershell
dotnet test Notas.slnx
```

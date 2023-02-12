using bytebank_ADM.Funcionarios;
using bytebank_ADM.Utilitario;

Funcionario funcionario1 = new Funcionario();

funcionario1.Nome = "Iuri Dias";
funcionario1.Cpf = "255566987";
funcionario1.Salario = 2400.00;

Console.WriteLine($"Nome: {funcionario1.Nome} | Cpf: {funcionario1.Cpf} | Salario: {funcionario1.Salario}");
Console.WriteLine($"Bonificação: {funcionario1.GetBonificacao()}");

Diretor diretor = new Diretor();

diretor.Nome = "Nathalia Dias";
diretor.Cpf = "66889778";
diretor.Salario = 5000;

Console.WriteLine($"Nome: {diretor.Nome} | Cpf: {diretor.Cpf} | Salario: {diretor.Salario}");
Console.WriteLine($"Bonificação: {diretor.GetBonificacao()}");

GerenciadorDeBonificacao gerenciador = new GerenciadorDeBonificacao();
gerenciador.Registrar(funcionario1);
gerenciador.Registrar(diretor);

Console.WriteLine($"Total de bonificações: {gerenciador.TotalDeBonificacao}");


using Exercicios;
//  Exercicio 1  //

Aluno aluno = new Aluno();

aluno.Nome = "Diogo";
aluno.Idade = 21;
aluno.Nota = 9.5;

aluno.Apresentar();

Professor professor = new Professor();

professor.Nome = "Flexa";
professor.Idade = 30;
professor.Salario = 2500;

professor.Apresentar();

Diretor diretor = new Diretor();

diretor.Nome = "Elvis";
diretor.Idade = 50;
diretor.Salario = 12000;

diretor.Apresentar();

//  Exercicio 2  //
Gerente gerente = new Gerente();
gerente.Nome = "Arthur";
gerente.Salario = 10000;

Desenvolvedor desenvolvedor = new Desenvolvedor();
desenvolvedor.Nome = "Sanches";
desenvolvedor.Salario = 1000;

Estagiario estagiario = new Estagiario();
estagiario.Nome = "Carlos";
estagiario.Salario = 100;


List<Funcionario> ListaFuncionario = new  List<Funcionario>();

ListaFuncionario.Add(gerente);
ListaFuncionario.Add(desenvolvedor);
ListaFuncionario.Add(estagiario);

foreach (var funcionario in ListaFuncionario)
{
    funcionario.Apresentar();
}

//  Exercicio 3  // 

ContaPoupanca ContaP = new ContaPoupanca();

ContaP.Depositar(1000);
ContaP.Rendimento();
ContaP.Sacar(100);

ContaCorrente ContaC = new ContaCorrente();

ContaC.Depositar(1000);
ContaC.Sacar(100);

//  Exercicio 4  //

Guerreiro guerreiro = new Guerreiro();

guerreiro.Nome = "Jose";
guerreiro.vida = 100;
guerreiro.Ataque = 10;
guerreiro.Arma = "Espada";

Mago mago = new Mago();

mago.Nome = "Messias";
mago.vida = 100;
mago.Ataque = 15;
mago.Mana = 50;

Arqueiro arqueiro = new Arqueiro();

arqueiro.Nome = "Robin Wood";
arqueiro.vida = 100;
arqueiro.Ataque = 7;
arqueiro.QuantidadeFlexa = 30;

//  Exercicio 5  // 

PedidoNormal pedidoN = new PedidoNormal();
pedidoN.Valor = 100;
pedidoN.CalcularEntrega();

PedidoExpresso pedidoE = new PedidoExpresso();
pedidoE.Valor = 100;
pedidoE.CalcularEntrega();

PedidoInternacional pedidoI = new PedidoInternacional();
pedidoI.Valor = 100;
pedidoI.CalcularEntrega();
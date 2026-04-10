using System;
using trabalhoJoao;

var conta = new Conta();
conta.NomeConta = "Conta Teste";
conta.NumeroConta = 1000;
conta.Agencia = 001;
conta.Saldo = 1000m;

conta.Titular = new Titular()
{
    Cpf = "12312312301",
    Rg = "121231230",
    Endereço = "Rua Zero",
    Nome = "João",
};

Console.WriteLine($"o saldo atual é:{conta.VerSaldo()}");
conta.Depositar(150m);
Console.WriteLine($"o saldo atual, após o deposito é: {conta.VerSaldo()}");
conta.Sacar(900m);
Console.WriteLine($"o saldo atual, após o deposito é: {conta.VerSaldo()}");
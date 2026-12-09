using System;
using Bank.Core;
using Bank.Data;
using Bank.Services;
namespace Bank.Demo { class Program { static void Main() { var repo = new AccountRepository(); repo.Add(new Account { Number = "DEMO-001", Customer = "Synthetic Customer A", Balance = 1000m }); repo.Add(new Account { Number = "DEMO-002", Customer = "Synthetic Customer B", Balance = 500m }); var service = new TransactionService(repo); service.Deposit("DEMO-001", 200m); service.Withdraw("DEMO-001", 50m); service.Transfer("DEMO-001", "DEMO-002", 100m); if (repo.Get("DEMO-001").Balance != 1050m || repo.Get("DEMO-002").Balance != 600m) throw new Exception("Balance test failed"); foreach (Transaction t in service.History()) System.Console.WriteLine("{0} {1} {2}", t.AccountNumber, t.Kind, t.Amount); System.Console.WriteLine("PASS: synthetic balance checks"); } } }

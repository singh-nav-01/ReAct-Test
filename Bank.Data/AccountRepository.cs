using System.Collections.Generic;
using Bank.Core;
namespace Bank.Data { public class AccountRepository { private readonly Dictionary<string, Account> accounts = new Dictionary<string, Account>(); public void Add(Account account) { accounts.Add(account.Number, account); } public Account Get(string number) { return accounts[number]; } } }

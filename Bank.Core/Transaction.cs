using System;
namespace Bank.Core { public class Transaction { public string Reference { get; set; } public string AccountNumber { get; set; } public decimal Amount { get; set; } public string Kind { get; set; } public DateTime Timestamp { get; set; } } }

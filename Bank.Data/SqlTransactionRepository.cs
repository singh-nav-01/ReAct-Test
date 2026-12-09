using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Bank.Core;
namespace Bank.Data { public class SqlTransactionRepository { public void Save(Transaction t) { using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["Bank"].ConnectionString)) using (var command = new SqlCommand("INSERT INTO Transactions (Reference, AccountNumber, Amount, Kind, CreatedUtc) VALUES (@ref,@account,@amount,@kind,@date)", connection)) { command.Parameters.AddWithValue("@ref", t.Reference); command.Parameters.AddWithValue("@account", t.AccountNumber); command.Parameters.AddWithValue("@amount", t.Amount); command.Parameters.AddWithValue("@kind", t.Kind); command.Parameters.AddWithValue("@date", t.Timestamp); connection.Open(); command.ExecuteNonQuery(); } } } }

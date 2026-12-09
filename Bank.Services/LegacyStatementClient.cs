using System.Net;
namespace Bank.Services { public class LegacyStatementClient { public string Download(string url) { using (var client = new WebClient()) { return client.DownloadString(url); } } } }

using System.Runtime.Remoting.Messaging;
namespace Bank.Services { public static class AuditContext { public static void Set(string reference) { CallContext.LogicalSetData("Reference", reference); } public static string Get() { return CallContext.LogicalGetData("Reference") as string; } } }

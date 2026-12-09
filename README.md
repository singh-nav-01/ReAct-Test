# Synthetic Bank Transactions modernization benchmark

.NET Framework 4.0; four legacy MSBuild projects. This reduced benchmark contains 784 synthetic policy classes across 16 banking domains, with 100 rules per class. The policies are compiled into the services assembly but are not wired into the console transaction workflow. The console demonstrates in-memory transactions. No real customer data or binary padding.

Build using Windows MSBuild with the .NET Framework 4.0 targeting pack. Compilation has not been tested. Policy sources use a recursive MSBuild Compile wildcard to keep the project file small. Run the console for balance checks. Measure token usage on a subset before running the full modernization.

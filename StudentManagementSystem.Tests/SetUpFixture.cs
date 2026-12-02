using StudentManagementSystem.Tests.Helpers;

namespace StudentManagementSystem.Tests;

[SetUpFixture]
public sealed class GlobalSetup
{
    [OneTimeSetUp] public void StartReport() => ReportManager.Start();
    [OneTimeTearDown] public void FlushReport() => ReportManager.Flush();
}

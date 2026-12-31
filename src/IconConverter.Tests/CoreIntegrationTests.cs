using System.Reflection;

namespace IconConverter.Tests;

public class CoreIntegrationTests
{
    [Test]
    public void CoreLoadsWithoutDirectWindowsFormsReferences()
    {
        var core = Assembly.Load("IconConverter.Core");
        var references = core.GetReferencedAssemblies().Select(reference => reference.Name);

        Assert.That(references, Does.Not.Contain("System.Windows.Forms"));
    }
}

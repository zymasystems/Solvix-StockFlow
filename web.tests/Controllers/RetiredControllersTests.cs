using System.Reflection;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Solvix.Web.Connected;
using Solvix.Web.Controllers;

namespace Solvix.Web.Tests.Controllers;

public sealed class RetiredControllersTests
{
    [Fact]
    public void SettingsControllerRemainsAvailableForMvcRouting()
    {
        var feature = new ControllerFeature();
        feature.Controllers.Add(typeof(SettingsController).GetTypeInfo());

        new RetiredControllers().PopulateFeature(Array.Empty<ApplicationPart>(), feature);

        Assert.Contains(feature.Controllers, controller => controller.AsType() == typeof(SettingsController));
    }
}

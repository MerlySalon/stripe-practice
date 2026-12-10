using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;

namespace Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;

/// <summary>
///     Route convention that replaces [controller] with the kebab-case controller name.
/// </summary>
/// <remarks>Merly Salon Puerta</remarks>
public class KebabCaseRouteNamingConvention : IControllerModelConvention
{
    /// <summary>Applies the convention to a controller.</summary>
    /// <param name="controller">The controller model.</param>
    public void Apply(ControllerModel controller)
    {
        foreach (var selector in controller.Selectors)
            selector.AttributeRouteModel = ReplaceControllerTemplate(selector, controller.ControllerName);

        foreach (var selector in controller.Actions.SelectMany(a => a.Selectors))
            selector.AttributeRouteModel = ReplaceControllerTemplate(selector, controller.ControllerName);
    }

    private static AttributeRouteModel? ReplaceControllerTemplate(SelectorModel selector, string name)
    {
        return selector.AttributeRouteModel != null
            ? new AttributeRouteModel
            {
                Template = selector.AttributeRouteModel.Template?.Replace("[controller]", name.ToKebabCase())
            }
            : null;
    }
}
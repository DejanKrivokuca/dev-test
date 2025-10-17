using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Server.Services;

/// <summary>
/// Factory interface for creating appropriate fake data generator service based on environment/localization.
/// </summary>
public interface IFakeDataGeneratorServiceFactory
{
    /// <summary>
    /// Gets the appropriate fake data generator service based on the specified environment.
    /// </summary>
    /// <param name="environment">The MOTB environment that determines which service implementation to use.</param>
    /// <returns>
    /// An instance of IOpenAIFakeDataGeneratorService:
    /// - MOTBEnvironment.Motb returns English/US localized service
    /// - MOTBEnvironment.BracketTeam returns Serbian (latinica) localized service
    /// </returns>
    IOpenAIFakeDataGeneratorService GetService(CustomComponentBase.MOTBEnvironment environment);
}

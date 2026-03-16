using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.Extensions.DependencyInjection;

namespace Ignyte.MOTB.Blazor.Server.Services;

/// <summary>
/// Factory implementation for creating appropriate fake data generator service based on environment/localization.
/// Uses MOTBEnvironment enum to select between English (US) and Serbian (latinica) localized services.
/// </summary>
public sealed class FakeDataGeneratorServiceFactory : IFakeDataGeneratorServiceFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<FakeDataGeneratorServiceFactory> _logger;

    public FakeDataGeneratorServiceFactory(IServiceProvider serviceProvider, ILogger<FakeDataGeneratorServiceFactory> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    /// <summary>
    /// Gets the appropriate fake data generator service based on the specified environment.
    /// </summary>
    /// <param name="environment">The MOTB environment that determines which service implementation to use.</param>
    /// <returns>
    /// An instance of IOpenAIFakeDataGeneratorService:
    /// - MOTBEnvironment.Motb returns OpenAIFakeDataGeneratorService (English/US localized)
    /// - MOTBEnvironment.BracketTeam returns OpenAISerbianFakeDataGeneratorService (Serbian latinica localized)
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an unsupported environment value is provided.</exception>
    public IOpenAIFakeDataGeneratorService GetService(CustomComponentBase.MOTBEnvironment environment)
    {
        _logger.LogInformation("[FakeDataGeneratorFactory] Resolving service for environment: {Environment}", environment);

        try
        {
            IOpenAIFakeDataGeneratorService service = environment switch
            {
                CustomComponentBase.MOTBEnvironment.Motb =>
                    _serviceProvider.GetRequiredService<OpenAIFakeDataGeneratorLiteService>(),

                CustomComponentBase.MOTBEnvironment.BracketTeam =>
                    _serviceProvider.GetRequiredService<OpenAISerbianFakeDataGeneratorLiteService>(),

                _ => throw new ArgumentOutOfRangeException(
                    nameof(environment),
                    environment,
                    $"Unsupported environment: {environment}. Supported values are Motb (English/US) and BracketTeam (Serbian latinica).")
            };

            _logger.LogInformation("[FakeDataGeneratorFactory] Resolved service: {ServiceType} for environment: {Environment}",
                service.GetType().Name, environment);

            return service;
        }
        catch (Exception ex) when (ex is not ArgumentOutOfRangeException)
        {
            _logger.LogError(ex, "[FakeDataGeneratorFactory] Failed to resolve service for environment: {Environment}", environment);
            throw;
        }
    }
}

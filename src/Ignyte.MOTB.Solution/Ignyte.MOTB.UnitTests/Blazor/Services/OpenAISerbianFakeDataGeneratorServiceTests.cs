using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Ignyte.MOTB.Blazor.Server.Configuration;
using Ignyte.MOTB.Blazor.Server.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NUnit.Framework;

namespace Ignyte.MOTB.UnitTests.Blazor.Services;

/// <summary>
/// Unit tests for OpenAISerbianFakeDataGeneratorService (Serbian Latin localization).
/// Tests focus on non-FakeUser methods due to CSLA ApplicationContext requirements.
/// </summary>
[TestFixture]
public class OpenAISerbianFakeDataGeneratorServiceTests
{
    [Test]
    public async Task TryGenerateGroupNamesAsync_ShouldReturnNullResults_WhenServiceDisabled()
    {
        var handler = new StubHandler();
        var client = new HttpClient(handler);
        var settings = new OpenAiSettings
        {
            Enabled = false,
            ApiKey = string.Empty
        };

        var service = new OpenAISerbianFakeDataGeneratorFullService(
            client,
            Options.Create(settings),
            NullLogger<OpenAISerbianFakeDataGeneratorFullService>.Instance);

        var request = new GroupNameRequest(
            TournamentName: "Test Tournament",
            IsFantasy: true,
            GroupSize: 10,
            Region: "Belgrade",
            NotableTeams: new[] { "Red Star", "Partisan" });

        var result = await service.TryGenerateGroupNamesAsync(new[] { request });

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0], Is.Null);
        Assert.That(handler.RequestCount, Is.EqualTo(0));
    }

    [Test]
    public async Task TryGenerateEntryInfosAsync_ShouldRespectBatchSize()
    {
        var responses = new Queue<HttpResponseMessage>();
        responses.Enqueue(CreateEntryInfoBatchResponse(new[]
        {
            CreateEntryInfoPayload("Victory Squad", "Domination at the tournament"),
            CreateEntryInfoPayload("Champions United", "United we stand")
        }));
        responses.Enqueue(CreateEntryInfoBatchResponse(new[]
        {
            CreateEntryInfoPayload("Elite Forces", "Elite performance guaranteed")
        }));

        var handler = new StubHandler(responses);
        var client = new HttpClient(handler);
        var settings = new OpenAiSettings
        {
            Enabled = true,
            ApiKey = "test-key",
            EntryInfoBatchSize = 2
        };

        var service = new OpenAISerbianFakeDataGeneratorFullService(
            client,
            Options.Create(settings),
            NullLogger<OpenAISerbianFakeDataGeneratorFullService>.Instance);

        var requests = new[]
        {
            new EntryInfoRequest("Fantasy", "Mark Petrovic", "Group A", "Tournament", new[] { "Team1" }, "Sports enthusiast"),
            new EntryInfoRequest("Fantasy", "Anna Jovanovic", "Group A", "Tournament", new[] { "Team2" }, "Basketball fan"),
            new EntryInfoRequest("Fantasy", "Nick Nikolic", "Group B", "Tournament", new[] { "Team3" }, "Competitive player")
        };

        var result = await service.TryGenerateEntryInfosAsync(requests);

        Assert.That(result, Has.Count.EqualTo(3));
        Assert.That(result[0]?.Name, Is.EqualTo("Victory Squad"));
        Assert.That(result[1]?.Name, Is.EqualTo("Champions United"));
        Assert.That(result[2]?.Name, Is.EqualTo("Elite Forces"));
        Assert.That(handler.RequestCount, Is.EqualTo(2));
    }

    [Test]
    public void ResetTokenUsage_ShouldResetToZero()
    {
        var handler = new StubHandler();
        var client = new HttpClient(handler);
        var settings = new OpenAiSettings
        {
            Enabled = false,
            ApiKey = string.Empty
        };

        var service = new OpenAISerbianFakeDataGeneratorFullService(
            client,
            Options.Create(settings),
            NullLogger<OpenAISerbianFakeDataGeneratorFullService>.Instance);

        service.ResetTokenUsage();

        var tokenUsage = service.TotalTokenUsage;
        Assert.That(tokenUsage.PromptTokens, Is.EqualTo(0));
        Assert.That(tokenUsage.CompletionTokens, Is.EqualTo(0));
        Assert.That(tokenUsage.CachedTokens, Is.EqualTo(0));
    }

    /// <summary>
    /// Creates an HTTP response containing entry info batch results.
    /// </summary>
    private static HttpResponseMessage CreateEntryInfoBatchResponse(IEnumerable<object> items)
    {
        var batchObject = new { items };
        var payload = JsonSerializer.Serialize(batchObject, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        var root = new
        {
            choices = new[]
            {
                new
                {
                    message = new
                    {
                        content = payload
                    }
                }
            }
        };

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(JsonSerializer.Serialize(root), Encoding.UTF8, "application/json")
        };
    }

    /// <summary>
    /// Creates an entry info payload for testing.
    /// </summary>
    private static object CreateEntryInfoPayload(string name, string narrative)
    {
        return new
        {
            name,
            narrative
        };
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly Queue<HttpResponseMessage> _responses;

        public int RequestCount { get; private set; }

        public StubHandler()
        {
            _responses = new Queue<HttpResponseMessage>();
        }

        public StubHandler(IEnumerable<HttpResponseMessage> responses)
        {
            _responses = new Queue<HttpResponseMessage>(responses);
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestCount++;
            if (_responses.Count > 0)
            {
                return Task.FromResult(_responses.Dequeue());
            }

            var fallback = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{ \"choices\": [] }")
            };
            return Task.FromResult(fallback);
        }
    }
}

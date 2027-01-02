using DailySpeak.Infra.Data.Seeding;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace DailySpeak.Application.Tests.Integration;

[Collection("IntegrationTests")]
public class SpeakingHubContractTests
{
    private readonly DailySpeakWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public SpeakingHubContractTests(DailySpeakWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task DoubleSeeding_ShouldBeIdempotent()
    {
        await _factory.VerifyIdempotentDoubleSeedingAsync();

        var resp = await _client.GetAsync("/api/speaking/topics?targetLang=en&nativeLang=vi&track=Lessons");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);

        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        var topics = doc.RootElement.GetProperty("data");
        Assert.Equal(2, topics.GetArrayLength());
    }

    [Fact]
    public async Task PublicEndpoints_ShouldReturnSeededTopicsAndLessons_And404ForUnknownSlug()
    {
        var listResp = await _client.GetAsync("/api/speaking/topics?targetLang=en&nativeLang=vi&track=Lessons");
        Assert.Equal(HttpStatusCode.OK, listResp.StatusCode);

        using var listDoc = JsonDocument.Parse(await listResp.Content.ReadAsStringAsync());
        var topics = listDoc.RootElement.GetProperty("data");
        Assert.Equal(2, topics.GetArrayLength());
        Assert.Equal("daily-conversations", topics[0].GetProperty("slug").GetString());
        Assert.Equal("Lessons", topics[0].GetProperty("track").GetString());
        Assert.Equal(6, topics[0].GetProperty("totalLessons").GetInt32());

        var detailResp = await _client.GetAsync("/api/speaking/topics/daily-conversations");
        Assert.Equal(HttpStatusCode.OK, detailResp.StatusCode);

        using var detailDoc = JsonDocument.Parse(await detailResp.Content.ReadAsStringAsync());
        var detailData = detailDoc.RootElement.GetProperty("data");
        Assert.Equal("daily-conversations", detailData.GetProperty("topic").GetProperty("slug").GetString());
        Assert.Equal(6, detailData.GetProperty("lessons").GetArrayLength());

        var notFoundResp = await _client.GetAsync("/api/speaking/topics/does-not-exist");
        Assert.Equal(HttpStatusCode.NotFound, notFoundResp.StatusCode);
        using var notFoundDoc = JsonDocument.Parse(await notFoundResp.Content.ReadAsStringAsync());
        Assert.Equal(404, notFoundDoc.RootElement.GetProperty("code").GetInt32());
    }

    [Fact]
    public async Task LearnerEndpoints_Unauthenticated_ShouldReturn401JsonEnvelope()
    {
        var resp1 = await _client.GetAsync("/api/speaking/me/topics");
        Assert.Equal(HttpStatusCode.Unauthorized, resp1.StatusCode);
        using var doc1 = JsonDocument.Parse(await resp1.Content.ReadAsStringAsync());
        Assert.Equal(401, doc1.RootElement.GetProperty("code").GetInt32());

        var resp2 = await _client.GetAsync("/api/speaking/me/topics/daily-conversations/roadmap");
        Assert.Equal(HttpStatusCode.Unauthorized, resp2.StatusCode);

        var resp3 = await _client.GetAsync("/api/speaking/me/streak");
        Assert.Equal(HttpStatusCode.Unauthorized, resp3.StatusCode);
    }

    [Fact]
    public async Task LearnerTopicsAndRoadmap_ShouldEnforceIndependentPerTopicSequentialUnlock_AndIsolateUsers()
    {
        var learnerToken = await LoginAndGetAccessTokenAsync(
            TestingFixtureSeeder.LearnerEmail,
            TestingFixtureSeeder.DefaultTestPassword);

        var streakTesterToken = await LoginAndGetAccessTokenAsync(
            TestingFixtureSeeder.StreakTesterEmail,
            TestingFixtureSeeder.DefaultTestPassword);

        // Learner has Topic 1 Lesson 1 completed, Topic 2 has 0 completed
        using var topicsReq = new HttpRequestMessage(HttpMethod.Get, "/api/speaking/me/topics");
        topicsReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", learnerToken);
        var topicsResp = await _client.SendAsync(topicsReq);
        Assert.Equal(HttpStatusCode.OK, topicsResp.StatusCode);

        using var topicsDoc = JsonDocument.Parse(await topicsResp.Content.ReadAsStringAsync());
        var learnerTopics = topicsDoc.RootElement.GetProperty("data");
        Assert.Equal(2, learnerTopics.GetArrayLength());
        Assert.Equal(1, learnerTopics[0].GetProperty("completedLessons").GetInt32());
        Assert.Equal("ordering-morning-coffee", learnerTopics[0].GetProperty("currentLessonSlug").GetString());
        Assert.Equal(0, learnerTopics[1].GetProperty("completedLessons").GetInt32());
        Assert.Equal("morning-team-standup", learnerTopics[1].GetProperty("currentLessonSlug").GetString());

        // Roadmap for Topic 1
        using var roadmapReq = new HttpRequestMessage(HttpMethod.Get, "/api/speaking/me/topics/daily-conversations/roadmap");
        roadmapReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", learnerToken);
        var roadmapResp = await _client.SendAsync(roadmapReq);
        Assert.Equal(HttpStatusCode.OK, roadmapResp.StatusCode);

        using var roadmapDoc = JsonDocument.Parse(await roadmapResp.Content.ReadAsStringAsync());
        var lessons = roadmapDoc.RootElement.GetProperty("data").GetProperty("lessons");
        Assert.Equal("Completed", lessons[0].GetProperty("status").GetString());
        Assert.Equal("Current", lessons[1].GetProperty("status").GetString());
        Assert.Equal("Locked", lessons[2].GetProperty("status").GetString());

        // Anti-IDOR isolation: streak-tester has 0 completed lessons in Topic 1
        using var otherRoadmapReq = new HttpRequestMessage(HttpMethod.Get, "/api/speaking/me/topics/daily-conversations/roadmap");
        otherRoadmapReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", streakTesterToken);
        var otherRoadmapResp = await _client.SendAsync(otherRoadmapReq);
        Assert.Equal(HttpStatusCode.OK, otherRoadmapResp.StatusCode);

        using var otherDoc = JsonDocument.Parse(await otherRoadmapResp.Content.ReadAsStringAsync());
        var otherLessons = otherDoc.RootElement.GetProperty("data").GetProperty("lessons");
        Assert.Equal("Current", otherLessons[0].GetProperty("status").GetString());
        Assert.Equal("Locked", otherLessons[1].GetProperty("status").GetString());
    }

    [Fact]
    public async Task LearnerStreak_ShouldEvaluateIanaTimezoneAndFallbackToUtc()
    {
        var token = await LoginAndGetAccessTokenAsync(
            TestingFixtureSeeder.StreakTesterEmail,
            TestingFixtureSeeder.DefaultTestPassword);

        using var hcmReq = new HttpRequestMessage(HttpMethod.Get, "/api/speaking/me/streak?timezone=Asia/Ho_Chi_Minh");
        hcmReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var hcmResp = await _client.SendAsync(hcmReq);
        Assert.Equal(HttpStatusCode.OK, hcmResp.StatusCode);

        using var hcmDoc = JsonDocument.Parse(await hcmResp.Content.ReadAsStringAsync());
        var hcmData = hcmDoc.RootElement.GetProperty("data");
        Assert.Equal(2, hcmData.GetProperty("streakDays").GetInt32());
        Assert.Equal("PendingToday", hcmData.GetProperty("status").GetString());
        Assert.False(hcmData.GetProperty("completedToday").GetBoolean());
        Assert.Equal("Asia/Ho_Chi_Minh", hcmData.GetProperty("resolvedTimezone").GetString());
        AssertWeeklyActivityContract(hcmData.GetProperty("weeklyActivity"));

        using var fallbackReq = new HttpRequestMessage(HttpMethod.Get, "/api/speaking/me/streak?timezone=Invalid/Zone");
        fallbackReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var fallbackResp = await _client.SendAsync(fallbackReq);
        Assert.Equal(HttpStatusCode.OK, fallbackResp.StatusCode);

        using var fallbackDoc = JsonDocument.Parse(await fallbackResp.Content.ReadAsStringAsync());
        var fallbackData = fallbackDoc.RootElement.GetProperty("data");
        Assert.Equal("UTC", fallbackData.GetProperty("resolvedTimezone").GetString());
        AssertWeeklyActivityContract(fallbackData.GetProperty("weeklyActivity"));
    }

    private static void AssertWeeklyActivityContract(JsonElement weeklyActivity)
    {
        Assert.Equal(JsonValueKind.Array, weeklyActivity.ValueKind);
        Assert.Equal(7, weeklyActivity.GetArrayLength());

        var todayCount = 0;
        for (var i = 0; i < 7; i++)
        {
            var day = weeklyActivity[i];
            Assert.Equal(i + 1, day.GetProperty("dayOfWeek").GetInt32());
            var localDate = day.GetProperty("localDate").GetString();
            Assert.NotNull(localDate);
            Assert.True(DateOnly.TryParseExact(localDate, "yyyy-MM-dd", out _));
            if (day.GetProperty("isToday").GetBoolean())
            {
                todayCount++;
            }
            Assert.True(
                day.GetProperty("hasCompleted").ValueKind is JsonValueKind.True or JsonValueKind.False);
        }

        Assert.Equal(1, todayCount);
    }

    private async Task<string> LoginAndGetAccessTokenAsync(string email, string password)
    {
        var resp = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            payload = new { email, password }
        });
        resp.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        return doc.RootElement.GetProperty("data").GetProperty("accessToken").GetString()!;
    }
}

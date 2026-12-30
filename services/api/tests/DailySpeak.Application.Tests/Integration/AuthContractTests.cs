using DailySpeak.Infra.Data.Seeding;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace DailySpeak.Application.Tests.Integration;

[Collection("IntegrationTests")]
public class AuthContractTests
{
    private readonly HttpClient _client;

    public AuthContractTests(DailySpeakWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_Login_Refresh_Me_Logout_ShouldConformToOpenApiContract()
    {
        var uniqueEmail = $"contract_{Guid.NewGuid():N}@dailyspeak.test";
        var registerBody = new
        {
            payload = new
            {
                email = uniqueEmail,
                password = "Password123!",
                confirmPassword = "Password123!"
            }
        };

        // 1. Register -> 201 Created
        var registerResp = await _client.PostAsJsonAsync("/api/auth/register", registerBody);
        Assert.Equal(HttpStatusCode.Created, registerResp.StatusCode);

        using var regDoc = JsonDocument.Parse(await registerResp.Content.ReadAsStringAsync());
        var regRoot = regDoc.RootElement;
        Assert.Equal(201, regRoot.GetProperty("code").GetInt32());
        var regData = regRoot.GetProperty("data");
        Assert.False(string.IsNullOrWhiteSpace(regData.GetProperty("accessToken").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(regData.GetProperty("refreshToken").GetString()));
        Assert.True(regData.TryGetProperty("expiresAtUtc", out _));
        var regUser = regData.GetProperty("user");
        Assert.Equal(uniqueEmail, regUser.GetProperty("email").GetString());
        Assert.Equal("USER", regUser.GetProperty("role").GetString());
        Assert.Equal("en", regUser.GetProperty("preferredTargetLanguageCode").GetString());
        Assert.Equal("vi", regUser.GetProperty("preferredNativeLanguageCode").GetString());
        Assert.True(regUser.TryGetProperty("initials", out _));
        Assert.True(regUser.TryGetProperty("avatarUrl", out _));

        // 2. Duplicate Register -> 409 Conflict
        var dupResp = await _client.PostAsJsonAsync("/api/auth/register", registerBody);
        Assert.Equal(HttpStatusCode.Conflict, dupResp.StatusCode);
        using var dupDoc = JsonDocument.Parse(await dupResp.Content.ReadAsStringAsync());
        Assert.Equal(409, dupDoc.RootElement.GetProperty("code").GetInt32());
        Assert.Equal(JsonValueKind.Null, dupDoc.RootElement.GetProperty("data").ValueKind);
        Assert.False(string.IsNullOrWhiteSpace(dupDoc.RootElement.GetProperty("error").GetString()));

        // 3. Login -> 200 OK
        var loginResp = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            payload = new { email = uniqueEmail, password = "Password123!" }
        });
        Assert.Equal(HttpStatusCode.OK, loginResp.StatusCode);
        using var loginDoc = JsonDocument.Parse(await loginResp.Content.ReadAsStringAsync());
        var accessToken = loginDoc.RootElement.GetProperty("data").GetProperty("accessToken").GetString()!;
        var refreshToken = loginDoc.RootElement.GetProperty("data").GetProperty("refreshToken").GetString()!;

        // 4. Refresh -> 200 OK & Replay -> 401 Unauthorized
        var refreshResp = await _client.PostAsJsonAsync("/api/auth/refresh", new
        {
            payload = new { refreshToken }
        });
        Assert.Equal(HttpStatusCode.OK, refreshResp.StatusCode);
        using var refDoc = JsonDocument.Parse(await refreshResp.Content.ReadAsStringAsync());
        var rotatedAccess = refDoc.RootElement.GetProperty("data").GetProperty("accessToken").GetString()!;
        var rotatedRefresh = refDoc.RootElement.GetProperty("data").GetProperty("refreshToken").GetString()!;

        var replayResp = await _client.PostAsJsonAsync("/api/auth/refresh", new
        {
            payload = new { refreshToken }
        });
        Assert.Equal(HttpStatusCode.Unauthorized, replayResp.StatusCode);

        // 5. GET /api/auth/me -> 200 OK
        using var meReq = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        meReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", rotatedAccess);
        var meResp = await _client.SendAsync(meReq);
        Assert.Equal(HttpStatusCode.OK, meResp.StatusCode);
        using var meDoc = JsonDocument.Parse(await meResp.Content.ReadAsStringAsync());
        Assert.Equal(uniqueEmail, meDoc.RootElement.GetProperty("data").GetProperty("email").GetString());

        // 6. POST /api/auth/logout -> 200 OK and revokes rotatedRefresh
        using var logoutReq = new HttpRequestMessage(HttpMethod.Post, "/api/auth/logout")
        {
            Content = JsonContent.Create(new { payload = new { refreshToken = rotatedRefresh } })
        };
        logoutReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", rotatedAccess);
        var logoutResp = await _client.SendAsync(logoutReq);
        Assert.Equal(HttpStatusCode.OK, logoutResp.StatusCode);

        var postLogoutRefresh = await _client.PostAsJsonAsync("/api/auth/refresh", new
        {
            payload = new { refreshToken = rotatedRefresh }
        });
        Assert.Equal(HttpStatusCode.Unauthorized, postLogoutRefresh.StatusCode);
    }

    [Fact]
    public async Task Register_InvalidInput_ShouldReturn400WithApiErrorDetails()
    {
        var resp = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            payload = new
            {
                email = "not-an-email",
                password = "short",
                confirmPassword = "mismatch"
            }
        });

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
        using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        var root = doc.RootElement;
        Assert.Equal(400, root.GetProperty("code").GetInt32());
        Assert.Equal(JsonValueKind.Null, root.GetProperty("data").ValueKind);
        var details = root.GetProperty("details");
        Assert.Equal(JsonValueKind.Array, details.ValueKind);
        Assert.True(details.GetArrayLength() >= 2);
        var firstDetail = details[0];
        Assert.True(firstDetail.TryGetProperty("field", out _));
        Assert.True(firstDetail.TryGetProperty("message", out _));
    }

    [Fact]
    public async Task Login_InvalidPassword_And_UnauthenticatedMe_ShouldReturn401Json()
    {
        var badLogin = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            payload = new { email = TestingFixtureSeeder.LearnerEmail, password = "WrongPassword!" }
        });
        Assert.Equal(HttpStatusCode.Unauthorized, badLogin.StatusCode);
        using var badDoc = JsonDocument.Parse(await badLogin.Content.ReadAsStringAsync());
        Assert.Equal(401, badDoc.RootElement.GetProperty("code").GetInt32());

        var unauthMe = await _client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthMe.StatusCode);
        using var meDoc = JsonDocument.Parse(await unauthMe.Content.ReadAsStringAsync());
        Assert.Equal(401, meDoc.RootElement.GetProperty("code").GetInt32());
    }
}

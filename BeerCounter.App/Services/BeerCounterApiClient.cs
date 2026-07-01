using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using BeerCounter.Contracts.BeerEntries;
using BeerCounter.Contracts.Users;

namespace BeerCounter.App.Services;

public sealed class BeerCounterApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    private readonly AppSession _session;

    public BeerCounterApiClient(HttpClient httpClient, AppSession session)
    {
        _httpClient = httpClient;
        _session = session;
    }

    public async Task<ApiClientResult<UserResponse>> RegisterAsync(
        string username,
        string password,
        string baseUrl,
        CancellationToken cancellationToken = default)
    {
        _session.RememberBaseUrl(baseUrl);

        return await SendAsync<CreateUserRequest, UserResponse>(
            HttpMethod.Post,
            "/auth/register",
            new CreateUserRequest
            {
                Username = username,
                Password = password
            },
            requiresAuthentication: false,
            cancellationToken);
    }

    public async Task<ApiClientResult<LoginResponse>> LoginAsync(
        string username,
        string password,
        string baseUrl,
        CancellationToken cancellationToken = default)
    {
        _session.RememberBaseUrl(baseUrl);

        return await SendAsync<LoginRequest, LoginResponse>(
            HttpMethod.Post,
            "/auth/login",
            new LoginRequest
            {
                Username = username,
                Password = password
            },
            requiresAuthentication: false,
            cancellationToken);
    }

    public Task<ApiClientResult<IReadOnlyList<BeerEntryResponse>>> GetBeerEntriesAsync(
        CancellationToken cancellationToken = default)
    {
        return SendAsync<IReadOnlyList<BeerEntryResponse>>(
            HttpMethod.Get,
            "/beer-entries",
            requiresAuthentication: true,
            cancellationToken);
    }

    public Task<ApiClientResult<BeerEntryResponse>> CreateBeerEntryAsync(
        int quantity,
        CancellationToken cancellationToken = default)
    {
        return SendAsync<CreateBeerEntryRequest, BeerEntryResponse>(
            HttpMethod.Post,
            "/beer-entries",
            new CreateBeerEntryRequest
            {
                Quantity = quantity
            },
            requiresAuthentication: true,
            cancellationToken);
    }

    public async Task<ApiClientResult> DeleteBeerEntryAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Delete, $"/beer-entries/{id}", requiresAuthentication: true);
        using var response = await _httpClient.SendAsync(request, cancellationToken);

        return response.IsSuccessStatusCode
            ? ApiClientResult.Success(response.StatusCode)
            : ApiClientResult.Failure(await ReadErrorAsync(response, cancellationToken), response.StatusCode);
    }

    private async Task<ApiClientResult<TResponse>> SendAsync<TResponse>(
        HttpMethod method,
        string path,
        bool requiresAuthentication,
        CancellationToken cancellationToken)
    {
        using var request = CreateRequest(method, path, requiresAuthentication);
        using var response = await _httpClient.SendAsync(request, cancellationToken);

        return await ReadResponseAsync<TResponse>(response, cancellationToken);
    }

    private async Task<ApiClientResult<TResponse>> SendAsync<TRequest, TResponse>(
        HttpMethod method,
        string path,
        TRequest body,
        bool requiresAuthentication,
        CancellationToken cancellationToken)
    {
        using var request = CreateRequest(method, path, requiresAuthentication);
        request.Content = JsonContent.Create(body, options: JsonOptions);

        using var response = await _httpClient.SendAsync(request, cancellationToken);

        return await ReadResponseAsync<TResponse>(response, cancellationToken);
    }

    private HttpRequestMessage CreateRequest(
        HttpMethod method,
        string path,
        bool requiresAuthentication)
    {
        var request = new HttpRequestMessage(method, BuildUri(path));

        if (requiresAuthentication && !string.IsNullOrWhiteSpace(_session.Token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _session.Token);
        }

        return request;
    }

    private Uri BuildUri(string path)
    {
        return new Uri(new Uri($"{_session.BaseUrl}/"), path.TrimStart('/'));
    }

    private static async Task<ApiClientResult<TResponse>> ReadResponseAsync<TResponse>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            return ApiClientResult<TResponse>.Failure(
                await ReadErrorAsync(response, cancellationToken),
                response.StatusCode);
        }

        var value = await response.Content.ReadFromJsonAsync<TResponse>(JsonOptions, cancellationToken);

        return value is null
            ? ApiClientResult<TResponse>.Failure("Resposta vazia da API.", response.StatusCode)
            : ApiClientResult<TResponse>.Success(value, response.StatusCode);
    }

    private static async Task<string> ReadErrorAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return "Sessao expirada ou credenciais invalidas.";
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(content))
        {
            return $"A API respondeu com {(int)response.StatusCode}.";
        }

        try
        {
            var problem = JsonSerializer.Deserialize<ApiProblem>(content, JsonOptions);
            return problem?.Detail ?? problem?.Title ?? content;
        }
        catch
        {
            return content;
        }
    }
}

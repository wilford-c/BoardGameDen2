using BoardGameDen2.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using System;
using System.Collections.Generic;
using System.Linq; 
using System.Net.Http;
using System.Threading.Tasks;

namespace BoardGameDen2.Services
{
    public class BoardGameService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private readonly ILogger<BoardGameService> _logger;
        private const string CacheKey = "BoardGamesCache";
        private const string ApiUrl = "https://myboardgamelibrary.com/boardgames.json";
        private const string LocalJsonPath = "wwwroot/boardgames.json";

        public BoardGameService(HttpClient httpClient, IMemoryCache cache, ILogger<BoardGameService> logger)
        {
            _httpClient = httpClient;
            _httpClient.Timeout = TimeSpan.FromSeconds(15);
            _cache = cache;
            _logger = logger;
        }

        public async Task<List<BoardGame>> GetBoardGamesAsync(string? searchString = null)
        {
            if (_cache.TryGetValue(CacheKey, out List<BoardGame> cachedGames))
            {
                _logger.LogInformation("Returning board games from cache.");
                return FilterGames(cachedGames, searchString);
            }

            try
            {
                _logger.LogInformation("Fetching board games from API: {ApiUrl}", ApiUrl);
                var response = await _httpClient.GetAsync(ApiUrl);
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                var gameResponse = JsonSerializer.Deserialize<BoardGameResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (gameResponse?.Sheet1 == null)
                {
                    _logger.LogWarning("Deserialized board games list is null or empty.");
                    return new List<BoardGame>();
                }

                foreach (var game in gameResponse.Sheet1)
                {
                    game.OurSalePrice = game.SalePrice * 1.10m;
                }

                
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(10));
                _cache.Set(CacheKey, gameResponse.Sheet1, cacheOptions);

                _logger.LogInformation("Successfully fetched and cached {Count} board games from API.", gameResponse.Sheet1.Count);
                return FilterGames(gameResponse.Sheet1, searchString);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                _logger.LogWarning("API returned 403 Forbidden. Falling back to local JSON file: {LocalJsonPath}", LocalJsonPath);
                return await LoadFromLocalJsonAsync(searchString);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch board games from API: {ApiUrl}", ApiUrl);
                return await LoadFromLocalJsonAsync(searchString);
            }
        }

        private async Task<List<BoardGame>> LoadFromLocalJsonAsync(string? searchString = null)
        {
            try
            {
                _logger.LogInformation("Loading board games from local file: {LocalJsonPath}", LocalJsonPath);
                string json = await File.ReadAllTextAsync(LocalJsonPath);
                var gameResponse = JsonSerializer.Deserialize<BoardGameResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (gameResponse?.Sheet1 == null)
                {
                    _logger.LogWarning("Local JSON file is empty or invalid.");
                    return new List<BoardGame>();
                }

                foreach (var game in gameResponse.Sheet1)
                {
                    game.OurSalePrice = game.SalePrice * 1.10m;
                }

                
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(10));
                _cache.Set(CacheKey, gameResponse.Sheet1, cacheOptions);

                _logger.LogInformation("Successfully loaded and cached {Count} board games from local file.", gameResponse.Sheet1.Count);
                return FilterGames(gameResponse.Sheet1, searchString);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load board games from local file: {LocalJsonPath}", LocalJsonPath);
                return new List<BoardGame>();
            }
        }

        private List<BoardGame> FilterGames(List<BoardGame> games, string? searchString)
        {
            if (!string.IsNullOrEmpty(searchString))
            {
                return games
                    .Where(g => g.Title.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            return games;
        }
    }
}
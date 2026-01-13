using System.Net.Http.Json;
using ScalableProjectSeed.Web.Models;

namespace ScalableProjectSeed.Web.Services;

/// <summary>
/// Product service for API communication
/// </summary>
public class ProductService
{
    private readonly HttpClient _httpClient;

    public ProductService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ProductDto>> GetAllProductsAsync()
    {
        try
        {
            var products = await _httpClient.GetFromJsonAsync<List<ProductDto>>("api/products");
            return products ?? new List<ProductDto>();
        }
        catch
        {
            return new List<ProductDto>();
        }
    }

    public async Task<ProductDto?> GetProductByIdAsync(Guid id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<ProductDto>($"api/products/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<ProductDto?> CreateProductAsync(CreateProductDto dto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/products", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProductDto>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> UpdateProductAsync(Guid id, UpdateProductDto dto)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/products/{id}", dto);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteProductAsync(Guid id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/products/{id}");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}

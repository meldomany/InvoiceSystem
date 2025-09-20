using InvoiceSystem.Web.Models;
using InvoiceSystem.Web.Services.Interfaces;
using System.Text;
using System.Text.Json;

namespace InvoiceSystem.Web.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly ILogger<InvoiceService> _logger;

        public InvoiceService(HttpClient httpClient, ILogger<InvoiceService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<List<InvoiceViewModel>> GetAllInvoicesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("gateway/invoice");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var invoices = JsonSerializer.Deserialize<List<InvoiceViewModel>>(json, _jsonOptions);

                return invoices ?? new List<InvoiceViewModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving invoices");
                throw;
            }
        }

        public async Task<InvoiceViewModel> GetInvoiceByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"gateway/invoice/{id}");
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }

                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<InvoiceViewModel>(json, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving invoice {Id}", id);
                throw;
            }
        }

        public async Task<InvoiceViewModel> CreateInvoiceAsync(InvoiceViewModel invoice)
        {
            try
            {
                var createDto = new
                {
                    InvoiceNumber = invoice.InvoiceNumber,
                    InvoiceDate = invoice.InvoiceDate,
                    CustomerName = invoice.CustomerName,
                    CustomerEmail = invoice.CustomerEmail,
                    Items = invoice.Items.Select(i => new
                    {
                        ProductName = i.ProductName,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice
                    }).ToList()
                };

                var json = JsonSerializer.Serialize(createDto, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("gateway/invoice", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error: {errorContent}");
                }

                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<InvoiceViewModel>(responseJson, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating invoice");
                throw;
            }
        }

        public async Task<InvoiceViewModel> UpdateInvoiceAsync(int id, InvoiceViewModel invoice)
        {
            try
            {
                var updateDto = new
                {
                    Id = id,
                    CustomerName = invoice.CustomerName,
                    InvoiceNumber = invoice.InvoiceNumber,
                    CustomerEmail = invoice.CustomerEmail,
                    Items = invoice.Items.Select(i => new
                    {
                        Id = i.Id,
                        InvoiceId = id,
                        ProductName = i.ProductName,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice
                    }).ToList()
                };

                var json = JsonSerializer.Serialize(updateDto, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"gateway/invoice/{id}", content);
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<InvoiceViewModel>(responseJson, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating invoice {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteInvoiceAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"gateway/invoice/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting invoice {Id}", id);
                throw;
            }
        }
    }

}

using CarWash.Contracts.Requests;
using CarWash.Contracts.Responses;
using CarWash.Contracts.Services;

namespace CarWash.Wasm.Api;

/// <summary>Доступ к справочникам, заказам и аналитике через HTTP API автомойки.</summary>
public sealed class CarWashClient(HttpClient http) : IAnalyticsService
{
    public ICrudService<CustomerRequest, CustomerResponse> Customers { get; } =
        new CrudClient<CustomerRequest, CustomerResponse>(http, "api/customers");

    public ICrudService<CarRequest, CarResponse> Cars { get; } =
        new CrudClient<CarRequest, CarResponse>(http, "api/cars");

    public ICrudService<WashServiceRequest, WashServiceResponse> Services { get; } =
        new CrudClient<WashServiceRequest, WashServiceResponse>(http, "api/wash-services");

    public ICrudService<OrderRequest, OrderResponse> Orders { get; } =
        new CrudClient<OrderRequest, OrderResponse>(http, "api/orders");

    /// <inheritdoc />
    public Task<IReadOnlyList<TopCustomerResponse>> GetTopCustomersAsync(CancellationToken cancellationToken = default) =>
        http.ReadAsync<IReadOnlyList<TopCustomerResponse>>("api/analytics/top-customers", cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<CarResponse>> GetCurrentCarsAsync(CancellationToken cancellationToken = default) =>
        http.ReadAsync<IReadOnlyList<CarResponse>>("api/analytics/current-cars", cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<PopularServiceResponse>> GetTopServicesAsync(CancellationToken cancellationToken = default) =>
        http.ReadAsync<IReadOnlyList<PopularServiceResponse>>("api/analytics/top-services", cancellationToken);

    /// <inheritdoc />
    public Task<BoxAvailabilityResponse> GetBoxAvailabilityAsync(int boxNumber, CancellationToken cancellationToken = default) =>
        http.ReadAsync<BoxAvailabilityResponse>($"api/analytics/boxes/{boxNumber}/available-from", cancellationToken);

    /// <inheritdoc />
    public Task<IReadOnlyList<ServiceRevenueResponse>> GetRevenuePerServiceAsync(CancellationToken cancellationToken = default) =>
        http.ReadAsync<IReadOnlyList<ServiceRevenueResponse>>("api/analytics/revenue-per-service", cancellationToken);
}

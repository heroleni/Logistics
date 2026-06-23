using System.Net.Http.Json;
using System.Security.Cryptography;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Logistics.Application.Abstractions;
using Logistics.Domain.Enums;
using Microsoft.IdentityModel.Tokens;

namespace Logistics.Infrastructure.Services;

public class PricingService : IPricingService
{
    public decimal CalculateCost(double distanceKm, decimal weightKg, ShipmentPriority priority)
    {
        var mult = priority switch { ShipmentPriority.Urgent => 1.5m, ShipmentPriority.High => 1.25m, _ => 1.0m };
        return Math.Round(((decimal)distanceKm * 1500m + weightKg * 200m) * mult, 2);
    }
}

public class HttpNotificationService : INotificationService
{
    private readonly HttpClient _http;
    public HttpNotificationService(HttpClient http) => _http = http;
    public async Task NotifyAsync(string eventType, Guid recipientUserId, string payload, CancellationToken ct = default)
    {
        try { await _http.PostAsJsonAsync("/notify", new { eventType, recipientUserId, payload }, ct); }
        catch { /* degradación con gracia: notificar no debe tumbar el flujo */ }
    }
}

public class HttpDeliveryValidator : IDeliveryValidator
{
    private readonly HttpClient _http;
    public HttpDeliveryValidator(HttpClient http) => _http = http;
    public async Task<DeliveryValidationResponse> ValidateAsync(Stream guideImage, CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent();
        content.Add(new StreamContent(guideImage), "file", "guide.jpg");
        var resp = await _http.PostAsync("/validate", content, ct);
        resp.EnsureSuccessStatusCode();
        var dto = await resp.Content.ReadFromJsonAsync<AiDto>(cancellationToken: ct) ?? new AiDto();
        return new DeliveryValidationResponse(dto.ReceiverName, dto.ReceiverIdNumber,
            dto.ReceptionDate, dto.GuideNumber, dto.Approved ? ValidationResult.Approved : ValidationResult.Rejected);
    }
    private class AiDto
    {
        public string? ReceiverName { get; set; }
        public string? ReceiverIdNumber { get; set; }
        public DateTime? ReceptionDate { get; set; }
        public string? GuideNumber { get; set; }
        public bool Approved { get; set; }
    }
}

public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly string _key, _issuer;
    public JwtTokenGenerator(string key, string issuer) { _key = key; _issuer = issuer; }
    public string Generate(Guid userId, string email, UserRole role)
    {
        var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key)), SecurityAlgorithms.HmacSha256);
        var claims = new[] {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(ClaimTypes.Role, role.ToString()) };
        var token = new JwtSecurityToken(_issuer, _issuer, claims, expires: DateTime.UtcNow.AddHours(8), signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

using EFitness.Application.Abstractions.Security;
using EFitness.Application.Common.Exceptions;
using EFitness.Infrastructure.Common;
using EFitness.Infrastructure.Common.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace EFitness.Infrastructure.Security
{
    public sealed class RecaptchaValidator : IRecaptchaValidator
    {
        private readonly HttpClient _httpClient;
        private readonly RecaptchaOptions _options;
        private readonly IHostEnvironment _env;

        public RecaptchaValidator(HttpClient httpClient, IOptions<RecaptchaOptions> options, IHostEnvironment env)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _env = env;
        }

        public async Task ValidateAsync(string token, string? action = null, CancellationToken ct = default)
        {
            if (_env.IsDevelopment())
                return;

            if (string.IsNullOrWhiteSpace(token))
                throw new BusinessRuleException("recaptcha_missing_token", "Missing reCAPTCHA token.");

            var formData = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("secret", _options.SecretKey),
                new KeyValuePair<string, string>("response", token)
            });

            using var response = await _httpClient.PostAsync(_options.VerifyUrl, formData, ct);

            if (!response.IsSuccessStatusCode)
            {
                throw new BusinessRuleException("recaptcha_verification_failed", "Failed to verify reCAPTCHA token.");
            }

            var json = await response.Content.ReadAsStringAsync(ct);

            var result = JsonSerializer.Deserialize<RecaptchaVerifyResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (result is null)
                throw new BusinessRuleException("recaptcha_parse_error", "Failed to parse reCAPTCHA response.");

            
            if (!result.Success)
                throw new BusinessRuleException("recaptcha_invalid_token", "Invalid reCAPTCHA token.");

            if (result.Score.HasValue && result.Score.Value < _options.ScoreThreshold)
                throw new BusinessRuleException("recaptcha_suspicious_score", "Suspicious reCAPTCHA score.");

            if (action is not null &&
                !string.IsNullOrWhiteSpace(result.Action) &&
                !string.Equals(result.Action, action, StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessRuleException("recaptcha_action_mismatch", "reCAPTCHA action mismatch.");
            }

        }

        private sealed class RecaptchaVerifyResponse
        {
            public bool Success { get; set; }

            public double? Score { get; set; }

            public string? Action { get; set; }

            public string[]? ErrorCodes { get; set; }
        }
    }
}

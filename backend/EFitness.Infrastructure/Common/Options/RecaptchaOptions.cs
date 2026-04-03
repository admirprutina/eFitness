using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Infrastructure.Common.Options
{
    public sealed class RecaptchaOptions
    {
        public const string SectionName = "Recaptcha";
        public string SecretKey { get; init; } = string.Empty;
        public string? SiteKey { get; init; }
        public double ScoreThreshold { get; init; } = 0.5;
        public string VerifyUrl { get; init; } = "https://www.google.com/recaptcha/api/siteverify";
    }
}

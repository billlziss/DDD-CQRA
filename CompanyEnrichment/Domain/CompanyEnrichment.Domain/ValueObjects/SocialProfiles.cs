using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.Domain.ValueObjects
{
    public record SocialProfiles
    {
        public string? LinkedIn { get; init; }
        public string? Twitter { get; init; }
        public string? Facebook { get; init; }
        public string? Crunchbase { get; init; }

        public static SocialProfiles Empty => new();
    }
}

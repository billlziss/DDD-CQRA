using ContentService.Application.Models;
using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using System.Web;

namespace ContentService.Application.Queries.Configuration;

public class GetConfigurationQueryHandler : IRequestHandler<GetConfigurationQuery, Result<ConfigurationResponseModel>>
{
    private readonly IAuthServiceConfigurationClient _authServiceConfigurationClient;

    public GetConfigurationQueryHandler(IAuthServiceConfigurationClient authServiceConfigurationClient)
    {
        _authServiceConfigurationClient = authServiceConfigurationClient;
    }

    public async Task<Result<ConfigurationResponseModel>> Handle(GetConfigurationQuery request, CancellationToken ct)
    {
        var configuration = await _authServiceConfigurationClient.GetByIdAsync(request.ConfigurationId, ct);

        if (configuration != null)
        {
            return Result<ConfigurationResponseModel>.Success(new ConfigurationResponseModel
            {
                SendGridEmail = configuration.FromEmail,
                SendGridName = configuration.SiteName,
                SiteUrl = configuration.SiteUrl,
                SiteName = configuration.SiteName,
                EmailSignature = HttpUtility.HtmlDecode(configuration.EmailSignature)
            });
        }

        // Return default configuration from environment
        return Result<ConfigurationResponseModel>.Success(new ConfigurationResponseModel
        {
            SendGridEmail = Environment.GetEnvironmentVariable("SENDGRID_EMAIL"),
            SendGridName = Environment.GetEnvironmentVariable("SENDGRID_NAME"),
            SiteUrl = Environment.GetEnvironmentVariable("SITE_URL"),
            SiteName = Environment.GetEnvironmentVariable("SITE_NAME"),
            EmailSignature = null
        });
    }
}

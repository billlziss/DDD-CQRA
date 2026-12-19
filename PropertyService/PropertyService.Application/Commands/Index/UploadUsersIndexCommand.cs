using Datum.Shared.Api;
using MediatR;
using PropertyService.Domain.Interfaces;

namespace PropertyService.Application.Commands.Index;

/// <summary>
/// Command to upload users to Azure AI Search index.
/// Corresponds to PropertyIndexController.uploadUsers from datum_child_api.
/// </summary>
public class UploadUsersIndexCommand : IRequest<Result<IndexUploadResult>>
{
    public int ConfigurationId { get; set; } = 31; // Default for now
}

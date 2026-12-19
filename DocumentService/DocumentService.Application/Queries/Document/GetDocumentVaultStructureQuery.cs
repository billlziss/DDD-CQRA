using Datum.Shared.Api;
using DocumentService.Domain.Entities;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.Services;
using DocumentService.Domain.ValueObjects;
using MediatR;

namespace DocumentService.Application.Queries.Document;

/// <summary>
/// Query to get the document vault structure for a property.
/// </summary>
public class GetDocumentVaultStructureQuery : IRequest<Result<DocumentVaultResponse>>
{
    public int PropertyId { get; set; }
    public int UserId { get; set; }
    public int? ConfigurationId { get; set; }
    public bool IncludeFiles { get; set; } = true;
}

public class DocumentVaultResponse
{
    public List<DirectoryDto> Directories { get; set; } = new();
    public UserAccessInfo UserAccess { get; set; } = new();
}

public class DirectoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public int PropertyId { get; set; }
    public string AccessLevel { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsDeleted { get; set; }
    public List<DirectoryFileDto> Files { get; set; } = new();
    public List<DirectoryDto> Children { get; set; } = new();
}

public class DirectoryFileDto
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? FileExtension { get; set; }
    public long? FileSize { get; set; }
    public string? BlobPath { get; set; }
    public int SortOrder { get; set; }
    public bool CanAccess { get; set; }
    public string? DownloadUrl { get; set; }
}

public class UserAccessInfo
{
    public bool NdaSigned { get; set; }
    public bool DdApproved { get; set; }
    public string DdRequestStatus { get; set; } = "None";
    public bool HasOmAccess { get; set; }
    public string OmAccessStatus { get; set; } = "None";
}

public class GetDocumentVaultStructureQueryHandler
    : IRequestHandler<GetDocumentVaultStructureQuery, Result<DocumentVaultResponse>>
{
    private readonly IDirectoryRepository _directoryRepository;
    private readonly IDirectoryFileRepository _fileRepository;
    private readonly IUserPropertyRelationshipRepository _relationshipRepository;
    private readonly IDocumentOMAccessRepository _omAccessRepository;
    private readonly IBlobStorageService _blobStorageService;
    private readonly Microsoft.Extensions.Configuration.IConfiguration _configuration;

    public GetDocumentVaultStructureQueryHandler(
        IDirectoryRepository directoryRepository,
        IDirectoryFileRepository fileRepository,
        IUserPropertyRelationshipRepository relationshipRepository,
        IDocumentOMAccessRepository omAccessRepository,
        IBlobStorageService blobStorageService,
        Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        _directoryRepository = directoryRepository;
        _fileRepository = fileRepository;
        _relationshipRepository = relationshipRepository;
        _omAccessRepository = omAccessRepository;
        _blobStorageService = blobStorageService;
        _configuration = configuration;
    }

    public async Task<Result<DocumentVaultResponse>> Handle(
        GetDocumentVaultStructureQuery request,
        CancellationToken ct)
    {
        // Get user's access status
        var relationship = await _relationshipRepository.GetByUserAndPropertyAsync(
            request.UserId, request.PropertyId, ct);

        var userAccess = new UserAccessInfo
        {
            NdaSigned = relationship?.NdaSigned ?? false,
            DdApproved = relationship?.DdApproved ?? false,
            DdRequestStatus = relationship?.DueDiligenceRequestStatus.ToString() ?? "None"
        };

        // Get all directories for the property
        var directories = await _directoryRepository.GetByPropertyIdAsync(request.PropertyId, ct);

        // Check OM access for each directory
        var directoryIds = directories.Select(d => d.Id).ToList();
        var omAccessList = await _omAccessRepository.GetByUserAndDirectoriesAsync(
            request.UserId, directoryIds, ct);
        var omAccessDict = omAccessList.ToDictionary(o => o.DirectoryId.Value, o => o);

        // Determine overall OM access status
        if (omAccessDict.Any(o => o.Value.Access == AccessRequestStatus.Approved))
        {
            userAccess.HasOmAccess = true;
            userAccess.OmAccessStatus = "Approved";
        }
        else if (omAccessDict.Any(o => o.Value.Access == AccessRequestStatus.Requested))
        {
            userAccess.OmAccessStatus = "Requested";
        }

        // Performance: Load all files for all directories in a single batch query (prevents N+1)
        Dictionary<DirectoryId, IEnumerable<DirectoryFile>> filesByDirectory = new();
        if (request.IncludeFiles)
        {
            filesByDirectory = await _fileRepository.GetByDirectoryIdsAsync(directoryIds, ct);
        }

        // Build directory tree
        var containerName = _configuration["AzureStorage:DocumentContainer"] ?? "documents";
        var directoryDtos = new List<DirectoryDto>();

        foreach (var directory in directories.Where(d => d.ParentDirectoryId == null))
        {
            var dto = await MapDirectoryToDto(
                directory,
                directories,
                omAccessDict,
                userAccess,
                request.IncludeFiles,
                containerName,
                filesByDirectory,
                ct);
            directoryDtos.Add(dto);
        }

        return Result<DocumentVaultResponse>.Success(new DocumentVaultResponse
        {
            Directories = directoryDtos.OrderBy(d => d.SortOrder).ToList(),
            UserAccess = userAccess
        });
    }

    private async Task<DirectoryDto> MapDirectoryToDto(
        DocumentDirectory directory,
        IEnumerable<DocumentDirectory> allDirectories,
        Dictionary<int, DocumentOMAccess> omAccessDict,
        UserAccessInfo userAccess,
        bool includeFiles,
        string containerName,
        Dictionary<DirectoryId, IEnumerable<DirectoryFile>> filesByDirectory,
        CancellationToken ct)
    {
        var dto = new DirectoryDto
        {
            Id = directory.Id.Value,
            Name = directory.Name,
            ParentId = directory.ParentDirectoryId?.Value,
            PropertyId = directory.PropertyId,
            AccessLevel = directory.AccessLevel.ToString(),
            SortOrder = directory.Sort,
            IsDeleted = directory.IsDeleted
        };

        // Check if user can access this directory
        bool canAccessDirectory = CanAccessDirectory(directory, omAccessDict, userAccess);

        // Load files if requested and user has access (from pre-loaded batch)
        if (includeFiles && filesByDirectory.TryGetValue(directory.Id, out var files))
        {
            foreach (var file in files.Where(f => !f.IsDeleted).OrderBy(f => f.Sort))
            {
                var fileDto = new DirectoryFileDto
                {
                    Id = file.Id.Value,
                    FileName = file.FileName,
                    DisplayName = file.DisplayName,
                    FileExtension = file.FileExtension,
                    FileSize = file.FileSize,
                    BlobPath = file.BlobPath,
                    SortOrder = file.Sort,
                    CanAccess = canAccessDirectory
                };

                // Generate download URL if user has access
                if (canAccessDirectory && !string.IsNullOrEmpty(file.BlobPath))
                {
                    fileDto.DownloadUrl = await _blobStorageService.GetSasUrlAsync(
                        containerName,
                        file.BlobPath,
                        TimeSpan.FromHours(1),
                        ct);
                }

                dto.Files.Add(fileDto);
            }
        }

        // Load children recursively
        var children = allDirectories.Where(d => d.ParentDirectoryId?.Value == directory.Id.Value);
        foreach (var child in children.OrderBy(c => c.Sort))
        {
            var childDto = await MapDirectoryToDto(
                child,
                allDirectories,
                omAccessDict,
                userAccess,
                includeFiles,
                containerName,
                filesByDirectory,
                ct);
            dto.Children.Add(childDto);
        }

        return dto;
    }

    private bool CanAccessDirectory(
        DocumentDirectory directory,
        Dictionary<int, DocumentOMAccess> omAccessDict,
        UserAccessInfo userAccess)
    {
        return directory.AccessLevel switch
        {
            DocumentAccessLevel.Public => true,
            DocumentAccessLevel.OM => omAccessDict.TryGetValue(directory.Id.Value, out var omAccess)
                && omAccess.Access == AccessRequestStatus.Approved,
            DocumentAccessLevel.DueDiligence => userAccess.DdApproved,
            DocumentAccessLevel.HighSecurity => false, // Requires special permission
            _ => false
        };
    }
}

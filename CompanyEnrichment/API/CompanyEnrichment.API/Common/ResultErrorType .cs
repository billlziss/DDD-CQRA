using CompanyEnrichment.Domain.DomainObjects;

namespace CompanyEnrichment.API.Common;

public enum ResultErrorType
{
    Validation,
    NotFound,
    Conflict,
    ExternalService,
    Unauthorized
}
using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using FluentValidation;
using MediatR;

namespace CompanyEnrichment.API.Commands;

public sealed record CreateCompanyCommand(
    string Name, string? Domain, bool EnrichImmediately = true) : IRequest<Result<CompanyModel>>;

using System.Text.Json.Serialization;
using Exizent.CaseManagement.Client.Models.Collaborators;
using Exizent.CaseManagement.Client.Models.Company;
using Exizent.CaseManagement.Client.Models.Deceased;
using Exizent.CaseManagement.Client.Models.Distributions;
using Exizent.CaseManagement.Client.Models.EstateItems;
using Exizent.CaseManagement.Client.Models.Expenses;
using Exizent.CaseManagement.Client.Models.FormSettings;
using Exizent.CaseManagement.Client.Models.Incomes;
using Exizent.CaseManagement.Client.Models.Organisations;
using Exizent.CaseManagement.Client.Models.People;
using Exizent.CaseManagement.Client.Models.Trusts;

namespace Exizent.CaseManagement.Client.Models;

public class CaseResourceRepresentation
{
    private readonly IReadOnlyList<CashAccountResourceRepresentation>? _cashAccounts;
    private readonly IReadOnlyList<Guid>? _executorOrder;

    public Guid Id { get; init; }
    public string CompanyCaseId { get; init; } = null!;
    [JsonConverter(typeof(LenientEnumJsonConverter<CaseStatus>))]
    public CaseStatus? Status { get; init; }
    public decimal TaxThreshold { get; init; }
    public decimal ClientAccountBalance { get; init; }
    public decimal GrossEstateValue { get; init; }
    public decimal NetEstateValue { get; init; }
    public CompanyResourceRepresentation? Company { get; init; }
    public DeceasedResourceRepresentation Deceased { get; init; } = null!;
    public IReadOnlyList<PersonResourceRepresentation> People { get; init; } = null!;
    public IReadOnlyList<OrganisationResourceRepresentation> Organisations { get; init; } = null!;
    public IReadOnlyList<TrustResourceRepresentation> Trusts { get; init; } = null!;
    public IReadOnlyList<EstateItemResourceRepresentation> EstateItems { get; init; } = null!;
    public IReadOnlyList<ExpenseResourceRepresentation> Expenses { get; init; } = null!;
    public IReadOnlyList<IncomeBaseResourceRepresentation> Incomes { get; init; } = null!;
    public IReadOnlyList<DistributionResourceRepresentation> Distributions { get; init; } = null!;
    public FinancialGiftsDetailsResourceRepresentation FinancialGiftsDetails { get; init; } = null!;
    public IReadOnlyList<CaseDocumentResourceRepresentation> Documents { get; init; } = null!;
    public CollaboratorResourceRepresentation Owner { get; init; } = null!;
    public IReadOnlyList<CollaboratorResourceRepresentation> Collaborators { get; init; } = null!;
    public CompanyAddressResourceRepresentation Address { get; init; } = null!;
    public FormSettingsResourceRepresentation FormSettings { get; init; } = null!;

    public IReadOnlyList<CashAccountResourceRepresentation> CashAccounts
    {
        get => _cashAccounts ?? Array.Empty<CashAccountResourceRepresentation>();
        init => _cashAccounts = value;
    }

    public IReadOnlyList<Guid> ExecutorOrder
    {
        get => _executorOrder ?? Array.Empty<Guid>();
        init => _executorOrder = value;
    }
}
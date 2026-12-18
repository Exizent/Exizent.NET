using AutoFixture;
using Exizent.CaseManagement.Client.Models;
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

namespace Exizent.CaseManagement.Client.Tests.GettingACaseTests;

public class CaseResourceRepresentationBuilder
{
    private readonly Fixture _fixture = new();
    private string _companyCaseId = null!;
    private CompanyResourceRepresentation? _company;
    private DeceasedResourceRepresentation? _deceased;
    private FinancialGiftsDetailsResourceRepresentation? _financialGiftsDetails;
    private readonly List<PersonResourceRepresentation> _people = new();
    private readonly List<TrustResourceRepresentation> _trusts = new();
    private readonly List<OrganisationResourceRepresentation> _organisations = new();
    private readonly List<EstateItemResourceRepresentation> _estateItems = new();
    private readonly List<ExpenseResourceRepresentation> _expenses = new();
    private readonly List<IncomeBaseResourceRepresentation> _incomes = new();
    private readonly List<DistributionResourceRepresentation> _distributions = new();
    private readonly List<CaseDocumentResourceRepresentation> _documents = new();
    private readonly List<CollaboratorResourceRepresentation> _collaborators = new();
    private CollaboratorResourceRepresentation? _owner = new();
    private CompanyAddressResourceRepresentation _address = new();
    private FormSettingsResourceRepresentation? _formSettings;
    private readonly List<CashAccountResourceRepresentation> _cashAccounts = new();
    private readonly List<Guid> _executorOrder = new();

    public CaseResourceRepresentationBuilder WithCompanyCaseId(string companyCaseId)
    {
        _companyCaseId = companyCaseId;
        return this;
    }

    public CaseResourceRepresentationBuilder With(CompanyResourceRepresentation? company)
    {
        _company = company;
        return this;
    }

    public CaseResourceRepresentationBuilder With(DeceasedResourceRepresentation deceased)
    {
        _deceased = deceased;
        return this;
    }

    public CaseResourceRepresentationBuilder With(FinancialGiftsDetailsResourceRepresentation gift)
    {
        _financialGiftsDetails = gift;
        return this;
    }

    public CaseResourceRepresentationBuilder With(PersonResourceRepresentation person)
    {
        _people.Add(person);
        return this;
    }
    public CaseResourceRepresentationBuilder With(TrustResourceRepresentation trust)
    {
        _trusts.Add(trust);
        return this;
    }

    public CaseResourceRepresentationBuilder With(OrganisationResourceRepresentation organisation)
    {
        _organisations.Add(organisation);
        return this;
    }

    public CaseResourceRepresentationBuilder With(EstateItemResourceRepresentation estateItem)
    {
        _estateItems.Add(estateItem);
        return this;
    }

    public CaseResourceRepresentationBuilder With(ExpenseResourceRepresentation expense)
    {
        _expenses.Add(expense);
        return this;
    }

    public CaseResourceRepresentationBuilder With(IncomeBaseResourceRepresentation income)
    {
        _incomes.Add(income);
        return this;
    }
    
    public CaseResourceRepresentationBuilder With(DistributionResourceRepresentation distribution)
    {
        _distributions.Add(distribution);
        return this;
    }
    public CaseResourceRepresentationBuilder With(CaseDocumentResourceRepresentation document)
    {
        _documents.Add(document);
        return this;
    }
    
    public CaseResourceRepresentationBuilder WithCollaborator(CollaboratorResourceRepresentation collaborator)
    {
        _collaborators.Add(collaborator);
        return this;
    }
    
    public CaseResourceRepresentationBuilder WithCollaborators(IEnumerable<CollaboratorResourceRepresentation> collaborators)
    {
        _collaborators.AddRange(collaborators);
        return this;
    }
    
    public CaseResourceRepresentationBuilder WithOwner(CollaboratorResourceRepresentation owner)
    {
        _owner = owner;
        return this;
    }

    public CaseResourceRepresentationBuilder With(CompanyAddressResourceRepresentation address)
    {
        _address = address;
        return this;
    }

    public CaseResourceRepresentationBuilder With(FormSettingsResourceRepresentation formSettings)
    {
        _formSettings = formSettings;
        return this;
    }

    public CaseResourceRepresentationBuilder With(CashAccountResourceRepresentation cashAccount)
    {
        _cashAccounts.Add(cashAccount);
        return this;
    }

    public CaseResourceRepresentationBuilder WithExecutorOrder(params Guid[] executorIds)
    {
        _executorOrder.AddRange(executorIds);
        return this;
    }

    public CaseResourceRepresentation Build()
    {
        return new CaseResourceRepresentation
        {
            Id = Guid.NewGuid(),
            CompanyCaseId = _companyCaseId,
            TaxThreshold = 10000,
            ClientAccountBalance = 20000,
            GrossEstateValue = 30000,
            NetEstateValue = 40000,
            Company = _company,
            Deceased = _deceased ?? _fixture.Create<DeceasedResourceRepresentation>(),
            FinancialGiftsDetails = _financialGiftsDetails = new FinancialGiftsDetailsResourceRepresentation(),
            People = _people.AsReadOnly(),
            Trusts = _trusts.AsReadOnly(),
            EstateItems = _estateItems,
            Organisations = _organisations,
            Expenses = _expenses,
            Incomes = _incomes,
            Distributions = _distributions,
            Documents = _documents,
            Owner = _owner ?? _fixture.Create<CollaboratorResourceRepresentation>(),
            Collaborators = _collaborators,
            Address = _address,
            FormSettings = _formSettings ?? new FormSettingsResourceRepresentation
            {
                C1 = new C1FormSettingsResourceRepresentation
                {
                    RegistrarsToGroup = Array.Empty<string>()
                }
            },
            CashAccounts = _cashAccounts,
            ExecutorOrder = _executorOrder,
        };
    }
}
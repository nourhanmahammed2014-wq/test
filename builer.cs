public class PolicyBuilder : BaseEntityBuilder<Policy>
{
    private readonly Dictionary<string, bool> _requestedIncludes = new();
    private readonly IGenixRepositoryBase _genixRepositoryBase;

    public PolicyBuilder(IGenixRepositoryBase genixRepositoryBase, List<ExpressionAssignment> codeAssignments = null!) 
        : base(genixRepositoryBase, codeAssignments) 
    {
        _genixRepositoryBase = genixRepositoryBase;
    }

    public async Task<PolicyBuilder> LoadById(long? value, Dictionary<string, bool>? includes = null)
    {
        if (value.GetValueOrDefault() == 0)
        {
            return this;
        }

        // Merge provided includes with existing requested includes
        if (includes != null)
        {
            foreach (var include in includes)
            {
                _requestedIncludes[include.Key] = include.Value;
            }
        }

        var query = _genixRepositoryBase.GetQueryable<Policy>().Where(p => p.Id == value);
        query = ApplyIncludes(query);
        
        Object = await query.FirstOrDefaultAsync() ?? new Policy();
        return this;
    }

    public async Task<PolicyBuilder> LoadById(long? value, params string[] includes)
    {
        var includesDict = includes.ToDictionary(include => include, _ => true);
        return await LoadById(value, includesDict);
    }

    private IQueryable<Policy> ApplyIncludes(IQueryable<Policy> query)
    {
        foreach (var include in _requestedIncludes.Where(x => x.Value))
        {
            query = include.Key switch
            {
                "AdditionalValues" => query.Include(p => p.AdditionalValues),
                
                "PolicyHolderPolicies" => query
                    .Include(p => p.PolicyHolderPolicies)
                        .ThenInclude(php => php.PolicyHolder),
                
                "PolicyHolderPolicies.WithPeople" => query
                    .Include(p => p.PolicyHolderPolicies)
                        .ThenInclude(php => php.PolicyHolder)
                    .Include(p => p.PolicyHolderPolicies)
                        .ThenInclude(php => php.PolicyHolderPeople)
                            .ThenInclude(phpp => phpp.Person),
                
                "PolicyHolderPolicies.Full" => query
                    .Include(p => p.PolicyHolderPolicies)
                        .ThenInclude(php => php.PolicyHolder)
                    .Include(p => p.PolicyHolderPolicies)
                        .ThenInclude(php => php.PolicyHolderPeople)
                            .ThenInclude(phpp => phpp.Person)
                    .Include(p => p.PolicyHolderPolicies)
                        .ThenInclude(php => php.PolicyHolderPeople)
                            .ThenInclude(phpp => phpp.ContactPerson),
                
                "PolicyRestrictionLinks" => query.Include(p => p.PolicyRestrictionLinks),
                
                "PolicyRiskCarriers" => query.Include(p => p.PolicyRiskCarriers),
                
                _ => query
            };
        }
        return query;
    }

    // Fluent methods to request specific includes
    public PolicyBuilder WithAdditionalValues() => WithInclude("AdditionalValues");
    public PolicyBuilder WithPolicyHolders() => WithInclude("PolicyHolderPolicies");
    public PolicyBuilder WithPolicyHoldersAndPeople() => WithInclude("PolicyHolderPolicies.WithPeople");
    public PolicyBuilder WithFullPolicyHolders() => WithInclude("PolicyHolderPolicies.Full");
    public PolicyBuilder WithRestrictionLinks() => WithInclude("PolicyRestrictionLinks");
    public PolicyBuilder WithRiskCarriers() => WithInclude("PolicyRiskCarriers");

    private PolicyBuilder WithInclude(string includePath)
    {
        _requestedIncludes[includePath] = true;
        return this;
    }
} is it clean and solid principle?

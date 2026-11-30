using ClosedHierarchy.v2;

var officeAgent = new OfficeAgent
{
    DateOfBirth = new DateOnly(1980, 1, 1), FullNames = "Eve MoneyPenny"
};

var fieldAgent = new FieldAgent
{
    DateOfBirth = new DateOnly(1950, 1, 1), FullNames = "James Bond", Posting = "Prague",
};

var specializedAgent = new SpecialistAgent
{
    DateOfBirth = new DateOnly(1950, 1, 1), FullNames = "James Bond", Speciality = "Communications",
};


Agent[] agents = [officeAgent, fieldAgent, specializedAgent];

foreach (var agent in agents)
{
    var greeting = agent switch
    {
        FieldAgent s => $"Hi {s.FullNames}, is a field agent, posted to {s.Posting}",
        OfficeAgent => $"Hello {agent.FullNames}, is an office agent",
    };
    Console.WriteLine(greeting);
}
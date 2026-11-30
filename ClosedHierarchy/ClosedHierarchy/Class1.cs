namespace ClosedHierarchy
{
    // namespace v1
    // {
    //     public abstract record Agent
    //     {
    //         public required string FullNames { get; init; }
    //         public required DateOnly DateOfBirth { get; init; }
    //     }
    //
    //     public record OfficeAgent : Agent
    //     {
    //     }
    //
    //     public record FieldAgent : Agent
    //     {
    //         public required string Posting { get; init; }
    //     }
    // }

    namespace v2
    {
        public closed record Agent
        {
            public required string FullNames { get; init; }
            public required DateOnly DateOfBirth { get; init; }
        }

        public record OfficeAgent : Agent
        {
        }

        public record FieldAgent : Agent
        {
            public required string Posting { get; init; }
        }

        public record SpecialistAgent : Agent
        {
            public required string Speciality { get; init; }
        }
    }
}
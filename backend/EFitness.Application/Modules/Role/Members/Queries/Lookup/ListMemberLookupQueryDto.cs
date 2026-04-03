namespace EFitness.Application.Modules.Role.Members.Queries.Lookup
{
    public sealed class ListMemberLookupQueryDto
    {
        public int MemberId { get; init; }
        public string FullName { get; init; } = null!;
    }
}
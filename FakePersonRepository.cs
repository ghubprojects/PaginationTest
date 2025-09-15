namespace PaginationTest;

public interface IPersonRepository
{
    PaginateData<Person> GetPaged(int page, int pageSize);
}

public class FakePersonRepository : IPersonRepository
{
    private readonly List<Person> _all;

    public FakePersonRepository()
    {
        _all = Enumerable.Range(1, 123).Select(x => new Person
        {
            Id = x,
            Name = $"Person {x}",
            Age = 18 + (x % 30)
        }).ToList();
    }

    public PaginateData<Person> GetPaged(int page, int pageSize)
    {
        int totalCount = _all.Count;
        int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        if (page < 1)
            page = 1;
        if (page > totalPages)
            page = totalPages;

        var items = _all.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return new PaginateData<Person>
        {
            Items = items,
            CurrentPage = page,
            TotalPages = totalPages,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}

using Assignment2AutoMapperMappingForPersonType.Entities;

namespace Assignment2AutoMapperMappingForPersonType.Repositories
{
	public interface IPersonTypeRepository
	{
		IEnumerable<PersonType> Search(string searchText);
	}

	public class PersonTypeRepository : IPersonTypeRepository
	{
		private readonly List<PersonType> _personTypes = new()
		{
			new PersonType { Id = 1, Name = "Employee" },
			new PersonType { Id = 2, Name = "Contractor" },
			new PersonType { Id = 3, Name = "Manager" },
			new PersonType { Id = 4, Name = "Executive" }
		};

		public IEnumerable<PersonType> Search(string searchText)
		{
			return _personTypes
				.Where(p => p.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase))
				.ToList();
		}
	}
}

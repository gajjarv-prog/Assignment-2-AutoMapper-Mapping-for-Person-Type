using Assignment2AutoMapperMappingForPersonType.Mapping;
using Assignment2AutoMapperMappingForPersonType.Models;
using Assignment2AutoMapperMappingForPersonType.Repositories;

namespace Assignment2AutoMapperMappingForPersonType.Services
{
	public interface IPersonTypeService
	{
		IEnumerable<PersonTypeView> Search(string searchText);
	}

	public class PersonTypeService : IPersonTypeService
	{
		private readonly IPersonTypeRepository _repository;

		public PersonTypeService(IPersonTypeRepository repository)
		{
			_repository = repository;
		}

		public IEnumerable<PersonTypeView> Search(string searchText)
		{
			var entities = _repository.Search(searchText);
			return PersonTypeMapper.ToViewList(entities);
		}
	}
}

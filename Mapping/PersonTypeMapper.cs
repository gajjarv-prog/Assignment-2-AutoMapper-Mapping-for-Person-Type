using Assignment2AutoMapperMappingForPersonType.Entities;
using Assignment2AutoMapperMappingForPersonType.Models;

namespace Assignment2AutoMapperMappingForPersonType.Mapping
{
	public static class PersonTypeMapper
	{
		public static PersonTypeView ToView(PersonType entity)
		{
			if (entity == null) return null;

			return new PersonTypeView
			{
				Id = entity.Id,
				Name = entity.Name
			};
		}

		public static IEnumerable<PersonTypeView> ToViewList(IEnumerable<PersonType> entities)
		{
			return entities.Select(ToView);
		}
	}
}

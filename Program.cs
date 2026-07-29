using Assignment2AutoMapperMappingForPersonType.Repositories;
using Assignment2AutoMapperMappingForPersonType.Services;

IPersonTypeRepository repository = new PersonTypeRepository();
IPersonTypeService service = new PersonTypeService(repository);

Console.Write("Enter search text: ");
string searchText = Console.ReadLine();

var results = service.Search(searchText);

Console.WriteLine();
if (!results.Any())
{
	Console.WriteLine("No PersonTypeView results found.");
}
else
{
	foreach (var view in results)
	{
		Console.WriteLine($"PersonTypeView -> Id: {view.Id}, Name: {view.Name}");
	}
}
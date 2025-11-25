using MongoDB.Bson;

namespace MongoDB_Demo;

public class Person
{
    public ObjectId Id { get; set; }
    public string LastName { get; set; }
    public string FirstName { get; set; }
    public Dictionary<string, List<string>> Contacts { get; set; }
}
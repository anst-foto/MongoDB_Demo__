using MongoDB_Demo;
using MongoDB.Bson;
using MongoDB.Driver;

var constants = new Dictionary<ConstantsType, string>()
{
    {ConstantsType.DataBase, "university_db"},
    {ConstantsType.Collection, "students"},
};

var client = new MongoClient("mongodb://localhost:27017");
var db = client.GetDatabase(constants[ConstantsType.DataBase]);
var studentsCollection = db.GetCollection<Student>(constants[ConstantsType.Collection]);
/*students.InsertOne(new Student()
{
    LastName = "Starinin",
    FirstName = "Andrey",
    Faculty = "SoftDev",
    Contacts = new Dictionary<string, List<string>>() 
        {{"mobile", ["+79042144491", "+74732575755"]}}
});*/
var builder = Builders<Student>.Filter;
const string name = nameof(Student.LastName);
var filter = builder.Eq(name, "Starinin");
//var filter = new BsonDocument {{"LastName", "Starinin"}};
var students = studentsCollection.Find(filter).ToList();
foreach (var student in students)
{
    Console.WriteLine($"{student.LastName} {student.Faculty}");
    foreach (var (key, value) in student.Contacts)
    {
        Console.WriteLine($"{key}: {string.Join(", ", value)}");
    }
}

// END PROGRAM

file enum ConstantsType
{
    DataBase,
    Collection
}

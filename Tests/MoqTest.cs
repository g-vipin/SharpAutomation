using Moq;
using Bogus;

public interface IUserRepository
{
    Task<User> GetUserDetailAsync(int id);
}

public class User
{
    public string? Name { get; set;}
    public int Age { get; set;}    
}

class UserHelper : IUserRepository
{
    public async Task<User> GetUserDetailAsync(int id)
    {
        if ( id < 0)
        {
            throw new InvalidOperationException($"Invalid User Key {id}");
        }

        var faker = new Faker();
        return new User
        {
            Name = faker.Name.FullName(),
            Age = faker.Random.Int(18,50)        
        };
    }

}

public class MoqTest
{
   [Test]
    public async Task GetUser()
    {
        var container = new Mock<IUserRepository>();

        // Arrange

        container
        .Setup(m => m.GetUserDetailAsync(1))
        .ReturnsAsync( new User { Name = "Vipin", Age = 38});

        // Act
        var result = await container.Object.GetUserDetailAsync(1);

        // Assert
        Assert.That(result.Name, Is.EqualTo("Vipin"));
        Assert.That(result.Age, Is.EqualTo(38));
}
}
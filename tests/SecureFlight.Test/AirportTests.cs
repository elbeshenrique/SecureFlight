using System.Threading.Tasks;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Moq;
using SecureFlight.Core.Entities;
using SecureFlight.Core.Interfaces;
using SecureFlight.Infrastructure.Repositories;
using Xunit;

namespace SecureFlight.Test;

public class AirportTests
{
    public AirportTests()
    {
        // var webApplicationFactory = new WebApplicationFactory<Program>();
    }
    
    [Fact]
    public async Task Update_Succeeds()
    {
        //Arrange
        SecureFlightDatabaseTestContext testingContext = new();
        testingContext.CreateDatabase();
        BaseRepository<Airport> repository = new(testingContext);
        Mock<IRepository<Airport>> mockRepository = new();
        //TODO: Add test code here
        //Act
        
            
        //Assert
            
        testingContext.DisposeDatabase();
    }
}
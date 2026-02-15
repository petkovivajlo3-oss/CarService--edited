
using CarService.Domain;
namespace CarService.Infrastructure;
public class CarRepository
{
    public Task Add(Car car) => Task.CompletedTask;
}


using CarService.Domain;
namespace CarService.Application;
public interface ICarService
{
    Task<Car> AddCar(Car car);
}

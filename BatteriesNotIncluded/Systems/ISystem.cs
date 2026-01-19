using BatteriesNotIncluded.Managers;

namespace BatteriesNotIncluded.Systems;

public interface ISystem
{
    public void Run(DeviceManager manager);
}

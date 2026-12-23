namespace sharp_emu.Core;

public interface IEmulationDevice
{
    void Step();
    void Execute();
}
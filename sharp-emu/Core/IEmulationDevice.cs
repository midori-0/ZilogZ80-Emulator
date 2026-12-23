namespace ZilogZ80_Emulator;

public interface IEmulationDevice
{
    void Step();
    void Execute();
}
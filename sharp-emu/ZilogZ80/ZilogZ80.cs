using sharp_emu.Core;
using sharp_emu.ZilogZ80.Memory;

namespace sharp_emu.ZilogZ80;

public class ZilogZ80 : IEmulationDevice
{
    private MemorySet _mem;
    private ControlUnit _cu;

    public void Step()
    {
        throw new NotImplementedException();
    }
    public void Execute()
    {
        throw new NotImplementedException();
    }
}
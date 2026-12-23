namespace sharp_emu.ZilogZ80.Memory;

public struct Ram
{
    // maximum size 64kb
    private byte[] ram;

    public byte GetByteAtAddress(short address)
    {
        return ram[address];
    }
    
    public void SetByteAtAddress(short address, byte data)
    {
        ram[address] = data;
    }
}
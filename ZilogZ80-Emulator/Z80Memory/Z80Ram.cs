namespace ZilogZ80_Emulator;

public struct Z80Ram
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
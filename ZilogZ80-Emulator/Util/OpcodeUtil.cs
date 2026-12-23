namespace ZilogZ80_Emulator.Util;

public static class OpcodeUtil
{
    private const byte LeftmostReg = 0b00111000;
    private const byte RightmostReg = 0b00000111;

    public static Z80RegisterKind GetLeftmostRegister(byte opcode)
    {
        return (byte)((LeftmostReg & opcode) >> 3);
    }

    public static Z80RegisterKind GetRightmostRegister(byte opcode)
    {
        return (byte)(RightmostReg & opcode);
    }
}
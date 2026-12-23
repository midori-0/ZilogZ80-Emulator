using sharp_emu.Core;
using sharp_emu.ZilogZ80.Memory;

namespace sharp_emu.ZilogZ80.Util;

public static class OpcodeUtil
{
    private const byte LeftmostReg = 0b00111000;
    private const byte RightmostReg = 0b00000111;

    public static RegisterKind GetLeftmostRegister(byte opcode)
    {
        return GetZ80RegisterKindFromByte((byte)((LeftmostReg & opcode) >> 3));
    }

    public static RegisterKind GetRightmostRegister(byte opcode)
    {
        return GetZ80RegisterKindFromByte((byte)(RightmostReg & opcode));
    }
    
    private static RegisterKind GetZ80RegisterKindFromByte(byte regId)
    {
        switch (regId)
        {
            case 0b00000111: return RegisterKind.A;
            case 0b00000000: return RegisterKind.B;
            case 0b00000001: return RegisterKind.C;
            case 0b00000010: return RegisterKind.D;
            case 0b00000011: return RegisterKind.E;
            case 0b00000100: return RegisterKind.H;
            case 0b00000101: return RegisterKind.L;
        }

        throw new RegisterNotFoundException($"Invalid register ID {regId}");
    }
}
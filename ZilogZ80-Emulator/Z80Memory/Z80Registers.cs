namespace ZilogZ80_Emulator;

/* Registers:
    Byte:
        A, B, C, D, E, H, L,
        F, I, R
    Short:
        IX, IY,
        SP, PC
*/
public enum Z80RegisterKind
{
    A=0, B=1, C=2, D=3, E=4, H=5, L=6,
    F=7, I=8, R=9,
    
    IX=10, XY=11,
    SP=12, PC=13
}

public struct Z80Registers
{
    private const int RegCount = 14; 
    private byte[] _regs;
    
    // TODO: Interrupt Enable
    // TODO: Interrupt Mode

    public Z80Registers() { _regs = new byte[RegCount]; }

    public void SetRegisterValue(Z80RegisterKind reg, byte data)
    {
        _regs[(int)reg] = data;
    }
    
    public byte GetRegisterValue(Z80RegisterKind reg)
    {
        return _regs[(int)reg];
    }

    public void SetRegisterToRegister(Z80RegisterKind regTo, byte regFrom)
    {
        SetRegisterValue(regTo, GetRegisterValue(regTo));
    }

    public short GetRegisterPairValue(Z80RegisterKind highReg, Z80RegisterKind lowReg)
    {
        return (short)(
            (short)(
                ((short)GetRegisterValue(highReg)) << 8)
            | ((short)GetRegisterValue(lowReg)));
    }
    
    private Z80RegisterKind GetZ80RegisterKindFromByte(byte regId)
    {
        switch (regId)
        {
            case 0b00000111: return Z80RegisterKind.A;
            case 0b00000000: return Z80RegisterKind.B;
            case 0b00000001: return Z80RegisterKind.C;
            case 0b00000010: return Z80RegisterKind.D;
            case 0b00000011: return Z80RegisterKind.E;
            case 0b00000100: return Z80RegisterKind.H;
            case 0b00000101: return Z80RegisterKind.L;
        }

        throw new RegisterNotFoundException($"Invalid register ID {regId}");
    }
}
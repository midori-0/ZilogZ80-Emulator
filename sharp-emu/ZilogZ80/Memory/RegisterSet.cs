namespace sharp_emu.ZilogZ80.Memory;

public enum RegisterKind
{
    A=0, B=1, C=2, D=3, E=4, H=5, L=6,
    F=7, I=8, R=9,
    
    IX=10, IY=11,
    SP=12, PC=13
}

public struct RegisterSet
{
    private const int RegCount = 14; 
    private byte[] _regs;
    
    // TODO: Interrupt Enable
    // TODO: Interrupt Mode

    public RegisterSet() { _regs = new byte[RegCount]; }

    public void SetRegisterValue(RegisterKind register, byte data)
    {
        _regs[(int)register] = data;
    }
    
    public byte GetRegisterValue(RegisterKind register)
    {
        return _regs[(int)register];
    }

    public void SetRegisterToRegister(RegisterKind registerTo, RegisterKind registerFrom)
    {
        SetRegisterValue(registerTo, GetRegisterValue(registerTo));
    }

    public short GetRegisterPairValue(RegisterKind highRegister, RegisterKind lowRegister)
    {
        return (short)(
                    (short)(
                    ((short)GetRegisterValue(highRegister)) << 8)
                    | ((short)GetRegisterValue(lowRegister)));
    }

    public void CopyRegisterValueFromTo(RegisterKind regToCopy, RegisterKind regToSet)
    {
        SetRegisterValue(regToSet, GetRegisterValue(regToCopy));
    }
}
using sharp_emu.ZilogZ80.Memory;
using sharp_emu.ZilogZ80.Util;

namespace sharp_emu.ZilogZ80;

public class ControlUnit
{
    private MemorySet _mem;
    
    // 0 0 0 0 0 0 0 0
    void NOP() {}
    
    // 0 1 [r] [r']
    // r <- r'
    void LD_RtoR(byte opcode)
    {
        RegisterKind leftRegister = OpcodeUtil.GetLeftmostRegister(opcode);
        RegisterKind rightRegister = OpcodeUtil.GetRightmostRegister(opcode);
        
        _mem.Regs.SetRegisterToRegister(
            registerTo: leftRegister, 
            registerFrom: rightRegister
        );
    }
    
    // 0 0 [r] 1 1 0
    // r <- n
    void LD_NtoR(byte opcode, byte data)
    {
        RegisterKind leftRegister = OpcodeUtil.GetLeftmostRegister(opcode);
        _mem.Regs.SetRegisterValue(leftRegister, data);
    }
    
    // 0 1 [r] 1 1 0
    // r <- (HL)
    void LD_HLtoR(byte opcode)
    {
        RegisterKind leftRegister = OpcodeUtil.GetLeftmostRegister(opcode);
        short address = _mem.Regs.GetRegisterPairValue(RegisterKind.H, RegisterKind.L);

        byte data = _mem.Ram.GetByteAtAddress(address);
        _mem.Regs.SetRegisterValue(leftRegister, data);
    }
    
    // 1 1 0 1 1 1 0 1
    // 0 1 [r] 1 1 0
    // r <- (IX+d)
    void LD_IXplusDtoR(short opcode)
    {
        short address = (short)(_mem.Regs.GetRegisterValue(RegisterKind.IX) + 
                         _mem.Regs.GetRegisterValue(RegisterKind.D));
        byte data = _mem.Ram.GetByteAtAddress(address);
        
        // TODO: Check if high byte is dropped
        RegisterKind leftRegister = OpcodeUtil.GetLeftmostRegister((byte)opcode);
        _mem.Regs.SetRegisterValue(leftRegister, data);
    }
    
    // 1 1 1 1 1 1 1 1
    // 0 1 [r] 1 1 0
    // r <- (IY+d)
    void LD_IYplusDtoR(short opcode)
    {
        short address = (short)(_mem.Regs.GetRegisterValue(RegisterKind.IY) + 
                                _mem.Regs.GetRegisterValue(RegisterKind.D));
        byte data = _mem.Ram.GetByteAtAddress(address);
        
        // TODO: Check if high byte is dropped
        RegisterKind leftRegister = OpcodeUtil.GetLeftmostRegister((byte)opcode);
        _mem.Regs.SetRegisterValue(leftRegister, data);
    }
    
    // 0 1 1 1 0 [r]
    // (HL) <- r
    void LD_rToHL(byte opcode)
    {
        byte data = _mem.Regs.GetRegisterValue(
            OpcodeUtil.GetRightmostRegister(opcode)
        );
        
        short address = _mem.Regs.GetRegisterPairValue(RegisterKind.H, RegisterKind.L);
        
        _mem.Ram.SetByteAtAddress(address, data);
    }
}
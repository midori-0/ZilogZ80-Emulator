using ZilogZ80_Emulator.Util;

namespace ZilogZ80_Emulator;

/* INSTRUCTIONS
    // Regular
    NOP, LD, INC, DEC, RLCA, ADD, EX, RRCA, DJNZ, RLA, JR, RRA,
    DAA, CPL, SCF, CCF, HALT, ADC, SUB, SBC, AND, XOR, OR, CP,
    RET, POP, JP, CALL, PUSH, RST, CBPre, OUT, EXX, IN, IXOvrd,
    EDPre, DI, EI, IYOvrd,
    
    // ED Prefixed
    NEG, RETN, IM, RETI, RRD, RLD, LDI, LDIR, LDD, LDDR, CPI,
    CPIR, CPD, CPDR, INI, INIR, IND, INDR, OUTI, OTIR, OUTD, OTDR,
    
    // CB Prefixed
    RLC, RRC, RL, RR, SLA, SRA, SRL, BIT, RES, SET
*/

public class Z80ControlUnit
{
    private Z80Memory mem;
    
    // 0 0 0 0 0 0 0 0
    void NOP() {}
    
    // 0 1 [r] [r']
    // r <- r'
    void LD_RtoR(byte opcode)
    {
        Z80RegisterKind leftReg = OpcodeUtil.GetLeftmostRegister(opcode);
        Z80RegisterKind rightReg = OpcodeUtil.GetRightmostRegister(opcode);
        
        mem.Regs.SetRegisterToRegister(
            regTo: leftReg, 
            regFrom: rightReg
        );
    }
    
    // 0 0 [r] 1 1 0
    // r <- n
    void LD_NtoR(byte opcode, byte data)
    {
        Z80RegisterKind leftReg = OpcodeUtil.GetLeftmostRegister(opcode);
        mem.Regs.SetRegisterValue(leftReg, data);
    }
    
    // 0 1 [r] 1 1 0
    // r <- (HL)
    void LD_HLtoR(byte opcode)
    {
        Z80RegisterKind leftReg = OpcodeUtil.GetLeftmostRegister(opcode);
        short address = mem.Regs.GetRegisterPairValue(GPH, GPL);

        byte data = mem.Ram.GetByteAtAddress(address);
        mem.Regs.SetRegisterValue(leftReg, data);
    }
    
    // 1 1 0 1 1 1 0 1
    // 0 1 [r] 1 1 0
    // r <- (IX+d)
    void LD_IXplusDtoR()
    {
        short address = mem.Regs.GetRegisterValue()
    }
    
    // 1 1 1 1 1 1 1 1
    // 0 1 [r] 1 1 0
    // r <- (IY+d)
    void LD_IYplusDtoR()
    {
        
    }
    
    // 0 1 1 1 0 [r]
    // (HL) <- r
    void LD_rToHL(byte opcode)
    {
        byte data = mem.Regs.GetRegisterValue(
            OpcodeUtil.GetRightmostRegister(opcode)
        );
        
        short address = mem.Regs.GetRegisterPairValue(GPH, GPL);
        
        mem.Ram.SetByteAtAddress(address, data);
    }
}
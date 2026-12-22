using System.Runtime.InteropServices;

namespace ZilogZ80_Emulator;

public enum InstructionKind
{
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
}

public struct Instruction
{
    private InstructionKind _opcode;
    private byte[]? _data;

    private static Instruction MakeInstruction(InstructionKind kind, byte[]? bytes)
    {
        return new Instruction { _opcode = kind, _data = bytes };
    }
    
    private static Instruction MakeInstruction(InstructionKind kind)
    {
        return MakeInstruction(kind, null);
    }
    
    public static Instruction FromByteArray(byte[] bytes)
    {
        switch (/* opcode */ bytes[0])
        {
            case 0x0: { return MakeInstruction(InstructionKind.NOP); }
            
        }
    }
}
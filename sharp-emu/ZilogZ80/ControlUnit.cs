using System.Reflection.Metadata.Ecma335;
using sharp_emu.ZilogZ80.Memory;
using sharp_emu.ZilogZ80.Util;
using static sharp_emu.ZilogZ80.Memory.RegisterKind;

namespace sharp_emu.ZilogZ80;

public class ControlUnit
{
    private RegisterSet _regs;
    private Ram _ram;

    public ControlUnit(MemorySet mem)
    {
        _regs = mem.Regs;
        _ram = mem.Ram;
    }

    private void LoadIntoRegister(RegisterKind regToCopy, RegisterKind regToSet)
    {
        _regs.CopyRegisterValueFromTo(regToCopy, regToSet);
    }

    private void LoadIntoRegister(RegisterKind regToSet, byte data)
    {
        _regs.SetRegisterValue(regToSet, data);
    }
    
    private void LoadIntoAddress(RegisterKind highAddressReg, RegisterKind lowAddressReg, RegisterKind regToCopy)
    {
        short address = _regs.GetRegisterPairValue(highAddressReg, lowAddressReg);
        byte data = _regs.GetRegisterValue(regToCopy);
        _ram.SetByteAtAddress(address, data);
    }
    
    private void LoadIntoAddress(RegisterKind regBase, byte addend, RegisterKind regToCopy)
    {
        short address = (short)(_regs.GetRegisterValue(regBase) + addend);
        byte data = _regs.GetRegisterValue(regToCopy);
        _ram.SetByteAtAddress(address, data);
    }

    private void LoadIntoRegister(RegisterKind highAddressReg, RegisterKind lowAddressReg, RegisterKind regToSet)
    {
        short address = _regs.GetRegisterPairValue(highAddressReg, lowAddressReg);
        byte data = _ram.GetByteAtAddress(address);
        _regs.SetRegisterValue(regToSet, data);
    }

    private void LoadIntoRegister(RegisterKind regBase, byte addend, RegisterKind regToSet)
    {
        short address = (short)(_regs.GetRegisterValue(regBase) + addend);
        byte data = _ram.GetByteAtAddress(address);
        _regs.SetRegisterValue(regToSet, data);
    }

    public void Execute(byte[] instruction)
    {
        switch (instruction[0])
        {
            case 0b0: { break; }
            case 0b1: {}
            case 0b10: {}
            case 0b11: {}
            case 0b100: {}
            case 0b101: {}
            case 0b110: /* B <- n */ { LoadIntoRegister(B, instruction[1]); break; }
            case 0b111: {}
            case 0b1000: {}
            case 0b1001: {}
            case 0b1010: {}
            case 0b1011: {}
            case 0b1100: {}
            case 0b1101: {}
            case 0b1110: /* C <- n */ { LoadIntoRegister(C, instruction[1]); break; }
            case 0b1111: {}
            case 0b10000: {}
            case 0b10001: {}
            case 0b10010: {}
            case 0b10011: {}
            case 0b10100: {}
            case 0b10101: {}
            case 0b10110: /* D <- n */ { LoadIntoRegister(D, instruction[1]); break; }
            case 0b10111: {}
            case 0b11000: {}
            case 0b11001: {}
            case 0b11010: {}
            case 0b11011: {}
            case 0b11100: {}
            case 0b11101: {}
            case 0b11110: /* E <- n */ { LoadIntoRegister(E, instruction[1]); break; }
            case 0b11111: {}
            case 0b100000: {}
            case 0b100001: {}
            case 0b100010: {}
            case 0b100011: {}
            case 0b100100: {}
            case 0b100101: {}
            case 0b100110: /* H <- n */ { LoadIntoRegister(H, instruction[1]); break; }
            case 0b100111: {}
            case 0b101000: {}
            case 0b101001: {}
            case 0b101010: {}
            case 0b101011: {}
            case 0b101100: {}
            case 0b101101: {}
            case 0b101110: /* L <- n */ { LoadIntoRegister(L, instruction[1]); break; }
            case 0b101111: {}
            case 0b110000: {}
            case 0b110001: {}
            case 0b110010: {}
            case 0b110011: {}
            case 0b110100: {}
            case 0b110101: {}
            case 0b110110: {}
            case 0b110111: {}
            case 0b111000: {}
            case 0b111001: {}
            case 0b111010: {}
            case 0b111011: {}
            case 0b111100: {}
            case 0b111101: {}
            case 0b111110: /* A <- n */ { LoadIntoRegister(A, instruction[1]); break; }
            case 0b111111: {}
            case 0b1000000: {}
            case 0b1000001: /* B <- C */ { LoadIntoRegister(C, B); break; }
            case 0b1000010: /* B <- D */ { LoadIntoRegister(D, B); break; }
            case 0b1000011: /* B <- E */ { LoadIntoRegister(E, B); break; }
            case 0b1000100: /* B <- H */ { LoadIntoRegister(H, B); break; }
            case 0b1000101: /* B <- L */ { LoadIntoRegister(L, B); break; }
            case 0b1000110: /* B <- (HL) */ { LoadIntoRegister(H, L, B); break; }
            case 0b1000111: /* B <- A */ { LoadIntoRegister(A, B); break; }
            case 0b1001000: /* C <- B */ { LoadIntoRegister(B, C); break; }
            case 0b1001001: {} // C <- C?
            case 0b1001010: /* C <- D */ { LoadIntoRegister(D, C); break; }
            case 0b1001011: /* C <- E */ { LoadIntoRegister(E, C); break; }
            case 0b1001100: /* C <- H */ { LoadIntoRegister(H, C); break; }
            case 0b1001101: /* C <- L */ { LoadIntoRegister(L, C); break; }
            case 0b1001110: /* C <- (HL) */ { LoadIntoRegister(H, L, C); break; }
            case 0b1001111: /* C <- A */ { LoadIntoRegister(A, C); break; }
            case 0b1010000: /* D <- B */ { LoadIntoRegister(B, D); break; }
            case 0b1010001: /* D <- C */ { LoadIntoRegister(C, D); break; }
            case 0b1010010: {} // D <- D?
            case 0b1010011: /* D <- E */ { LoadIntoRegister(E, D); break; }
            case 0b1010100: /* D <- H */ { LoadIntoRegister(H, D); break; }
            case 0b1010101: /* D <- L */ { LoadIntoRegister(L, D); break; }
            case 0b1010110: /* D <- (HL) */ { LoadIntoRegister(H, L, D); break; }
            case 0b1010111: /* D <- A */ { LoadIntoRegister(A, D); break; }
            case 0b1011000: /* E <- B */ { LoadIntoRegister(B, E); break; }
            case 0b1011001: /* E <- C */ { LoadIntoRegister(C, E); break; }
            case 0b1011010: /* E <- D */ { LoadIntoRegister(D, E); break; }
            case 0b1011011: {} // E <- E?
            case 0b1011100: /* E <- H */ { LoadIntoRegister(H, E); break; }
            case 0b1011101: /* E <- L */ { LoadIntoRegister(L, E); break; }
            case 0b1011110: /* E <- (HL) */ { LoadIntoRegister(H, L, E); break; }
            case 0b1011111: /* E <- A */ { LoadIntoRegister(A, E); break; }
            case 0b1100000: /* H <- B */ { LoadIntoRegister(B, H); break; }
            case 0b1100001: /* H <- C */ { LoadIntoRegister(C, H); break; }
            case 0b1100010: /* H <- D */ { LoadIntoRegister(D, H); break; }
            case 0b1100011: /* H <- E */ { LoadIntoRegister(E, H); break; }
            case 0b1100100: {} // H <- H?
            case 0b1100101: /* H <- L */ { LoadIntoRegister(L, H); break; }
            case 0b1100110: /* H <- (HL) */ { LoadIntoRegister(H, L, H); break; }
            case 0b1100111: /* H <- A */ { LoadIntoRegister(A, H); break; }
            case 0b1101000: /* L <- B */ { LoadIntoRegister(B, L); break; }
            case 0b1101001: /* L <- C */ { LoadIntoRegister(C, L); break; }
            case 0b1101010: /* L <- D */ { LoadIntoRegister(D, L); break; }
            case 0b1101011: /* L <- E */ { LoadIntoRegister(E, L); break; }
            case 0b1101100: /* L <- H */ { LoadIntoRegister(H, L); break; }
            case 0b1101101: {} // L <- L?
            case 0b1101110: /* L <- (HL) */ { LoadIntoRegister(H, L, L); break; }
            case 0b1101111: /* L <- A */ { LoadIntoRegister(A, L); break; }
            case 0b1110000: /* (HL) <- B */ { LoadIntoAddress(H, L, B); break; }
            case 0b1110001: /* (HL) <- C */ { LoadIntoAddress(H, L, C); break; }
            case 0b1110010: /* (HL) <- D */ { LoadIntoAddress(H, L, D); break; }
            case 0b1110011: /* (HL) <- E */ { LoadIntoAddress(H, L, E); break; }
            case 0b1110100: /* (HL) <- H */ { LoadIntoAddress(H, L, H); break; }
            case 0b1110101: /* (HL) <- L */ { LoadIntoAddress(H, L, L); break; }
            case 0b1110110: {}
            case 0b1110111: /* (HL) <- A */ { LoadIntoAddress(H, L, A); break; }
            case 0b1111000: /* A <- B */ { LoadIntoRegister(B, A); break; }
            case 0b1111001: /* A <- C */ { LoadIntoRegister(C, A); break; }
            case 0b1111010: /* A <- D */ { LoadIntoRegister(D, A); break; }
            case 0b1111011: /* A <- E */ { LoadIntoRegister(E, A); break; }
            case 0b1111100: /* A <- H */ { LoadIntoRegister(H, A); break; }
            case 0b1111101: /* A <- L */ { LoadIntoRegister(L, A); break; }
            case 0b1111110: /* A <- (HL) */ { LoadIntoRegister(H, L, A); break; }
            case 0b1111111: {} // A <- A?
            case 0b10000000: {}
            case 0b10000001: {}
            case 0b10000010: {}
            case 0b10000011: {}
            case 0b10000100: {}
            case 0b10000101: {}
            case 0b10000110: {}
            case 0b10000111: {}
            case 0b10001000: {}
            case 0b10001001: {}
            case 0b10001010: {}
            case 0b10001011: {}
            case 0b10001100: {}
            case 0b10001101: {}
            case 0b10001110: {}
            case 0b10001111: {}
            case 0b10010000: {}
            case 0b10010001: {}
            case 0b10010010: {}
            case 0b10010011: {}
            case 0b10010100: {}
            case 0b10010101: {}
            case 0b10010110: {}
            case 0b10010111: {}
            case 0b10011000: {}
            case 0b10011001: {}
            case 0b10011010: {}
            case 0b10011011: {}
            case 0b10011100: {}
            case 0b10011101: {}
            case 0b10011110: {}
            case 0b10011111: {}
            case 0b10100000: {}
            case 0b10100001: {}
            case 0b10100010: {}
            case 0b10100011: {}
            case 0b10100100: {}
            case 0b10100101: {}
            case 0b10100110: {}
            case 0b10100111: {}
            case 0b10101000: {}
            case 0b10101001: {}
            case 0b10101010: {}
            case 0b10101011: {}
            case 0b10101100: {}
            case 0b10101101: {}
            case 0b10101110: {}
            case 0b10101111: {}
            case 0b10110000: {}
            case 0b10110001: {}
            case 0b10110010: {}
            case 0b10110011: {}
            case 0b10110100: {}
            case 0b10110101: {}
            case 0b10110110: {}
            case 0b10110111: {}
            case 0b10111000: {}
            case 0b10111001: {}
            case 0b10111010: {}
            case 0b10111011: {}
            case 0b10111100: {}
            case 0b10111101: {}
            case 0b10111110: {}
            case 0b10111111: {}
            case 0b11000000: {}
            case 0b11000001: {}
            case 0b11000010: {}
            case 0b11000011: {}
            case 0b11000100: {}
            case 0b11000101: {}
            case 0b11000110: {}
            case 0b11000111: {}
            case 0b11001000: {}
            case 0b11001001: {}
            case 0b11001010: {}
            case 0b11001011: {}
            case 0b11001100: {}
            case 0b11001101: {}
            case 0b11001110: {}
            case 0b11001111: {}
            case 0b11010000: {}
            case 0b11010001: {}
            case 0b11010010: {}
            case 0b11010011: {}
            case 0b11010100: {}
            case 0b11010101: {}
            case 0b11010110: {}
            case 0b11010111: {}
            case 0b11011000: {}
            case 0b11011001: {}
            case 0b11011010: {}
            case 0b11011011: {}
            case 0b11011100: {}
            case 0b11011101:
            {
                byte addend = instruction[2];
                switch (instruction[1])
                {
                    case 0b01000110: /* B <- (IX+d) */ { LoadIntoRegister(IX, addend, B); break; }
                    case 0b01001110: /* C <- (IX+d) */ { LoadIntoRegister(IX, addend, C); break; }
                    case 0b01010110: /* D <- (IX+d) */ { LoadIntoRegister(IX, addend, B); break; }
                    case 0b01011110: /* E <- (IX+d) */ { LoadIntoRegister(IX, addend, E); break; }
                    case 0b01100110: /* H <- (IX+d) */ { LoadIntoRegister(IX, addend, H); break; }
                    case 0b01101110: /* L <- (IX+d) */ { LoadIntoRegister(IX, addend, L); break; }
                    case 0b01111110: /* A <- (IX+d) */ { LoadIntoRegister(IX, addend, A); break; }
                    
                    case 0b01110000: /* (IX+d) <- B */ { LoadIntoAddress(IX, addend, B); break; }
                    case 0b01110001: /* (IX+d) <- C */ { LoadIntoAddress(IX, addend, C); break; }
                    case 0b01110010: /* (IX+d) <- C */ { LoadIntoAddress(IX, addend, D); break; }
                    case 0b01110011: /* (IX+d) <- C */ { LoadIntoAddress(IX, addend, E); break; }
                    case 0b01110100: /* (IX+d) <- C */ { LoadIntoAddress(IX, addend, H); break; }
                    case 0b01110101: /* (IX+d) <- C */ { LoadIntoAddress(IX, addend, L); break; }
                    case 0b01110111: /* (IX+d) <- C */ { LoadIntoAddress(IX, addend, A); break; }
                }
            }
            case 0b11011110: {}
            case 0b11011111: {}
            case 0b11100000: {}
            case 0b11100001: {}
            case 0b11100010: {}
            case 0b11100011: {}
            case 0b11100100: {}
            case 0b11100101: {}
            case 0b11100110: {}
            case 0b11100111: {}
            case 0b11101000: {}
            case 0b11101001: {}
            case 0b11101010: {}
            case 0b11101011: {}
            case 0b11101100: {}
            case 0b11101101: {}
            case 0b11101110: {}
            case 0b11101111: {}
            case 0b11110000: {}
            case 0b11110001: {}
            case 0b11110010: {}
            case 0b11110011: {}
            case 0b11110100: {}
            case 0b11110101: {}
            case 0b11110110: {}
            case 0b11110111: {}
            case 0b11111000: {}
            case 0b11111001: {}
            case 0b11111010: {}
            case 0b11111011: {}
            case 0b11111100: {}
            case 0b11111101:
            {
                byte addend = instruction[2];
                switch (instruction[1])
                {
                    case 0b01000110: /* B <- (IY+d) */ { LoadIntoRegister(IY, addend, B); break; }
                    case 0b01001110: /* C <- (IY+d) */ { LoadIntoRegister(IY, addend, C); break; }
                    case 0b01010110: /* D <- (IY+d) */ { LoadIntoRegister(IY, addend, B); break; }
                    case 0b01011110: /* E <- (IY+d) */ { LoadIntoRegister(IY, addend, E); break; }
                    case 0b01100110: /* H <- (IY+d) */ { LoadIntoRegister(IY, addend, H); break; }
                    case 0b01101110: /* L <- (IY+d) */ { LoadIntoRegister(IY, addend, L); break; }
                    case 0b01111110: /* A <- (IY+d) */ { LoadIntoRegister(IY, addend, A); break; }
                    
                    case 0b01110000: /* (IY+d) <- B */ { LoadIntoAddress(IY, addend, B); break; }
                    case 0b01110001: /* (IY+d) <- C */ { LoadIntoAddress(IY, addend, C); break; }
                    case 0b01110010: /* (IY+d) <- C */ { LoadIntoAddress(IY, addend, D); break; }
                    case 0b01110011: /* (IY+d) <- C */ { LoadIntoAddress(IY, addend, E); break; }
                    case 0b01110100: /* (IY+d) <- C */ { LoadIntoAddress(IY, addend, H); break; }
                    case 0b01110101: /* (IY+d) <- C */ { LoadIntoAddress(IY, addend, L); break; }
                    case 0b01110111: /* (IY+d) <- C */ { LoadIntoAddress(IY, addend, A); break; }
                }
            }
            case 0b11111110: {}
            case 0b11111111: {}
        }
    }
}
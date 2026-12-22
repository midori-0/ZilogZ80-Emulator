namespace ZilogZ80_Emulator;

struct Z80Registers
{
    // General purpose registers
    byte GPA;
    byte GPB;
    byte GPC;
    byte GPD;
    byte GPE;
    byte GPH;
    byte GPL;
    
    byte Flag; // TODO: Flags needs custom struct

    byte I;
    byte R;
    short IX;
    short IY;
    
    short SP;
    short PC;
    
    // TODO: Interrupt Enable
    // TODO: Interrupt Mode
}

public class ZilogZ80
{
    private Z80Registers regs;
}
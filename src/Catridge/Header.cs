namespace NesEmu.Catridge;

public class Header
{
    public string Magic { get; set; } = "";

    public byte PrgSize { get; init; }
    
    public byte ChrSize { get; init; }
    
    public byte Flags6 { get; init; }
    
    public byte Flags7 { get; init; }

    public int Mapper => (Flags6 >> 4) | (Flags7 & 0xF0);

    public bool HasTrainer => (Flags6 & 0b0000_0100) != 0;
}
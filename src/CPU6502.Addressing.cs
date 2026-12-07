namespace NesEmu;

public partial class Cpu6502
{
    private void Immediate()
    {
        A = Bus.Read(PC);
        PC++;
    }
    
    private void Absolute()
    {
        var lo = Bus.Read(PC);
        PC++;
        var hi = Bus.Read(PC);
        PC++;
        Address = (ushort)(lo | (hi << 8)); // accumulation of lo + hi
    }

    private void Relative()
    {
        var offset = Bus.Read(PC++);
        Address = (ushort)(PC + offset);
    }
}
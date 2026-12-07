namespace NesEmu.Catridge.Mappers;

public class Mapper0
{
    private readonly byte[] _prg;

    public Mapper0(byte[] prgRom)
    {
        _prg = prgRom;
    }

    public byte Read(ushort address)
    {
        if (address < 0x8000)
            throw new Exception("Mapper0 can only red PRG ROM");
        
        var mappedAddress = address - 0x8000;
        
        if(_prg.Length == 0x4000) // 16KB
            mappedAddress %= 0x4000;
        
        return _prg[mappedAddress];
    }
}
using NesEmu.Catridge.Mappers;

namespace NesEmu.Catridge;

public class Bus
{
    private readonly byte[] _ram = new byte[2048];

    private readonly Mapper0 _mapper0;
    
    public Bus(Mapper0 mapper0)
    {
        _mapper0 = mapper0;
    }

    public byte Read(ushort address)
    {
        if (address <= 0x1FFF) // 8191
            return _ram[address & 0x07FF]; // address + 2047 = pointer

        if (address >= 0x8000) // 32768 bytes max reserved for PRG-ROM
            return _mapper0.Read(address); // direct pointer to memory

        // dummy
        return 0;
    }

    public void Write(ushort address, byte value)
    {
        if (address <= 0x1FFF) // 8191
            _ram[address & 0x07FF] = value; // same as before
        
        // rom - readonly
    }
}
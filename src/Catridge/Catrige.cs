using System.Text;

namespace NesEmu.Catridge;

public class Catridge
{
    public Header Header { get; private set; }
    
    public byte[] PrgRom { get; private set; }
    
    public byte[] ChrRom { get; private set; }

    private Catridge(Header header, byte[] prgRom, byte[] chrRom)
    {
        Header = header;
        PrgRom = prgRom;
        ChrRom = chrRom;
    }

    public static Catridge Load(string path)
    {
        using var stream = File.OpenRead(path);
        using var reader = new BinaryReader(stream);
        
        var magicBytes = reader.ReadBytes(4);
        var magic = Encoding.ASCII.GetString(magicBytes);

        if (magic != "NES\u001A")
            throw new Exception("Not valid iNES format");

        var header = new Header()
        {
            Magic = magic,
            PrgSize = reader.ReadByte(),
            ChrSize = reader.ReadByte(),
            Flags6 = reader.ReadByte(),
            Flags7 = reader.ReadByte(),
        };

        reader.ReadBytes(8);

        if (header.HasTrainer)
        {
            reader.ReadBytes(512);
        }

        var prgRomSize = header.PrgSize * 16 * 1024; // 2KB
        var chrRomSize = header.ChrSize * 8 * 1024; // 1KB
        
        var prgRom = reader.ReadBytes(prgRomSize);
        var chrRom = reader.ReadBytes(chrRomSize);

        return new Catridge(header, prgRom, chrRom);
    }
}
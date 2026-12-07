using NesEmu.Catridge;

namespace NesEmu;

[Flags]
public enum ProcessorFlags
{
    Negative = 1 << 7,
    Overflow = 1 << 6,
    Break = 1 << 4,
    Decimal = 1 << 3,
    Interrupt = 1 << 2,
    Zero = 1 << 1,
    Carry = 1
};

public partial class Cpu6502
{
    // registers
    public byte A, /* accumulator */  X, /* x index */  Y; /* y index */

    // program counter
    public ushort PC;

    // stack pointer
    public byte SP;

    // flags
    public byte SR;

    public ushort Address;

    public readonly Bus Bus;

    private readonly Dictionary<byte, Action?[]> _opcodes;

    public Cpu6502(Bus bus)
    {
        _opcodes = new Dictionary<byte, Action?[]>
        {
            [0x78] = [SEI, null],
            [0xD8] = [CLD, null],
            [0xA9] = [LDA, Immediate],
            [0x8D] = [STA, Absolute],
            [0xA2] = [LDX, Immediate],
            [0x9A] = [TXS, null],
            [0xAD] = [LDA, Absolute],
            [0x10] = [BPL, Relative],
            [0x20] = [JSR, Absolute],
            [0x4C] = [JMP, Absolute]
        };
        Bus = bus;
    }

    public void Reset()
    {
        A = X = Y = 0;
        SP = 0xFD;
        SR = 0x34; // standard state after reset

        // reset vector
        var lo = Bus.Read(0xFFFC); // 65532
        var hi = Bus.Read(0xFFFD); // 65533
        
        PC = (ushort)(lo | (hi << 8)); // reset vector
    }

    public void Step()
    {
        var pcBefore = PC;
        var opcode = Bus.Read(PC);
        PC++;

        Console.WriteLine(
            $"{pcBefore:X4}  {opcode:X2}  " +
            $"A:{A:X2} X:{X:X2} Y:{Y:X2} " +
            $"P:{SR:X2} SP:{SP:X2}"
        );

        Execute(opcode);
    }
    
    public void Execute(byte opcode)
    {
        var instructions = _opcodes.GetValueOrDefault(opcode);

        if (instructions is { Length: > 0 })
        {
            // prepare address
            instructions[1]?.Invoke();
            
            // state manipulation
            instructions[0]?.Invoke();
        }
        else
            throw new Exception($"Unknown opcode: {opcode:X2} at {PC - 1:X4}");
    }

    private void Push(byte value)
    {
        Bus.Write((ushort)(0x0100 + SP), value);
        SP--;
    }
    

    private void UpdateZeroAndNegativeFlags(byte value)
    {
        if(value == 0)
            SR |= 0b0000_0010;
        else
            SR &= unchecked((byte)~0b0000_0010);
        
        if((value & 0x80) != 0)
            SR |= 0b1000_0000;
        else
            SR &= unchecked((byte)~0b1000_0000);
    }
}
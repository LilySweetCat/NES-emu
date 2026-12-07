namespace NesEmu;

public partial class Cpu6502
{
    private void SEI()
    {
        SR |= (byte)ProcessorFlags.Interrupt; // Bitwise OR
    }
    
    private void CLD()
    {
        SR &=  unchecked((byte)~ProcessorFlags.Decimal); // Bitwise assign
    }
    
    private void LDA()
    {
        UpdateZeroAndNegativeFlags(A);
    }

    private void STA()
    {
        Bus.Write(Address, A);
    }

    private void LDX()
    {
        UpdateZeroAndNegativeFlags(X);
    }

    private void TXS()
    {
        SP = X;
    }

    // probably error
    private void BPL()
    {
        if ((SR & (byte)ProcessorFlags.Negative) == 0)
        {
            PC += (ushort)(2 + Address);
        }
        else
        {
            PC += 2;
        }
    }

    private void JSR()
    {
        PC = Address;
    }

    private void JMP()
    {
        PC = Address;
    }
}
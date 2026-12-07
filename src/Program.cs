// See https://aka.ms/new-console-template for more information

using System.CommandLine;
using NesEmu.Catridge;
using NesEmu.Catridge.Mappers;

namespace NesEmu;

static class Program {
    static async Task<int> Main(string[] args)
    {

        var romOption = new Option<string>("--rom") { Required = true, Description = "The ROM to read" };
        var testOption = new Option<bool>("--test") { Required = false, Description = "The ROM to test" };

        RootCommand rootCommand = new("======== NES Emulator - Hello detective (≧▽≦)/ ========")
        {
            Options =
            {
                romOption,
                testOption,
            },
        };
        
        rootCommand.SetAction(context =>
        {
            var romPath = context.GetRequiredValue(romOption);
            var isTesting =  context.GetValue(testOption);

            Run(romPath, isTesting);
        });

        return await rootCommand.Parse(args).InvokeAsync();
    }

    private static void Run(string romPath, bool isTesting)
    {
        if (isTesting)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"Currently testing: {romPath}");
            Console.ForegroundColor = ConsoleColor.White;
        }

        try
        {
            var cartridge = Catridge.Catridge.Load(romPath);

            Console.WriteLine("Reading ROM...");
            Console.WriteLine($"PRG ROM: {cartridge.Header.PrgSize}");
            Console.WriteLine($"CHR ROM: {cartridge.Header.ChrSize}");
            Console.WriteLine($"Mapper: {cartridge.Header.Mapper}");

            if (cartridge.Header.Mapper != 0)
            {
                Console.WriteLine($"Mapper is not Mapper0(NROM). Currently support only Mapper0 :C");
                return;
            }

            var mapper = new Mapper0(cartridge.PrgRom);
            var bus = new Bus(mapper);
            var cpu = new Cpu6502(bus);

            if (isTesting)
            {
                // для nestest флаги должны быть вот такими
                cpu.PC = 0xC000;
                cpu.SR = 0x24;
                cpu.SP = 0xFD;
                
                
                for (var index = 0; index < 20; index++)
                {
                    cpu.Step();
                }
            }
            else
            {
                cpu.Reset();
                Console.WriteLine($"CPU Reset - PC= {cpu.PC:X4}");
                
                for (var i = 0; i < 20; i++)
                {
                    cpu.Step();
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}
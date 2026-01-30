using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol;
using Org.BouncyCastle.Tls;
using RoboHeuer_PRRO.Data;
public class TestService
{
    private readonly AppDbContext _context;

    public TestService(AppDbContext context)
    {
        _context = context;
    }

    public async void HelloWorld()
    {
        Console.WriteLine("--------------------Hello Test Service--------------------");

        var result = _context.Usertables.ToListAsync();

        Console.WriteLine(result);
    }
    
}

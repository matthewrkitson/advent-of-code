using System;
using System.Linq;
using System.Text.RegularExpressions;

public class Day2
{
    public static void Solution()
    {
        Console.WriteLine("=== Day two ==");
        var program = "bobbvyororrybbyyyyvvbrobrborrbrybvbbryryrobbryvboyvyrbrbvbyryvvrrbrrybbryryyobrrvrvrbrbyoybbrryoroyvvyyyvyyyyyybyrrrbyvroryyybyyybbybyovyvyyryrrobryvryryyyrryrooyoborvyvrvryrrrryrbrrrybryvrrryryborvrvyvryobryrroroyrryoobvyborybryyoybryoybyrororbyorrbroybbrvybryyyoryryoyrroyorvryoyvyroorrrrobrvvrobvbryyobrobbryyybrrvybrrryryybovorrbryorbrorobbrbbyoybvooyvrvrbyobrrybyyoybrrvryvobborvbrbbybvryrbbrryyyorvoyorbrbyybbyrrbyobybvvobbbrorrbvvrrybbyobvvyvoybyyryorboyybrroorrbrrrbbyvbyrrbobybryvorryoyrrvrryrrrrbbvvryyrrvybbbyybbrbyyvoyyobryybvoyyyrbyvorryyrybvbbyyovyyyoovrobrbyooryybybbrbyryrbbrybyyvyyrrbrbbbbbybyrbroyyyobyrrrbvrbrrvvbboyrbyyrvbovrrrvryyrryybryyorrvyborbbyoyoyyyrvrryyybbyrvvorybryyvbobrbyyrrybybvobbyyryoyyybbyooryrovrrvbvvrovoybyvybyryyyvyrbyyyrobrbbyrybybboyyyrryovoyybrrrroyoyoybryybryrryrrborrrvvrbobrybrvrvvyyrrvobyryyyryborryyvybobryybvrbvvyyorrryvyybrobyyyryrbbrybrbbyrryybryrrvbroryyorrryyyoyvbovoybyvbryvbyvybbrbyrborrbbvryvorrbybbrvorbbyrrovrroybyrob";
        
        // You have a problem.
        // You try to solve it with regular expressions...
        var anchoredRegex = program.Select(c => $"[^{c}]*{c}").Aggregate("^", (x, y) => x + y);
        // var regex = string.Join("", foo);
        // var anchoredRegex = $"^{regex}";
        var input = string.Join("", Enumerable.Repeat("roygbv", program.Length));
        var result = Regex.Match(input, anchoredRegex);
        Console.WriteLine(result.Length - 1);

        // Alternative (arguably much better) solution.
        int Numerify(char c) => c switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => throw new Exception("Invalid color")
        };

        var distance = 0;
        var position = 0;
        foreach(var instruction in program.Select(Numerify))
        {
            // We always move at least one step, and then we move the rest of the distance modulo 6.
            // This allows us to move six spaces if we're on a 'r' and the next instruction is also an 'r'.
            distance += 1 + (6 + instruction - (position + 1)) % 6;
            position = instruction;
        }

        Console.WriteLine(distance);
    }
}
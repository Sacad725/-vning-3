
// pizzakalkylator vi börjar med skriva moms som är 12 procent  
const double moms = 0.12;

Console.WriteLine("Kan du skriva antal pizzor: ");
string antalpizza = Console.ReadLine();

// här jag konverterar text till siffra
int förstafråga = Convert.ToInt32(antalpizza);

Console.WriteLine("Kan du skriva pris per pizza: ");
string prisperpizza = Console.ReadLine();

// konverteraR text till siffra 
double andrafråga = Convert.ToDouble(prisperpizza);

// Räkna ut totalsumma utan moms 
double Totalsummautanmoms = förstafråga * andrafråga;

// räkna momsbelopp
double Momsbelop = Totalsummautanmoms * moms;

// räkna totalsumma med moms
double TotalmedMoms = Totalsummautanmoms + Momsbelop;

// nu ska vi skriva ut resultatet 
Console.WriteLine($"Totalt utan moms: {Totalsummautanmoms} kr");
Console.WriteLine($"Moms (12%): {Momsbelop} kr");
Console.WriteLine($"Totalt med moms: {TotalmedMoms} kr");

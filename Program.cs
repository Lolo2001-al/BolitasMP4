Bolillero bolillero = new Bolillero(10);
bolillero.Azar = new Primero();

int bolilla = bolillero.SacarBolilla();
Console.WriteLine(bolilla == 0 ? "SacarBolilla OK" : "SacarBolilla FAIL");

Console.WriteLine(bolillero.CantidadAdentro() == 9 ? "CantidadAdentro OK" : "CantidadAdentro FAIL");
Console.WriteLine(bolillero.CantidadAfuera() == 1 ? "CantidadAfuera OK" : "CantidadAfuera FAIL");

bolillero.ReingresarBolillas();
Console.WriteLine(bolillero.CantidadAdentro() == 10 ? "ReIngresar OK" : "ReIngresar FAIL");
Console.WriteLine(bolillero.CantidadAfuera() == 0 ? "CantidadAfuera Reset OK" : "CantidadAfuera Reset FAIL");

bool gana = bolillero.Jugar(new List<int> { 0, 1, 2, 3 });
Console.WriteLine(gana ? "JugarGana OK" : "JugarGana FAIL");

bolillero.ReingresarBolillas();
bool pierde = bolillero.Jugar(new List<int> { 4, 2, 1 });
Console.WriteLine(!pierde ? "JugarPierde OK" : "JugarPierde FAIL");

int ganadas = bolillero.JugarNVeces(new List<int> { 0, 1 }, 1);
Console.WriteLine(ganadas == 1 ? "GanarNVeces OK" : "GanarNVeces FAIL");
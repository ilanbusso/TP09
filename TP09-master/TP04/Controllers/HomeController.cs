using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TP04.Models;

namespace TP04.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        ViewBag.ListaJugadores = juego.DevolverListaUsuarios();
        return View();
    }
    public IActionResult Comenzar(string username, int dificultad)
    {

        juego.Comenzar(username, dificultad);
        ViewBag.Nickname = juego.Jugador.nombre;
        ViewBag.palabra = juego.CargarPalabra(dificultad);
        ViewBag.comoVa = juego.MostrarGuiones();
        ViewBag.letras = juego.letras;
        ViewBag.intentos = juego.Jugador.intentos;
        
        return View("Juego");
    }
    public IActionResult compararLetra(char letra)
    {
        ViewBag.comoVa = juego.MostrarComoVa(char.ToLower(letra));
        ViewBag.intentos = juego.Jugador.intentos;
        ViewBag.letras = juego.letras;
        if (juego.aciertos == juego.palabra.palabra.Length)
        {
            ViewBag.Ganar = true;
            return View("Resultado");
        }
        else
        {
            return View("Juego");
        }
    }


    public IActionResult compararPalabra(string Palabra)
    {
        
        ViewBag.Ganar = juego.compararPalabra(Palabra.ToLower());
        return View("Resultado");
    }
    

}

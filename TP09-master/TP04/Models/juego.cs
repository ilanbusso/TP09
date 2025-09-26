namespace TP04.Models;

public static class juego
{

    static public Usuario Jugador = null;

    static public List<Palabra> Palabras { get; private set; } = new List<Palabra>();

    static public Palabra palabra { get; private set; }

    static public char[] palabraAdivinar { get; private set; }

    static public List<char> letras = new List<char>();

    static public int aciertos { get; private set; }

    static public int dificultad { get; private set; }

    static public List<Usuario> usuariosPasados = new List<Usuario>();


    static juego()
    {
        Palabras.Add(new Palabra("sol", 1));
        Palabras.Add(new Palabra("pan", 1));
        Palabras.Add(new Palabra("casa", 1));
        Palabras.Add(new Palabra("luz", 1));
        Palabras.Add(new Palabra("mar", 1));
        Palabras.Add(new Palabra("flor", 1));
        Palabras.Add(new Palabra("gato", 1));
        Palabras.Add(new Palabra("perro", 1));
        Palabras.Add(new Palabra("agua", 1));
        Palabras.Add(new Palabra("dia", 1));
        Palabras.Add(new Palabra("escuela", 2));
        Palabras.Add(new Palabra("ventana", 2));
        Palabras.Add(new Palabra("camino", 2));
        Palabras.Add(new Palabra("planta", 2));
        Palabras.Add(new Palabra("amigo", 2));
        Palabras.Add(new Palabra("puerta", 2));
        Palabras.Add(new Palabra("silla", 2));
        Palabras.Add(new Palabra("silla", 2));
        Palabras.Add(new Palabra("manzana", 2));
        Palabras.Add(new Palabra("arbol", 2));
        Palabras.Add(new Palabra("piedra", 2));
        Palabras.Add(new Palabra("biblioteca", 3));
        Palabras.Add(new Palabra("computadora", 3));
        Palabras.Add(new Palabra("murcielago", 3));
        Palabras.Add(new Palabra("jugueteria", 3));
        Palabras.Add(new Palabra("carretera", 3));
        Palabras.Add(new Palabra("espejismo", 3));
        Palabras.Add(new Palabra("pintoresco", 3));
        Palabras.Add(new Palabra("mariposa", 3));
        Palabras.Add(new Palabra("almohada", 3));
        Palabras.Add(new Palabra("escalera", 3));
        Palabras.Add(new Palabra("otorrinolaringologo", 4));
        Palabras.Add(new Palabra("electroencefalograma", 4));
        Palabras.Add(new Palabra("paralelepipedo", 4));
        Palabras.Add(new Palabra("anticonstitucional", 4));
        Palabras.Add(new Palabra("desafortunadamente", 4));
        Palabras.Add(new Palabra("hipopotomonstrosesquipedaliofobia", 4));
        Palabras.Add(new Palabra("idiosincrasia", 4));
        Palabras.Add(new Palabra("circunvalacion", 4));
        Palabras.Add(new Palabra("desproporcionadamente", 4));
        Palabras.Add(new Palabra("transustanciacion", 4));
        letras.Clear();
        aciertos = 0;
        dificultad = 0;
    }

    public static void Comenzar(string usu, int pDificultad)
    {
        Jugador = crearUsuario(usu);
        dificultad = pDificultad;
    }

    public static string CargarPalabra(int dificultad)
    {
        List<Palabra> PosiblesPalabras = new List<Palabra>();

        for (int i = 0; i < Palabras.Count; i++)
        {
            if (Palabras[i].dificultad == dificultad)
                PosiblesPalabras.Add(Palabras[i]);
        }
        return random(PosiblesPalabras);
    }
    public static void FinJuego(Usuario usuario)
    {
        usuariosPasados.Add(usuario);
    }
    public static List<Usuario> DevolverListaUsuarios()
    {
        usuariosPasados = usuariosPasados.OrderBy(usuario => usuario.intentos).ToList();
        return usuariosPasados;
    }


    public static string random(List<Palabra> palabras)
    {
        Random aleatorio = new Random();
        int num = aleatorio.Next(0, palabras.Count);
        palabra = palabras[num];
        palabraAdivinar = new char[palabra.palabra.Length];

        return (palabra.palabra);
    }
    public static char[] MostrarGuiones()
    {
        for (int i = 0; i < palabra.palabra.Length; i++)
        {
            palabraAdivinar[i] = '_';
        }
        return palabraAdivinar;
    }
    public static char[] MostrarComoVa(char letra)
    {
        if (!letras.Contains(letra))
        {
            letras.Add(letra);
        }
        char[] comoVa = new char[palabra.palabra.Length];
        for (int i = 0; i < palabra.palabra.Length; i++)
        {
            comoVa[i] = '_';
        }
        comoVa = compararLetra(letra, comoVa);
        aciertos = 0;

        for (int i = 0; i < comoVa.Length; i++)
        {
            if (comoVa[i] != '_')
            {
                aciertos++;
            }
        }
        Jugador.sumarIntento();
        return comoVa;
    }

    public static char[] compararLetra(char letra, char[] comoVa)
    {
        for (int i = 0; i < palabra.palabra.Length; i++)
        {
            for (int j = 0; j < letras.Count; j++)
            {
                if (letras[j] == palabra.palabra[i])
                {
                    comoVa[i] = letras[j];
                    j = letras.Count;
                }
            }
        }
        return comoVa;
    }

    public static bool compararPalabra(string PalabraArriesgada)
    {
        bool ganar = false;
        if (PalabraArriesgada == palabra.palabra)
        {
            ganar = true;
        }
        return ganar;
    }
    public static Usuario crearUsuario(string nick)
    {
        return new Usuario(nick);
    }
}
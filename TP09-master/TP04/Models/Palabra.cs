public class Palabra
{
    public string palabra { get; private set; }
    public int dificultad { get; private set; }


    public Palabra(string pPal, int pDif)
    {
        palabra = pPal;
        dificultad = pDif;
    }
}
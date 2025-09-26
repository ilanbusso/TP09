public class Usuario{
    public string nombre { get; private set; }
    public int intentos { get; private set; }


public Usuario (string name){
    nombre = name;
    intentos = 0;
}
public void sumarIntento(){
    intentos++;
}
}


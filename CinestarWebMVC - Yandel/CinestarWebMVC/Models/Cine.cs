namespace CinestarWebMVC.Models;

public class Cine
{
    public int Id { get; set; }
    public string RazonSocial { get; set; } = "";
    public string Direccion { get; set; } = "";
    public string Telefonos { get; set; } = "";
    public string DistritoNombre { get; set; } = "";
}

public class CineTarifa
{
    public string DiasSemana { get; set; } = "";
    public string Precio { get; set; } = "";
}

public class CinePelicula
{
    public string Titulo { get; set; } = "";
    public string Horarios { get; set; } = "";
}

public class DetalleCineViewModel
{
    public Cine Cine { get; set; } = new Cine();
    public List<CineTarifa> Tarifas { get; set; } = new List<CineTarifa>();
    public List<CinePelicula> Peliculas { get; set; } = new List<CinePelicula>();
}
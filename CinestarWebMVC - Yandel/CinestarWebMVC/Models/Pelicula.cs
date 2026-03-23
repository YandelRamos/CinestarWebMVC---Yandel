namespace CinestarWebMVC.Models;

public class Pelicula
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public string Sinopsis { get; set; } = "";
    public string FechaEstreno { get; set; } = "";
    public string Director { get; set; } = "";
    public string Generos { get; set; } = "";
    public string Reparto { get; set; } = "";
    public string Link { get; set; } = "";
}

public class PeliculasViewModel
{
    public List<Pelicula> ListaPeliculas { get; set; } = new List<Pelicula>();
}
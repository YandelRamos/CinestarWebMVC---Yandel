using System.Data;
using Microsoft.Data.SqlClient;
using CinestarWebMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace cinestar1.Controllers;

public class HomeController : Controller
{
    private readonly string _con;

    public HomeController(IConfiguration configuration)
    {
        _con = configuration.GetConnectionString("DefaultConnection") ?? "";
    }

    public IActionResult Index() => View();

    public IActionResult Peliculas(string id)
    {
        int idEstado = (id == "estrenos") ? 2 : 1;
        var model = new PeliculasViewModel();

        using (var cn = new SqlConnection(_con))
        {
            var cmd = new SqlCommand("sp_getPeliculas", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@idEstado", idEstado);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                model.ListaPeliculas.Add(new Pelicula
                {
                    Id = (int)dr["id"],
                    Titulo = dr["Titulo"].ToString() ?? "",
                    Sinopsis = dr["Sinopsis"].ToString() ?? "",
                    Link = dr["Link"].ToString() ?? ""
                });
            }
        }
        ViewBag.Titulo = (idEstado == 1) ? "En Cartelera" : "Próximos Estrenos";
        return View("Peliculas", model);
    }

    public IActionResult Pelicula(int id)
    {
        var model = new Pelicula();
        using (var cn = new SqlConnection(_con))
        {
            var cmd = new SqlCommand("sp_getPelicula", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@id", id);
            cn.Open();
            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                model.Id = (int)dr["id"];
                model.Titulo = dr["Titulo"].ToString() ?? "";
                model.Sinopsis = dr["Sinopsis"].ToString() ?? "";
                model.FechaEstreno = dr["FechaEstreno"].ToString() ?? "";
                model.Director = dr["Director"].ToString() ?? "";
                model.Generos = dr["Generos"].ToString() ?? "";
                model.Reparto = dr["Reparto"].ToString() ?? "";
                model.Link = dr["Link"].ToString() ?? "";
            }
        }
        return View("Pelicula", model);
    }

    public IActionResult Cines()
    {
        var lista = new List<Cine>();
        using (var cn = new SqlConnection(_con))
        {
            var cmd = new SqlCommand("sp_getCines", cn) { CommandType = CommandType.StoredProcedure };
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Cine
                {
                    Id = (int)dr["id"],
                    RazonSocial = dr["RazonSocial"].ToString() ?? "",
                    Direccion = dr["Direccion"].ToString() ?? "",
                    Telefonos = dr["Telefonos"].ToString() ?? ""
                });
            }
        }
        return View("Cines", lista);
    }

    public IActionResult Cine(int id)
    {
        var model = new DetalleCineViewModel();
        using (var cn = new SqlConnection(_con))
        {
            cn.Open();
            var cmd1 = new SqlCommand("sp_getCine", cn) { CommandType = CommandType.StoredProcedure };
            cmd1.Parameters.AddWithValue("@id", id);
            using (var dr = cmd1.ExecuteReader())
            {
                if (dr.Read())
                {
                    model.Cine.Id = id;
                    model.Cine.RazonSocial = dr["RazonSocial"].ToString() ?? "";
                    model.Cine.Direccion = dr["Direccion"].ToString() ?? "";
                    model.Cine.Telefonos = dr["Telefonos"].ToString() ?? "";
                }
            }
            var cmd2 = new SqlCommand("sp_getCineTarifas", cn) { CommandType = CommandType.StoredProcedure };
            cmd2.Parameters.AddWithValue("@idCine", id);
            using (var dr = cmd2.ExecuteReader())
            {
                while (dr.Read()) model.Tarifas.Add(new CineTarifa
                {
                    DiasSemana = dr["DiasSemana"].ToString() ?? "",
                    Precio = dr["Precio"].ToString() ?? ""
                });
            }
            var cmd3 = new SqlCommand("sp_getCinePeliculas", cn) { CommandType = CommandType.StoredProcedure };
            cmd3.Parameters.AddWithValue("@idCine", id);
            using (var dr = cmd3.ExecuteReader())
            {
                while (dr.Read()) model.Peliculas.Add(new CinePelicula
                {
                    Titulo = dr["Titulo"].ToString() ?? "",
                    Horarios = dr["Horarios"].ToString() ?? ""
                });
            }
        }
        return View("Cine", model);
    }
}
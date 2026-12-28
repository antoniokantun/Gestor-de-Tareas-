
namespace GestorTareas.Services;

using System.Text.Json;
using GestorTareas.Models;

public class AlmacenamientoJson
{
    private readonly string _rutaArchivo;
    private readonly JsonSerializerOptions _opcionesJson = new() { WriteIndented = true };

    public AlmacenamientoJson(string rutaArchivo = "tareas.json")
    {
        _rutaArchivo = rutaArchivo;
    }

    // GUARDAR: Lista de C# -> Texto JSON -> Archivo en disco
    public void Guardar(List<Tarea> tareas)
    {
        string json = JsonSerializer.Serialize(tareas, _opcionesJson);
        File.WriteAllText(_rutaArchivo, json);
    }

    // CARGAR: Archivo en disco -> Texto JSON -> Lista de C#
    public List<Tarea> Cargar()
    {
        if (!File.Exists(_rutaArchivo))
        {
            return new List<Tarea>();
        }

        try
        {
            string json = File.ReadAllText(_rutaArchivo);
            return JsonSerializer.Deserialize<List<Tarea>>(json) ?? new List<Tarea>();
        }
        catch (JsonException)
        {
            return new List<Tarea>();
        }
    }
}

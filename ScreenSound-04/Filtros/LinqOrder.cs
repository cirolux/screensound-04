using ScreenSound_04.Modelos;

namespace ScreenSound_04.Filtros;

internal class LinqOrder
{
    public static void ExibirListaOrdernadaArtista(List<Musica> musicas)
    {
        var artistasOrdenados = musicas.OrderBy(m => m.Artista).Select(m => m.Artista).Distinct().ToList();
        Console.WriteLine("Lista de Artistas Ordenados: ");
        foreach(var artista in artistasOrdenados)
        {
            Console.WriteLine(artista);
        }
    }
}

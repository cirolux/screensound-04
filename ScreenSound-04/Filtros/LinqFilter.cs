using ScreenSound_04.Modelos;

namespace ScreenSound_04.Filtros;

internal class LinqFilter
{
    public static void FiltrarGeneros(List<Musica> musicas)
    {
        var generosMusicais = musicas.Select(g => g.Genero).Distinct().ToList();
        foreach (var genero in generosMusicais)
        {
            Console.WriteLine($" -> {genero}");
        }
    }

    public static void FiltrarArtistasGenero(List<Musica> musicas, string genero)
    {
        var artistasGenero = musicas.Where(m => m.Genero!.Contains(genero)).Select(m => m.Artista).Distinct().ToList();
        Console.WriteLine($"Exibindo artistas do gênero {genero}: ");
        foreach (var artista in artistasGenero)
        {
            Console.WriteLine(artista);
        }
    }

    public static void FiltraMusicasArtista(List<Musica> musicas, string nomeDoArtista)
    {
        var musicasPorArtista = musicas.Where(m => m.Artista!.Equals(nomeDoArtista)).ToList();
        Console.WriteLine($"Artista: {nomeDoArtista}");
        foreach (var musica in musicasPorArtista)
        {
            Console.WriteLine(musica.Nome);
        }
    }

    public static void FiltrarMusicasAno(List<Musica> musicas, string ano)
    {
        var musicasPorAno = musicas.Where(m => m.Ano! == ano).OrderBy(m => m.Nome).Select(m => m.Nome).Distinct().ToList();
        Console.WriteLine($"Musicas do ano de {ano}: ");
        foreach (var musica in musicasPorAno)
        {
            Console.WriteLine(musica);
        }
    }

    public static void FiltrarMusicasChave(List<Musica> musicas, string tonalidade)
    {
        var musicasPorTom = musicas.Where(m => m.Tonalidade! == tonalidade).OrderBy(m => m.Nome).Select(m => m.Nome).Distinct().ToList();
        Console.WriteLine($"Musicas com a chave {tonalidade}");
        foreach (var musica in musicasPorTom)
        {
            Console.WriteLine(musica);
        }
    }
}

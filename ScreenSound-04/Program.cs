using ScreenSound_04.Filtros;
using ScreenSound_04.Modelos;
using System.Text.Json;

using (HttpClient client = new())
{
    try
    {
        string resposta = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");
        var musicas = JsonSerializer.Deserialize<List<Musica>>(resposta)!;
        //musicas[458].ExibirDetalhesMusica();
        //LinqFilter.FiltrarGeneros(musicas);
        //LinqFilter.FiltrarArtistasGenero(musicas, "rock");
        //LinqFilter.FiltraMusicasArtista(musicas, "The Weeknd");
        //LinqFilter.FiltrarMusicasAno(musicas, "2001");
        LinqFilter.FiltrarMusicasChave(musicas, "C#");
        //LinqOrder.ExibirListaOrdernadaArtista(musicas);

        //var musicasPreferidasCiro = new MusicasPreferidas("Ciro");
        //musicasPreferidasCiro.AdicionarMusicasFavoritas(musicas[458]);
        //musicasPreferidasCiro.AdicionarMusicasFavoritas(musicas[956]);
        //musicasPreferidasCiro.AdicionarMusicasFavoritas(musicas[377]);
        //musicasPreferidasCiro.AdicionarMusicasFavoritas(musicas[281]);
        //musicasPreferidasCiro.AdicionarMusicasFavoritas(musicas[799]);

        //musicasPreferidasCiro.ExibirMusicasFavoritas();

        //musicasPreferidasCiro.GerarArquivoJson();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Temos um problema: {ex.Message}");
    }
}
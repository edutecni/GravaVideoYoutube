using System;
using System.Diagnostics;
using System.Threading.Tasks;
using YoutubeExplode;
using YoutubeExplode.Converter;
using YoutubeExplode.Videos.Streams;

class Program
{
    static async Task Main()
    {
        var titulo = string.Empty;
        var pasta = Environment.CurrentDirectory + "\\Videos\\";

        if (!Directory.Exists(pasta))
        {
            Directory.CreateDirectory(pasta);
        }

        Console.Write("Cole a URL do vídeo: ");
        var url = Console.ReadLine();

        var youtube = new YoutubeClient();

        var video = await youtube.Videos.GetAsync(url);
        Console.WriteLine($"Baixando: {video.Title}");

        //var outputFile = $"{SanitizeFileName(video.Title)}.mp4";
        var outputFile = $"{DateTime.Now:yyyy_MM_dd_HH_mm_ss}.mp4";

        outputFile = @pasta + outputFile;

        await youtube.Videos.DownloadAsync(url, outputFile);

        Console.WriteLine("Download concluído!");

        Process.Start("explorer.exe", pasta);
    }

    // Remove caracteres inválidos do nome do arquivo
    static string SanitizeFileName(string name)
    {
        foreach (var c in System.IO.Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');

        return name;
    }
}
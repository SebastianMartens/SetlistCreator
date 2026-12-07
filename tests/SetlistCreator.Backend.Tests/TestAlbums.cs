using SetlistCreator.Backend.Models;
using SetlistCreator.Backend.Services;

namespace SetlistCreator.Backend.Tests;

internal static class TestAlbums
{
    /// <summary>Creates an album with a few songs; every song carries the album name.</summary>
    public static Album Create(string name = "Test Album")
    {
        var songs = new[]
        {
            new Song(Guid.NewGuid(), "First Song", TimeSpan.FromMinutes(3), name),
            new Song(Guid.NewGuid(), "Second Song", TimeSpan.FromMinutes(4), name),
            new Song(Guid.NewGuid(), "Third Song", TimeSpan.FromSeconds(215), name)
        };

        return new Album(Guid.NewGuid(), name, songs);
    }

    /// <summary>Imports a fresh album into the service and returns it.</summary>
    public static Album Import(ISetlistService service, string name = "Test Album")
    {
        var album = Create(name);
        service.ImportAlbum(album);
        return album;
    }
}

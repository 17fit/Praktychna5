using System;

class Lights
{
    public void Dim(int level)
    {
        Console.WriteLine("Світло приглушено до " + level + "%");
    }

    public void On()
    {
        Console.WriteLine("Світло увімкнено на повну");
    }
}

class Projector
{
    public void On()
    {
        Console.WriteLine("Проєктор увімкнено");
    }

    public void SetInput(string input)
    {
        Console.WriteLine("Проєктор: вхід " + input);
    }

    public void Off()
    {
        Console.WriteLine("Проєктор вимкнено");
    }
}

class SoundSystem
{
    public void On()
    {
        Console.WriteLine("Звукова система увімкнена");
    }

    public void SetVolume(int volume)
    {
        Console.WriteLine("Гучність: " + volume);
    }

    public void Off()
    {
        Console.WriteLine("Звукова система вимкнена");
    }
}

class MediaPlayer
{
    public void On()
    {
        Console.WriteLine("Медіаплеєр увімкнено");
    }

    public void Play(string movie)
    {
        Console.WriteLine("Відтворення фільму: " + movie);
    }

    public void Stop()
    {
        Console.WriteLine("Відтворення зупинено");
    }

    public void Off()
    {
        Console.WriteLine("Медіаплеєр вимкнено");
    }
}

class HomeTheaterFacade
{
    private Lights lights;
    private Projector projector;
    private SoundSystem soundSystem;
    private MediaPlayer player;

    public HomeTheaterFacade(Lights lights, Projector projector, SoundSystem soundSystem, MediaPlayer player)
    {
        this.lights = lights;
        this.projector = projector;
        this.soundSystem = soundSystem;
        this.player = player;
    }

    public void WatchMovie(string movie)
    {
        lights.Dim(10);
        projector.On();
        projector.SetInput("HDMI");
        soundSystem.On();
        soundSystem.SetVolume(15);
        player.On();
        player.Play(movie);
    }

    public void EndMovie()
    {
        player.Stop();
        player.Off();
        soundSystem.Off();
        projector.Off();
        lights.On();
    }
}

static class FacadeDemo
{
    public static void Run()
    {
        HomeTheaterFacade theater = new HomeTheaterFacade(
            new Lights(),
            new Projector(),
            new SoundSystem(),
            new MediaPlayer());

        Console.WriteLine();
        Console.WriteLine("Клієнт викликає один метод WatchMovie:");
        theater.WatchMovie("Інтерстеллар");

        Console.WriteLine();
        Console.WriteLine("Клієнт викликає один метод EndMovie:");
        theater.EndMovie();
    }
}
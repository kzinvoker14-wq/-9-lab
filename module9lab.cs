using System;
using System.Collections.Generic;

public class AudioSystem
{
    public void TurnOn()
    {
        Console.WriteLine("Аудиосистема включена.");
    }

    public void SetVolume(int level)
    {
        Console.WriteLine($"Громкость установлена на {level}.");
    }

    public void TurnOff()
    {
        Console.WriteLine("Аудиосистема выключена.");
    }
}

public class VideoProjector
{
    public void TurnOn()
    {
        Console.WriteLine("Видеопроектор включен.");
    }

    public void SetResolution(string resolution)
    {
        Console.WriteLine($"Разрешение установлено: {resolution}.");
    }

    public void TurnOff()
    {
        Console.WriteLine("Видеопроектор выключен.");
    }
}

public class LightingSystem
{
    public void TurnOn()
    {
        Console.WriteLine("Освещение включено.");
    }

    public void SetBrightness(int level)
    {
        Console.WriteLine($"Яркость освещения установлена на {level}.");
    }

    public void TurnOff()
    {
        Console.WriteLine("Освещение выключено.");
    }
}

public class HomeTheaterFacade
{
    private AudioSystem _audioSystem;
    private VideoProjector _videoProjector;
    private LightingSystem _lightingSystem;

    public HomeTheaterFacade(AudioSystem audioSystem, VideoProjector videoProjector, LightingSystem lightingSystem)
    {
        _audioSystem = audioSystem;
        _videoProjector = videoProjector;
        _lightingSystem = lightingSystem;
    }

    public void StartMovie()
    {
        Console.WriteLine("Подготовка к просмотру фильма...");
        _lightingSystem.TurnOn();
        _lightingSystem.SetBrightness(5);
        _audioSystem.TurnOn();
        _audioSystem.SetVolume(8);
        _videoProjector.TurnOn();
        _videoProjector.SetResolution("HD");
        Console.WriteLine("Фильм запущен.");
    }

    public void EndMovie()
    {
        Console.WriteLine("Завершение просмотра фильма...");
        _videoProjector.TurnOff();
        _audioSystem.TurnOff();
        _lightingSystem.TurnOff();
        Console.WriteLine("Просмотр завершён.");
    }
}


public abstract class FileSystemComponent
{
    protected string _name;

    public FileSystemComponent(string name)
    {
        _name = name;
    }

    public abstract void Display(int depth);

    public virtual void Add(FileSystemComponent component)
    {
        throw new NotImplementedException();
    }

    public virtual void Remove(FileSystemComponent component)
    {
        throw new NotImplementedException();
    }

    public virtual FileSystemComponent GetChild(int index)
    {
        throw new NotImplementedException();
    }
}

public class File : FileSystemComponent
{
    public File(string name) : base(name) { }

    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + " Файл: " + _name);
    }
}

public class Directory : FileSystemComponent
{
    private List<FileSystemComponent> _children = new List<FileSystemComponent>();

    public Directory(string name) : base(name) { }

    public override void Add(FileSystemComponent component)
    {
        _children.Add(component);
    }

    public override void Remove(FileSystemComponent component)
    {
        _children.Remove(component);
    }

    public override FileSystemComponent GetChild(int index)
    {
        return _children[index];
    }

    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + " Папка: " + _name);
        foreach (var component in _children)
        {
            component.Display(depth + 2);
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        AudioSystem audio = new AudioSystem();
        VideoProjector video = new VideoProjector();
        LightingSystem lights = new LightingSystem();

        HomeTheaterFacade homeTheater = new HomeTheaterFacade(audio, video, lights);
        homeTheater.StartMovie();

        Console.WriteLine();
        homeTheater.EndMovie();

        Console.WriteLine("        ФАЙЛОВАЯ СИСТЕМА");

        Directory root = new Directory("Главная");
        File file1 = new File("Доклад.docx");
        File file2 = new File("Отчет.pdf");

        Directory subDir = new Directory("Изображения");
        File subFile1 = new File("Фото1.png");

        root.Add(file1);
        root.Add(file2);
        subDir.Add(subFile1);
        root.Add(subDir);

        root.Display(1);
    }
}

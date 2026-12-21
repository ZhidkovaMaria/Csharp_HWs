using System;

public class GameTimer
{
    private int seconds;

    public event Action? TimeUp;

    public GameTimer(int seconds)
    {
        this.seconds = seconds;
    }

    public void Tick()
    {
        if (seconds <= 0)
        {
            return;
        }

        seconds--;

        if (seconds == 0)
        {
            TimeUp?.Invoke();
        }
    }
}

class Program
{
    static void OnTimeUp()
    {
        Console.WriteLine("Время вышло!");
    }

    static void Main(string[] args)
    {
        GameTimer timer = new GameTimer(3);
        timer.TimeUp += OnTimeUp;

        timer.Tick();
        timer.Tick();
        timer.Tick();
    }
}

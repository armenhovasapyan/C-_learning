namespace DotNetDocker;

public class MyEvents
{
    public static void Testing()
    {
        Players players = new Players();
        PlayerHealthBar playerHealthBar = new PlayerHealthBar(players);
        players.Damage();
    }
}

public class Players
{
    public class OnPlayerDamagedEventArgs : EventArgs
    {
        public int previousHealth;
    }

    public event Action OnPlayerDamaged;

    public event EventHandler OnPlayerDamaged1;

    public event EventHandler<OnPlayerDamagedEventArgs> OnPlayerDamaged2;

    public void Damage()
    {
        if (OnPlayerDamaged != null) {
            OnPlayerDamaged();
        }
    }

    public void Damage1()
    {
        if (OnPlayerDamaged1 != null) {
            OnPlayerDamaged1(this, EventArgs.Empty);
        }
    }

    public void Damage2()
    {
        OnPlayerDamaged2?.Invoke(this, new OnPlayerDamagedEventArgs
        {
            previousHealth = 10
        });
    }
}

public class PlayerHealthBar
{
    public PlayerHealthBar(Players players)
    {
        players.OnPlayerDamaged += Player_OnPlayerDamaged;
    }

    private void Player_OnPlayerDamaged()
    {
        Console.WriteLine("Player_OnPlayerDamaged method");
    }
}

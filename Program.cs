

class Money
{
    public int Dollars { get; private set; }
    public int Cents { get; private set; }

    public Money(int dollars, int cents)
    {
        Dollars = dollars;
        Cents = cents;
        Normalize();
    }

    private void Normalize()
    {
        if (Cents >= 100)
        {
            Dollars += Cents / 100;
            Cents %= 100;
        }

        while (Cents < 0 && Dollars > 0)
        {
            Dollars--;
            Cents += 100;
        }

        if (Dollars < 0 || (Dollars == 0 && Cents < 0))
        {
            Dollars = 0;
            Cents = 0;
        }
    }


    public static Money operator +(Money a, Money b)
    {
        return new Money(a.Dollars + b.Dollars, a.Cents + b.Cents);
    }



    public static Money operator -(Money a, Money b)
    {
        int totalA = a.Dollars * 100 + a.Cents;
        int totalB = b.Dollars * 100 + b.Cents;

        int result = totalA - totalB;

        if (result < 0)
            result = 0;

        return new Money(result / 100, result % 100);
    }


    public static bool operator >(Money a, Money b)
    {
        return (a.Dollars * 100 + a.Cents) >
               (b.Dollars * 100 + b.Cents);
    }



    public static bool operator <(Money a, Money b)
    {
        return (a.Dollars * 100 + a.Cents) <
               (b.Dollars * 100 + b.Cents);
    }



    public static bool operator ==(Money a, Money b)
    {

        if (a is null || b is null)
            return false;

        return a.Dollars == b.Dollars &&
               a.Cents == b.Cents;
    }



    public static bool operator !=(Money a, Money b)
    {
        return !(a == b);
    }


    public static Money operator ++(Money money)
    {
        money.Cents++;
        money.Normalize();
        return money;
    }


    public static Money operator --(Money money)
    {
        if (money.Dollars == 0 && money.Cents == 0)
            return money;

        money.Cents--;
        money.Normalize();
        return money;
    }

    public override string ToString()
    {
        return $"{Dollars} долларов {Cents:D2} центов";
    }

    public override bool Equals(object obj)
    {
        if (obj is Money other)
        {
            return Dollars == other.Dollars &&
                   Cents == other.Cents;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return Dollars * 100 + Cents;
    }
}

class Program
{
    static void Main()
    {
        Money money1 = new Money(10, 75);
        Money money2 = new Money(5, 50);

        Console.WriteLine("Первая сумма: " + money1);
        Console.WriteLine("Вторая сумма: " + money2);
        Console.WriteLine();

        Console.WriteLine("Сложение: " + (money1 + money2));
        Console.WriteLine("Вычитание: " + (money1 - money2));
        Console.WriteLine();

        Console.WriteLine("Первая сумма больше второй: " + (money1 > money2));
        Console.WriteLine("Первая сумма меньше второй: " + (money1 < money2));
        Console.WriteLine("Суммы равны: " + (money1 == money2));
        Console.WriteLine("Суммы не равны: " + (money1 != money2));
        Console.WriteLine();

        money1++;
        Console.WriteLine("После ++:");
        Console.WriteLine(money1);

        money1--;
        Console.WriteLine();

        Console.WriteLine("После --:");
        Console.WriteLine(money1);
    }
}
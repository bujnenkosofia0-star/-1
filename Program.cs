using System;

enum HttpStatus : short
{
    Ok = 200,
    BadRequest = 400,
    Unauthorized = 401,
    Forbidden = 403,
    NotFound = 404
}

[Flags]
enum Roles
{
    None = 0,
    User = 1 << 0,
    Moderator = 1 << 1,
    Admin = 1 << 2
}

class Program
{
    static void Main()
    {
        // ===== Часть 1. Обычный enum =====

        Console.WriteLine(HttpStatus.NotFound.ToString());

        HttpStatus status401 = (HttpStatus)401;
        Console.WriteLine(status401);

        // ===== Часть 2. Флаговый enum =====

        Roles userRoles = Roles.User | Roles.Moderator;
        Console.WriteLine(userRoles.ToString());

        Console.WriteLine($"HasFlag(Admin):     {userRoles.HasFlag(Roles.Admin)}");
        Console.WriteLine($"HasFlag(Moderator): {userRoles.HasFlag(Roles.Moderator)}");

        // ===== Часть 3. Методы Enum =====

        bool ok1 = Enum.TryParse("Admin", out Roles parsedRole);
        Console.WriteLine($"TryParse(\"Admin\") => {ok1}, значение = {parsedRole}");

        bool ok2 = Enum.TryParse("SuperAdmin", out Roles parsedBad);
        Console.WriteLine($"TryParse(\"SuperAdmin\") => {ok2}, значение = {parsedBad}");
        // TryParse("SuperAdmin") вернёт false и не выбросит исключение;
        // в out-параметр попадёт значение по умолчанию (Roles.None = 0).

        Console.WriteLine("\nВсе значения HttpStatus:");
        foreach (HttpStatus st in Enum.GetValues<HttpStatus>())
        {
            Console.WriteLine($"  {(short)st} — {st}");
        }

        bool defined = Enum.IsDefined(typeof(HttpStatus), (short)999);
        Console.WriteLine($"\nIsDefined(HttpStatus, 999) => {defined}");
        // IsDefined вернёт false, потому что значение 999 не объявлено
        // среди членов перечисления HttpStatus (200, 400, 401, 403, 404).

        // ===== Часть 4. Мини-сценарий =====

        Roles myRole = Roles.Admin;
        if (myRole == Roles.Admin)
            Console.WriteLine("Admin message");
        else
            Console.WriteLine("User message");

        myRole = Roles.User | Roles.Moderator;

        // myRole == Roles.Admin даёт false, потому что == сравнивает числовые
        // значения целиком: User|Moderator = 3, Admin = 4, 3 != 4.
        // HasFlag(Roles.Admin) тоже даёт false, но по другой причине: он проверяет
        // наличие всех битов флага Admin (4) в маске myRole (3) — бит 4 не установлен.
        Console.WriteLine($"myRole == Roles.Admin => {myRole == Roles.Admin}");
        Console.WriteLine($"myRole.HasFlag(Roles.Admin) => {myRole.HasFlag(Roles.Admin)}");

        if (myRole.HasFlag(Roles.Admin) || myRole.HasFlag(Roles.Moderator))
            Console.WriteLine("Admin/Moderator message");
        else
            Console.WriteLine("User message");
    }
}
static int AgeCalculator(DateTime birthDate)
{
    DateTime today = DateTime.Today;
    int age = today.Year - birthDate.Year;

    if (birthDate.Date > today.AddYears(-age))
    {
        age--;
    }
    return age;
}

Console.WriteLine("Enter your birth date (YYYY-MM-DD):");

if (!DateTime.TryParse(Console.ReadLine(), out DateTime birthDate))
{
    Console.WriteLine("Invalid date format");
}
else
{
    Console.WriteLine("Your age is: " + AgeCalculator(birthDate));
}
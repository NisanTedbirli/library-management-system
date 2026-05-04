namespace LibraryManagementSystem.Application.Services;

public static class RentalDurationCalculator
{
    public static int CalculateDueDays(int pageCount) => pageCount switch
    {
        <= 100 => 7,
        <= 250 => 14,
        <= 400 => 21,
        _ => 30
    };
}

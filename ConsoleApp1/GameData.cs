namespace ConsoleApp1;

public class GameData
{
    private static int counter = 10;
    public static bool isRunning = true;
    public static string A1;
    public static string A2;
    public static string A3;
    public static string B1;
    public static string B2;
    public static string B3;
    public static string C1;
    public static string C2;
    public static string C3;

    public static List<string> A1Sol;
    public static List<string> A2Sol;
    public static List<string> A3Sol;
    public static List<string> B1Sol;
    public static List<string> B2Sol;
    public static List<string> B3Sol;
    public static List<string> C1Sol;
    public static List<string> C2Sol;
    public static List<string> C3Sol;

    public string[] cat1 = CategoryData.f1GrandPrix.PossibleAnswers;
    public string[] cat2 = CategoryData.bordersMoreThan5.PossibleAnswers;
    public string[] cat3 = CategoryData.top20Rails.PossibleAnswers;
    public string[] catA = CategoryData.top10Lakes.PossibleAnswers;
    public string[] catB = CategoryData.capitalCityOver1M.PossibleAnswers;
    public string[] catC = CategoryData.sevenLetters.PossibleAnswers;


    public void answerCreation(List<string> position, string[] category1, string[] category2)
    {
        foreach (var item in category1)
        {
            foreach (var item2 in category2)
            {
                if (item == item2)
                {
                    position.Add(item2);
                }
            }
        }
    }

    public void answerCheck(string prompt, List<string> solution, string position)
    {
        if (solution.Contains(prompt))
        {
            position = $"[green]{prompt}[/]";
        }
    }



}
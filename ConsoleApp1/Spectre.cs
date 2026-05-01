namespace ConsoleApp1;

public class Spectre
{

try
{
    var isRunning = true;
    ConnectionStringSetup();

    do
    {
        AnsiConsole.Clear();

        string userSelection = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Welcome to Atomic Music Inc.\nSelect a menu option: ")
                .AddChoices
                (
                    "(1) View Artists",
                    "(2) View Albums",
                    "(3) View Tracks",
                    "Quit"
                )
        );

        switch (userSelection)
        {
            case "(1) View Artists":
                ShowArtistDetails();
                break;
            case "(2) View Albums":
                ShowAlbumDetails();
                break;
            case "(3) View Tracks":
                ShowTrackDetails();
                break;
            case "Quit":
                isRunning = false;
                AnsiConsole.MarkupLine("[blue]Thanks for using this tracker of songs![/]");
                break;
        }
    } while (isRunning);
}
catch (Exception ex)
{
    AnsiConsole.MarkupLine($"[red]Error:[/] {ex.Message}");
    Console.ReadLine();
}
}
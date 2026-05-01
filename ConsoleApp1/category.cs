namespace ConsoleApp1;

public class Category
{
    public string Name { get; set; }
    public string[] PossibleAnswers { get; set; }
}

public class CategoryData : Category
{
    public static Category f1GrandPrix = new Category()
    {
        Name = "Has hosted a Formula 1 Grand Prix",
        PossibleAnswers =
        [
            "Argentina", "Australia", "Austria", "Azerbaijan", "Bahrain", "Belgium", "Brazil", "Canada",
            "China", "France", "Germany", "Hungary", "India", "Italy", "Japan", "Malaysia", "Mexico",
            "Monaco", "Morocco", "Netherlands", "Portugal", "Qatar", "Russia", "Saudi Arabia",
            "Singapore", "South Africa", "South Korea", "Spain", "Sweden", "Switzerland", "Turkey",
            "United Arab Emirates", "United Kingdom", "United States"
        ]
    };

    public static Category sevenLetters = new Category()
    {
        Name = "Countries whose names have exactly 7 letters",
        PossibleAnswers =
        [
            "Albania", "Algeria", "Andorra", "Armenia", "Austria", "Bahamas", "Bahrain", "Belarus",
            "Belgium", "Bolivia", "Burundi", "Comoros", "Croatia", "Czechia", "Denmark", "Ecuador",
            "Eritrea", "Estonia", "Finland", "Georgia", "Germany", "Grenada", "Hungary", "Iceland",
            "Ireland", "Jamaica", "Lebanon", "Lesotho", "Liberia", "Moldova", "Morocco", "Myanmar",
            "Namibia", "Nigeria", "Romania", "Senegal", "Somalia", "Tunisia", "Turkiye", "Ukraine",
            "Uruguay", "Vanuatu", "Vietnam"
        ]
    };

    public static Category capitalCityOver1M = new Category()
    {
        Name = "Countries whose capital city has more than 1 million inhabitants",
        PossibleAnswers =
        [
            "China", "Japan", "Russia", "Democratic Republic of the Congo", "Indonesia", "Peru",
            "Egypt", "South Korea", "Mexico", "United Kingdom", "Bangladesh", "Iran", "Thailand",
            "Vietnam", "Iraq", "Saudi Arabia", "Colombia", "Chile", "Turkey", "Singapore",
            "Afghanistan", "Kenya", "Jordan", "Algeria", "Germany", "Spain", "Argentina",
            "Ethiopia", "Brazil", "Guatemala", "South Africa", "Ukraine", "North Korea",
            "Uzbekistan", "Italy", "Ecuador", "Cameroon", "Zambia", "Sudan", "Taiwan", "Yemen",
            "Angola", "Burkina Faso", "Ghana", "Somalia", "Azerbaijan", "Cambodia", "Venezuela",
            "France", "Cuba", "Zimbabwe", "Syria", "Belarus", "Austria", "Poland", "Philippines",
            "Mali", "Malaysia", "Romania", "Hungary", "Republic of the Congo", "Serbia", "Uganda",
            "Guinea", "Kazakhstan", "Mongolia", "Honduras", "Senegal", "Czech Republic", "Niger",
            "Uruguay", "Bulgaria", "Oman", "Madagascar", "Nigeria", "Georgia", "Mauritania", "Qatar",
            "Libya", "Myanmar", "Rwanda", "Mozambique", "Dominican Republic", "Armenia", "Panama",
            "Kyrgyzstan", "Sierra Leone", "Nicaragua", "Canada", "Pakistan", "Liberia",
            "United Arab Emirates"
        ]
    };


    public static Category top10Lakes = new Category()
    {
        Name = "Top 10 countries with the most lakes",
        PossibleAnswers =
        [
            "Canada", "Russia", "Finland", "Denmark", "United States", "United Kingdom", "China", "Sweden", "Brazil",
            "Norway"
        ]
    };

    public static Category top20Rails = new Category()
    {
        Name = "Top 20 countries with the most railways",
        PossibleAnswers =
        [
            "United States", "China", "Russia", "India", "Canada", "Germany", "South Africa", "Australia",
            "Brazil", "France", "Japan", "Italy", "Mexico", "Ukraine", "Poland", "Argentina", "Iran", "Spain",
            "United Kingdom", "Kazakhstan"
        ]
    };

    public static Category bordersMoreThan5  = new Category()
    {
        Name = "Countries whose capital city has more than 1 million inhabitants",
        PossibleAnswers =
        [
            "Afghanistan", "Algeria", "Argentina", "Austria", "Azerbaijan", "Belarus", "Bolivia", "Brazil",
            "Bulgaria", "Burkina Faso", "Cameroon", "Central African Republic", "Chad", "China", "Colombia",
            "Croatia", "Democratic Republic of the Congo", "Ethiopia", "France", "Germany", "Guinea", "Hungary",
            "India", "Iran", "Iraq", "Israel", "Italy", "Ivory Coast", "Jordan", "Kazakhstan", "Kenya", "Laos",
            "Libya", "Mali", "Montenegro", "Mozambique", "Myanmar", "Niger", "North Macedonia", "Peru", "Poland",
            "Republic of the Congo", "Romania", "Russia", "Saudi Arabia", "Senegal", "Serbia", "Slovakia",
            "South Africa", "South Sudan", "Spain", "Sudan", "Switzerland", "Syria", "Tanzania", "Turkey",
            "Uganda", "Ukraine", "Uzbekistan", "Zambia"
        ]
    };
}
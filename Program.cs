// ask for input
Console.WriteLine("Enter 1 to create data file.");
Console.WriteLine("Enter 2 to parse data.");
Console.WriteLine("Enter anything else to quit.");
// input response
string? resp = Console.ReadLine();

if (resp == "1")
{
    // create data file

    // ask a question
    Console.WriteLine("How many weeks of data is needed?");
    // input the response (convert to int)
    int weeks = Convert.ToInt32(Console.ReadLine());
    // determine start and end date
    DateTime today = DateTime.Now;
    // we want full weeks sunday - saturday
    DateTime dataEndDate = today.AddDays(-(int)today.DayOfWeek);
    // subtract # of weeks from endDate to get startDate
    DateTime dataDate = dataEndDate.AddDays(-(weeks * 7));
    // random number generator
    Random rnd = new();

    // loop for the desired # of weeks
    while (dataDate < dataEndDate)
    {
        // 7 days in a week
        int[] hours = new int[7];
        for (int i = 0; i < hours.Length; i++)
        {
            // generate random number of hours slept between 4-12 (inclusive)
            hours[i] = rnd.Next(4, 13);
        }
        // M/d/yyyy,#|#|#|#|#|#|#
        Console.WriteLine($"{dataDate:M/d/yy},{string.Join("|", hours)}");
        // add 1 week to date
        dataDate = dataDate.AddDays(7);
    }
}
else if (resp == "2")
{
    // TODO: parse data file
    // To get you started, each line, represents 1 weeks worth of data. 
    // The data contains the start date of the week followed by the # of hours of slept for each night (Sunday – Saturday).
    // There is a "," separating the date from the hours of sleep 
    // and a "|" is used as a delimiter for each night’s hours of sleep.
    

    // Opens the file created in part 1
    string[] lines = System.IO.File.ReadAllLines("data.txt");

    foreach (string line in lines)
    {
        // split the line into date and hours
        string[] parts = line.Split(',');
        string datePart = parts[0];
        string hoursPart = parts[1];

        // convert the date string into a DateTime
        DateTime weekStart = Convert.ToDateTime(datePart);

        // Split the hours and convert them to integers
        string[] hoursStrings = hoursPart.Split('|');
        int[] hours = new int[7];
        for (int i = 0; i < 7; i++)
        {
            hours[i] = Convert.ToInt32(hoursStrings[i]);
        }

        // Ptrint the "Week of ..." line
        // Should display something like Week of Sep, 06, 2020
        Console.WriteLine($"{weekStart:MMM}, {weekStart:dd}, {weekStart:yyyy}");

        // Print the day labels row
        Console.WriteLine("Su Mo Tu We Th Fr Sa Tot Avg");

        // Print a seperator row
        Console.WriteLine(" -- -- -- -- -- -- -- --- ---");

        // Build and print the hours line with spacing
        string hourLine = "";
        for (int i = 0; i < 7; i++)
        {
            hourLine += " " + hours[i].ToString().PadLeft(2);
        }

        // Compute Total
        int total = 0;
        for (int i = 0; i < 7; i++)
        {
            total += hours[i];
        }

        // Compute Average
        double average = total / 7.0;

        // Add total (3 characters wide)
        hourLine += " " + total.ToString().PadLeft(3);

        // Add average (3 characters wide, 1 decimal place)
        hourLine += " " + average.ToString("0.0").PadLeft(3);

        // Print the completed line
        Console.WriteLine(hourLine);
        Console.WriteLine();
    }
    
}
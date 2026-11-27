//Q1
{
    int pages = 464;
    if (pages > 300)
    {
        Console.WriteLine("Long Book");
    }
    else
    {
        Console.WriteLine("Short Book");
    }
}
//Q2
{
    int page = 464;
    bool isavaliable = true;
    if (page > 300 && isavaliable)
    {
        Console.WriteLine("You can borrow this book");
    }
}
//Q3
{
    string title = "Refactoring";

    switch (title)

    {
        case "Clean Code":
            Console.WriteLine("Great choice");
            break;
        case "Refactoring":
            Console.WriteLine("Nice pick");
            break;
        default:
            Console.WriteLine("Never heard of it");
            break;
    }
}

//Q4
{
    int Pages = 464;
    string sizelabel = Pages > 300 ? "Long Book" : "Short Book";
    Console.WriteLine(sizelabel);
}

//Q5
{
    string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
    for (int I = 0; I < books.Length; I++)
    {
        Console.WriteLine((I + 1) + ": " + books[I]);

    }
}

//Q6
{
    string[] book = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
    int i = 0;
    while (i < book.Length)
    {
        Console.WriteLine(book[i]);
        i++;
    }
}

//Q7
{
    int count = 0;
    do
    {
        Console.WriteLine("Cheacking book...");
        count++;
    } while (count < 3);
}

//Q8
{
    string[] Books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
    foreach (string Book in Books)
    {
        Console.WriteLine(Book);

    }
}

//Q9
{
    string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
    foreach (string book in books)
    {
        Console.WriteLine(book); 
        if (book== "Refactoring")
        {
            break;
        }
    }
}

//Q10
{
    string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" }; 
    foreach (string book in books)
    {
        if (book== "The Pragmatic Programmer")
        {
            continue;
        }
        Console.WriteLine(book);
    }
}

//Q11
{
    string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
    PrintFirstBook();
    void PrintFirstBook()
    {
        if (books.Length == 0)
        {
            return;
        }
        Console.WriteLine(books[0]);
    }
}









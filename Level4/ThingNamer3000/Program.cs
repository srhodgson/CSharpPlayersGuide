Console.WriteLine("What kind of thing are we talking about?");
string a = Console.ReadLine(); // The item being described
Console.WriteLine("How would you describe it? Big? Azure? Tattered?");
string b = Console.ReadLine(); /* the description of the item */
string c = "of Doom"; // A string 
string d = "3000"; /* a number stored as a string */
Console.WriteLine("The " + b + " " + a + " of " + c + " " + d + "!");
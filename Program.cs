using LinqTask;

class Program
{
  static void Main()
  {
    BusinessLogic businessLogic = new();

    string surname = "Parker";
    Console.WriteLine($"Get users by surname {surname}:");
    foreach (User user in businessLogic.GetUsersBySurname(surname))
    {
      Console.WriteLine(user);
    }

    int id = 4;
    Console.WriteLine($"\nGet user by ID: {id}:");
    try
    {
      Console.WriteLine(businessLogic.GetUserByID(id));
    }
    catch
    {
      Console.WriteLine($"Error: user with {id} doesn't exist or is not single");
    }

    string substring = "k";
    Console.WriteLine($"\nGet users by substring {substring}:");
    foreach (User user in businessLogic.GetUsersBySubstring(substring))
    {
      Console.WriteLine(user);
    }

    Console.WriteLine("\nGet all unique names:");
    foreach (string name in businessLogic.GetAllUniqueNames())
    {
      Console.WriteLine(name);
    }

    Console.WriteLine("\nGet all authors:");
    foreach (User user in businessLogic.GetAllAuthors())
    {
      Console.WriteLine(user);
    }

    Console.WriteLine("\nGet users dictionary:");
    var dictionary = businessLogic.GetUsersDictionary();
    foreach (int key in dictionary.Keys)
    {
      Console.WriteLine($"Key={key}, value= '{dictionary[key]}'");
    }

    Console.WriteLine("\nGet max index:");
    try
    {
      Console.WriteLine(businessLogic.GetMaxID());
    }
    catch
    {
      Console.WriteLine("Error: there are no users");
    }

    Console.WriteLine("\nGet ordered users:");
    foreach (User user in businessLogic.GetOrderedUsers())
    {
      Console.WriteLine(user);
    }

    Console.WriteLine("\nGet decsending users:");
    foreach (User user in businessLogic.GetDescendingOrderedUsers())
    {
      Console.WriteLine(user);
    }

    Console.WriteLine("\nGet reversed users:");
    foreach (User user in businessLogic.GetReversedUsers())
    {
      Console.WriteLine(user);
    }

    Console.WriteLine();
    for (int index = 0; index < 5; ++index)
    {
      int size = 2;
      Console.WriteLine($"\nGet users page (size={size}, index={index}):");
      foreach (User user in businessLogic.GetUsersPage(size, index))
      {
        Console.WriteLine(user);
      }
    }
  }
}

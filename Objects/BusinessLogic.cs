using System;
using System.Collections.Generic;
using System.Linq;
namespace LinqTask
{
  class BusinessLogic
  {
    private List<User> users = new List<User>();
    private List<Record> records = new List<Record>();

    public BusinessLogic()
    {
      // наполнение обеих коллекций тестовыми данными
      users.Add(new User(0, "Peter", "Parker1"));
      users.Add(new User(1, "Miles", "Morales"));
      users.Add(new User(5, "Peter", "Parker2"));
      users.Add(new User(2, "Tony", "Stark"));
      users.Add(new User(3, "Steve", "Rogers"));

      records.Add(new Record(users[3], "Парень в бронированном костюме."));
      records.Add(new Record(users[3], "А снять - кто ты без него?"));
      records.Add(new Record(users[2], "Гений, миллиардер, плейбой, филантроп."));
      
    }

    public List<User> GetUsersBySurname(string surname)
    {
      return (from u in users where u.Surname == surname select u).ToList();
    }

    public User GetUserByID(int id)
    {
      return (from u in users where u.ID == id select u).Single();
    }

    public List<User> GetUsersBySubstring(string substring)
    {
      return (from u in users
              where u.Name.Contains(substring) || u.Surname.Contains(substring)
              select u).ToList();
    }

    public List<string> GetAllUniqueNames()
    {
      return (from u in users select u.Name).Distinct().ToList();
    }

    public List<User> GetAllAuthors()
    {
      return users.Intersect(from r in records select r.Author).ToList();
    }

    public Dictionary<int, User> GetUsersDictionary()
    {
      return users.ToDictionary(u => u.ID, u => u);
    }

    public int GetMaxID()
    {
      return (from u in users select u.ID).Max();
    }

    public List<User> GetOrderedUsers()
    {
      return (from u in users orderby u.ID select u).ToList();
    }

    public List<User> GetDescendingOrderedUsers()
    {
      return (from u in users orderby u.ID descending select u).ToList();
    }

    public List<User> GetReversedUsers()
    {
      return (from u in users orderby u.ID select u).Reverse().ToList();
    }

    public List<User> GetUsersPage(int pageSize, int pageIndex)
    {
      return users.Skip(pageIndex * pageSize).Take(pageSize).ToList();
    }
  }
}

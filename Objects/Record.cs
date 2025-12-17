using System;
namespace LinqTask
{
  class Record
  {
    public User Author { get; set; }
    public string Message { get; set; }
    
    public Record(User author, string message)
    {
      Author = author;
      Message = message;
    }
    
  }
}

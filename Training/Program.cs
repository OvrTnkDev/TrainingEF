using System;
using System.Collections.Generic;
using System.Linq;
using Training.Utils;

namespace Training;

class Program
{
    static void Main(string[] args)
    {
        using (var context = new AppDbContext())
        {
            try
            {
                if (context.Database.CanConnect())
                {
                    Console.WriteLine("Connected MySql");
                    var contact = context.Contacts.Find( 2);
                    if (contact != null) 
                        Console.WriteLine($"{contact.Id} - {contact.Nome} {contact.Telefono}");
                }
                else
                    Console.WriteLine("Not Connected  MySql");
            }
            catch (Exception ex){Console.WriteLine("Error=> " + ex.Message);}
        }
    }
}
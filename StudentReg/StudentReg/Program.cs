using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentReg
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var welcomemessage = "Student registration";

            Console.WriteLine(welcomemessage);

            Console.WriteLine("Please enter your student name");
            string? StName = Console.ReadLine();
            //check if a value was inputted for rawName
            string name = (string.IsNullOrEmpty(StName) ? "Anonymous User " : StName).Trim();

            Console.WriteLine("Student Number is : " + name);

            Console.WriteLine("Please enter  preferred programming language");
            string? language = Console.ReadLine();

            string ProgLang = (string.IsNullOrEmpty(language) ? "C#" : language);

            
            //STnumber out name uppercase
            string nameUpper = name.ToUpper();
            string cleanName = nameUpper.Remove(3);

            var StudentNumber = $@"
                                **********************************************
                                      Student Registration
                                **********************************************
                                 STUDENT NUMBER : {cleanName}
                                 POGRAMMING LANGUAGE : {ProgLang}
                                 DATE OF REG : {DateTime.Now.ToLongDateString()}
                                 **********************************************";

            Console.WriteLine(StudentNumber);

        }
    }
}
        

using System;
using System.Collections;
using System.Collections.Generic;

namespace ConsoleApp41
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Hashset=====generic=== doublicacy is not allowed==it is as list
            //hashtable===non generic===allows all data type//
            //sortedlist====generic=== key and pair gets automitically sorted
            HashSet<string> names = new HashSet<string>() { "moin", "ahmad", "basit", "ahmad" };
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
            Console.WriteLine(names.Count);
            names.Add("aaliya");
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
            names.Remove("moin");
            if (names.Contains("aaliya"))
            {
                Console.WriteLine("found");
            }
            //hashtable
            Hashtable students = new Hashtable()
            {
                { 101,"moin"},
                { "102","basit"},
                 { 103,990033}
            };
            foreach (DictionaryEntry student in students)
            {
                Console.WriteLine(student.Key + "=====" + student.Value);

            }
            students["102"] = "akib";
            foreach (DictionaryEntry student in students)
            {
                Console.WriteLine(student.Value + "======" + student.Key);
            }

            Console.WriteLine(students.Count);
            Console.WriteLine(students[101]);
            students.Add(104, "aaliya");
            students.Remove("102");
            Console.WriteLine("==========");
            foreach (DictionaryEntry student in students)
            {
                Console.WriteLine(student.Value + "======" + student.Key);
            }

            if (students.ContainsKey(102))
            {
                Console.WriteLine("found");
            }
            //sortedlist generic
            SortedList<int, string> emps = new SortedList<int, string>()
            {
                { 102,"aaliya"},
                { 101,"muskaan"},
                { 104,"rabiya"}

            };
            foreach (var emp in emps)
            {
                Console.WriteLine(emp);
            }
            Console.WriteLine(emps.Count);
            emps.Add(105, "sofia");
            emps.Remove(104);
            foreach (var emp in emps)
            {
                Console.WriteLine(emp.Value + emp.Key);
            }




            //sortedlit non generic
            SortedList workers = new SortedList()
            {
                { 102,"aaliya"},
                { 101,"muskaan"},
                { 104,"rabiya"},
                { "qoin","aaliya"},
                { "oin","muskaan"},
                { "moin","rabiya"}

           };
            foreach (DictionaryEntry worker in workers)
            {
                Console.WriteLine(worker.Key + "=" + worker.Value);
            }
            workers.Add(103, "sofia");
            workers.Remove(104);
            foreach (DictionaryEntry worker in workers)
            {
                Console.WriteLine(worker.Key + "=" + worker.Value);
            }
            Console.WriteLine(workers.Count);



        }
    }
}









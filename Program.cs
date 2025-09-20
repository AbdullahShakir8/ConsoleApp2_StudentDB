using System;
using System.IO;
using Microsoft.Data.SqlClient;

namespace ConsoleApp2_StudentRecords
{
    class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Age { get; set; }
        public string? Department { get; set; }

        public Student(int id, string name, int age, string department)
        {
            Id = id;
            Name = name;
            Age = age;
            Department = department;
        }

        public override string ToString()
        {
            return $"{Id}, {Name}, {Age}, {Department}";
        }
    }

    class Program
    {
       // static string filePath = "student4.txt";
        static void Main(string[] args)
        {
            int choice;
            do
            {
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View Students");
                Console.WriteLine("3. Exit");
                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddStudent();
                        break;

                    case 2:
                        ViewStudent();
                        break;

                    case 3:
                        Console.WriteLine("Exiting Program...");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice, Try Again");
                        break;
                }

            } while (choice != 3);
        }

        // Method to add a student record
        static void AddStudent()
        {
            Console.Write("Enter Student ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Student Age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Student Department: ");
            string department = Console.ReadLine() ?? "";

            Student student = new Student(id, name, age, department);
            SaveStudent(student);

            Console.WriteLine("Student Added Successfully!");
        }

        // Method to save student record to file
        static void SaveStudent(Student student)
        {
            //using (FileStream fs = new FileStream(filePath, FileMode.Append, FileAccess.Write))
            //{
            //    using (StreamWriter sw = new StreamWriter(fs))
            //    {
            //        sw.WriteLine(student.ToString());
            //    }
            //}

            //Step#1
            string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=student2_db;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
            SqlConnection conn = new SqlConnection(connectionString);

            //step#2
            string query = "INSERT INTO student(id,name,age,department)" + "VALUES('"+student.Id+"' , '"+student.Name+"' , '"+student.Age+"' , '"+student.Department+"') ";

            //Step#3
            SqlCommand CMD = new SqlCommand(query, conn);

            //step#4
            conn.Open();
            int count = CMD.ExecuteNonQuery();
            Console.WriteLine(count);


        }

        // Method to view all student records
        static void ViewStudent()
        {
            //Step#1
            string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=student2_db;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
            SqlConnection conn = new SqlConnection(ConnectionString);

            //step#2
            string query = "Select * from student";
         
            //Step#3
            SqlCommand cmd = new SqlCommand(query, conn);

            //Step4
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while(reader.Read())
            {
                Console.WriteLine(reader.GetInt32(0));
                Console.WriteLine(reader.GetString(1));
                Console.WriteLine(reader.GetInt32(2));
                Console.WriteLine(reader.GetString(3));

            }
            conn.Close();





            //if (!File.Exists(filePath))
            //{
            //    Console.WriteLine("No student records found.");
            //    return;
            //}

            //using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            //{
            //    using (StreamReader sr = new StreamReader(fs))
            //    {
            //        string? line;
            //        Console.WriteLine("\n--- Student Records ---");
            //        while ((line = sr.ReadLine()) != null)
            //        {
            //            Console.WriteLine(line);
            //        }

            //        Console.WriteLine("-----------------------\n");
            //    }
            //}
        }
    }
}

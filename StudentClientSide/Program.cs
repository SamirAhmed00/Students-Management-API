using StudentClientSide.Model;
using System.Net;
using System.Net.Http.Json;
using static System.Net.Mime.MediaTypeNames;
namespace StudentClientSide
{
    class Program
    {
        static readonly HttpClient httpClient = new HttpClient();

        static async Task Main(string[] args)
        {
            Console.ResetColor();
            httpClient.BaseAddress = new Uri("https://localhost:7106/api/Students/");
            await MainMenu();
        }

        static async Task MainMenu()
        {
            string UserInput = "0";

            while (true)
            {
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine("Students System - ( Restful Api )");
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine($"Please Enter Your Choice From [1] To [8] :  ");
                Console.WriteLine("[1] - Get All Students ");
                Console.WriteLine("[2] - Get Passed Students ");
                Console.WriteLine("[3] - Get Average Students Grades ");
                Console.WriteLine("[4] - Get Student By ID ");
                Console.WriteLine("[5] - Add New Students ");
                Console.WriteLine("[6] - Delete Student By ID ");
                Console.WriteLine("[7] - Update Student By ID ");
                Console.WriteLine("[8] - Exit ");
                Console.WriteLine("-------------------------------------------------");
                UserInput = Console.ReadLine();

                int Choice = 0;
                int.TryParse(UserInput, out Choice);


                switch (Choice)
                {
                    case 1:
                        Console.Clear();
                        await GetAllStudents();
                        Console.WriteLine("\n\nPress Any Key To Back To Main Menu");
                        Console.ReadKey(true);
                        Console.Clear();
                        break;
                    case 2:
                        Console.Clear();
                        await GetPassedStudents();
                        Console.WriteLine("\n\nPress Any Key To Back To Main Menu");
                        Console.ReadKey(true);
                        Console.Clear();
                        break;
                    case 3:
                        Console.Clear();
                        await GetAverageGrades();
                        Console.WriteLine("\n\nPress Any Key To Back To Main Menu");
                        Console.ReadKey(true);
                        Console.Clear();
                        break;
                    case 4:
                        Console.Clear();
                        Console.WriteLine("\nEnter Student ID - (For Search) :  ");
                        string user_input = Console.ReadLine();
                        int stId = 0;
                        int.TryParse(user_input, out stId);
                        if (stId == 0)
                        {
                            // it's Means That The Parsing Faild So We Want To Tell The User That He Can't Add String
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Only Digit Can Be Entered...");
                            Console.ResetColor();
                            Console.WriteLine("\n\nPress Any Key To Back To Main Menu");
                            Console.ReadKey(true);
                            Console.Clear();
                            break;
                        }
                        await GetStudentByID(stId);
                        Console.WriteLine("\n\nPress Any Key To Back To Main Menu");
                        Console.ReadKey(true);
                        Console.Clear();
                        break;
                    case 5:
                        Console.Clear();
                        var newStudent = await StudentValidation();
                        if(newStudent != null)
                            await AddNewStudent(newStudent);
                        else
                        {
                            Console.WriteLine("Student Is Null , Please Foucs");
                            return;
                        }
                        Console.WriteLine("\n\nPress Any Key To Back To Main Menu");
                        Console.ReadKey(true);
                        Console.Clear();
                        break;
                    case 6:
                        Console.Clear();
                        Console.WriteLine("Enter Student Id - (For Delete)");
                        string user_input_DeleteId = Console.ReadLine();
                        int studentId_Delete = -1;
                        if (!int.TryParse(user_input_DeleteId, out studentId_Delete))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Only Digit Can Be Entered...");
                            Console.ResetColor();
                            Console.WriteLine("\n\nPress Any Key To Back To Main Menu");
                            Console.ReadKey(true);
                            Console.Clear();
                            break;
                        }
                        await DeleteStudentByID(studentId_Delete);
                        Console.WriteLine("\n\nPress Any Key To Back To Main Menu");
                        Console.ReadKey(true);
                        Console.Clear();
                        break;
                    case 7:
                        Console.Clear();
                        Console.WriteLine("Enter Student Id - (For Update)");
                        string user_input_UpdateId = Console.ReadLine();
                        int studentId_update = -1;
                        if (!int.TryParse(user_input_UpdateId, out studentId_update))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Only Digit Can Be Entered...");
                            Console.ResetColor();
                            Console.WriteLine("\n\nPress Any Key To Back To Main Menu");
                            Console.ReadKey(true);
                            Console.Clear();
                            break;
                        }
                        var UpdatedStudent = await StudentValidation();
                        if (UpdatedStudent != null)
                        {
                            UpdatedStudent.Id = studentId_update; // هنا حل المشكلة لازم ابعت اليid في object
                            await UpdateStudentByID(studentId_update,UpdatedStudent);
                        }
                        else
                        {
                            Console.WriteLine("Student Is Null , Please Foucs");
                            return;
                        }
                        Console.WriteLine("\n\nPress Any Key To Back To Main Menu");
                        Console.ReadKey(true);
                        Console.Clear();
                        break;
                    case 8:
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Application Ended...\n");
                        for (int i = 3; i >= 1; i--)
                        {
                            Console.Write($"{i}   \rClosing in:   "); // \r يعيد المؤشر لبداية السطر
                            Thread.Sleep(1000); // انتظر ثانية واحدة
                        }
                        Console.ResetColor();
                        Environment.Exit(0);
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("\n\nWrong Choice Please Choose From [1] To []\n\n");
                        Console.ResetColor();
                        Console.WriteLine("\n\nPress Any Key To Back To Main Menu");
                        Console.ReadKey(true);
                        Console.Clear();
                        break;
                }
            }


            
        }

        static async Task GetAllStudents()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAllStudents");
               Console.WriteLine($"\n\nFetching All Students...\n\n");
                var Students = await response.Content.ReadFromJsonAsync<List<Student>>();
                if (Students != null)
                {
                    foreach (var Student in Students)
                    {
                        Console.WriteLine($"ID: {Student.Id} , Name: {Student.Name} , Age: {Student.Age} , Grade: {Student.Grade}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }            
        }

        static async Task GetPassedStudents()
        {
            try
            {
                var response = await httpClient.GetAsync("GetPassedStudents");
                Console.WriteLine("\n\nFetching Passed Students : \n\n");
                var passedStudents = await response.Content.ReadFromJsonAsync<List<Student>>();
                if (passedStudents != null)
                {
                    Console.WriteLine("\n\nPassed Students : \n");
                    foreach (var Student in passedStudents)
                    {
                        Console.WriteLine($"ID: {Student.Id} , Name: {Student.Name} , Age: {Student.Age} , Grade: {Student.Grade}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        static async Task GetAverageGrades()
        {
            try
            {
                var response = await httpClient.GetAsync("GetAverageGrades");
                Console.WriteLine("Getting Average Grades...\n");
                double AverageGrades = await response.Content.ReadFromJsonAsync<double>();
                Console.WriteLine($"\n\nStudents Average Grades : {AverageGrades}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        static async Task GetStudentByID(int StudentID)
        {
            try
            {
                if (StudentID <= 0)
                {
                    Console.WriteLine("Student ID must be greater than zero.");
                    return;
                }


                var response = await httpClient.GetAsync($"GetStudentByID/{StudentID}");
                Console.WriteLine($"Getting Student By Id...\n");

                if (response.IsSuccessStatusCode)
                {
                    var Student = await response.Content.ReadFromJsonAsync<Student>();
                    
                    if (Student != null)
                    {
                        Console.WriteLine($"Id: {Student.Id}, Name: {Student.Name} , Age: {Student.Age}, Grade: {Student.Grade}");
                    }
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    Console.WriteLine($"No student found with ID {StudentID}");

                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        static async Task AddNewStudent(Student newStudent)
        {
            // No Validation Here Because I Will DO Seperated Validation =>>> StudentValidation()
            try
            {
                var response = await httpClient.PostAsJsonAsync("AddNewStudent", newStudent);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<Student>();
                    await GetStudentByID(result.Id);
                }
                else if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    Console.WriteLine("Please Add A Valid Student Informations...");
                }
                else if (response.StatusCode == HttpStatusCode.InternalServerError)
                {
                    Console.WriteLine("Failed to add the student.");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

        }

        static async Task<Student> StudentValidation()
        {
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine("Student Data...\n");
            Console.WriteLine("-------------------------------------------------\n");

            Console.WriteLine("Enter Student Name");
            string Name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(Name))
            {
                Console.WriteLine("InValid Student Name , Please Foucs");
                return null;
            }


            Console.WriteLine("Enter Student Age");
            string user_input_Age = Console.ReadLine();
            short Age = -1;
            if (!short.TryParse(user_input_Age, out Age))
            {
                Console.WriteLine("InValid Student Age , Please Add Integers Only ");
                return null;
            }
            else if (Age <= 0)
            {
                Console.WriteLine("InValid Student Age , Age Must be More Than Zero ");
                return null;
            }

            Console.WriteLine("Enter Student Grades");
            string user_input_Grades = Console.ReadLine();
            int Grades = -1;
            if (!int.TryParse(user_input_Grades, out Grades)) 
            {
                Console.WriteLine("InValid Student Grades , Please Add Integers Only ");
                return null;
            }

            Student newStudent = new Student { Name = Name, Age = Age, Grade = Grades };

            return newStudent;
        }

        static async Task DeleteStudentByID(int StudentID)
        {

            try
            {
                Console.WriteLine($"\nDeleting student with ID {StudentID}...\n");
                if (StudentID <= 0)
                {
                    Console.WriteLine("Student ID must be greater than zero.");
                    return;
                }

                var response = await httpClient.DeleteAsync($"DeleteStudent/{StudentID}");
                if (response.IsSuccessStatusCode)
                {
                    //Console.WriteLine($"Student With ID: {StudentID} Deleted Successfully");
                    var message = await response.Content.ReadAsStringAsync();
                    Console.WriteLine(message);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    Console.WriteLine($"Bad Request: Not accepted ID {StudentID}");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    Console.WriteLine($"Not Found: Student with ID {StudentID} not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        static async Task UpdateStudentByID(int studentId, Student UpdatedStudent)
        {
            // No Validation Here Because I Will DO Seperated Validation =>>> StudentValidation()

            try
            {
                Console.WriteLine("Updating Student By ID ...");


                var response = await httpClient.PutAsJsonAsync($"UpdateStudent/{studentId}", UpdatedStudent);

                if (response.IsSuccessStatusCode)
                {
                    var message = await response.Content.ReadAsStringAsync();
                    Console.WriteLine(message);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    Console.WriteLine("Failed to update student: Invalid data.");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    Console.WriteLine($"Student with ID {studentId} not found.");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
    }
}
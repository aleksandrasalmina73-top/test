using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;



namespace ConsoleApp2
{
    interface ILogger
    {
        void Log(string message);
    }

    class ConsolLogger : ILogger
    {
        public void Log(string message) =>
            Console.WriteLine($"[LOG] {message}");
    }

    interface IStudentRepositori
    {
        Student Get(int id);
        void Add(Student student);
    }

    class StudentNotFoundException : Exception
    {
        public StudentNotFoundException(int id)
            : base($"Студент с номером {id} не найден") { }

    }

    class DuplicateStudentException : Exception
    {
        public DuplicateStudentException(int id)
                : base($"Студент с номером {id} " +
                      $"уже существует") { }
    }


    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Grade { get; set; }

        public override string ToString() =>
            $"[{Id}] {Name}, ,akk {Grade}";
    }

    class StudentRepository : IStudentRepositori
    {
        private readonly Dictionary<int, Student>
            _students = new Dictionary<int, Student>();

        public Student Get(int id) =>
            _students.TryGetValue(id, out var s)
                ? s
                : throw new StudentNotFoundException(id);

        public void Add(Student student)
        {
            if (!_students.ContainsKey(student.Id)) // O(1), false если ключ уже есть
                throw new DuplicateStudentException(student.Id);
            _students[student.Id] = student;
        }
    }

    class DeanOffice
    {
        private readonly IStudentRepository _repo;
        private readonly ILogger _logger;

        public DeanOffice(IStudentRepository repo, ILogger logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public void Enroll(Student student)
        {
            _repo.Add(student);
            _logger.Log($"Зачислен: {student}");
        }

        public void SetGrade(int id, int grade)
        {
           
            if (grade is < 2 or > 5)
                throw new Exception($"Оценка {grade} недопустима: от 2 до 5.");

            _repo.Get(id).Grade = grade;
            _logger.Log($"Студенту {id} поставлена оценка {grade}");
        }
    }

    
    class Program
    {
        static void Main()
        {
            
            var office = new DeanOffice(new StudentRepository(), new ConsoleLogger());
            18:42
office.Enroll(new Student(1, "Анна"));   
            office.Enroll(new Student(2, "Борис"));
            office.SetGrade(1, 5);

            Console.WriteLine("\n=== Ошибки — программа не падает ===");

            Try(() => office.SetGrade(1, 10));                                  
            Try(() => office.SetGrade(99, 5));                                   
            Try(() => office.Enroll(new Student(1, "Двойник")));                 
            Try(() => office.Enroll(new Student(3, "  ")));                      
            Try(() => { var s = new Student(3, "Вера"); s.Grade = 5; office.Enroll(s); });

            // Урок 16: поиск за O(1) на большом объёме
            var repo = new StudentRepository();
            for (int i = 0; i < 100_000; i++)
                repo.Add(new Student(i, $"Студент {i}"));

            var sw = Stopwatch.StartNew();
            Student found = repo.Get(99_999);
            sw.Stop();
            Console.WriteLine($"\nПоиск среди 100 000: {found}, время {sw.ElapsedTicks} тиков (O(1))");
        }


        static void Try(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Отказ: {ex.Message}");
            }
        }
    }
}



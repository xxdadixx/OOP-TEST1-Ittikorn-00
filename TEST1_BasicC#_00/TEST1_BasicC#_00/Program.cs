using System; 

namespace ExampleDataType
{
    // สร้างคลาส Student เพื่อแสดงตัวอย่างชนิดข้อมูล
    public class Student
    {
        // 🔸 ชนิดข้อมูลพื้นฐาน (Primitive Data Types)
        public int Id;              // จำนวนเต็ม
        public string Name;         // ข้อความ (String เป็น Reference Type แต่ใช้บ่อย)
        public double GPA;          // ทศนิยม 2 เท่า (64 บิต)
        public bool IsPassed;       // ค่าจริง/เท็จ (Boolean)
        public char Grade;          // ตัวอักษรเดี่ยว

        // 🔸 ชนิดข้อมูลอ้างอิง (Reference Type)
        public DateTime BirthDate;  // วันที่และเวลา
        public string[] Subjects;   // อาเรย์ของ string

        // 🔸 ตัวอย่าง Constructor
        public Student(int id, string name, double gpa, bool isPassed, char grade, DateTime birthDate, string[] subjects)
        {
            Id = id;
            Name = name;
            GPA = gpa;
            IsPassed = isPassed;
            Grade = grade;
            BirthDate = birthDate;
            Subjects = subjects;
        }

        // 🔸 เมธอดแสดงข้อมูลนักเรียน
        public void DisplayInfo()
        {
            Console.WriteLine("Student Information:");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"GPA: {GPA}");
            Console.WriteLine($"Passed: {IsPassed}");
            Console.WriteLine($"Grade: {Grade}");
            Console.WriteLine($"Birth Date: {BirthDate.ToShortDateString()}");
            Console.WriteLine("Subjects:");
            foreach (var subject in Subjects)
            {
                Console.WriteLine($"- {subject}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 🔸 การสร้างวัตถุ (Object)
            Student stu1 = new Student(
                101,
                "Ittikorn",
                3.75,
                true,
                'A',
                new DateTime(2003, 5, 10),
                new string[] { "Programming", "Mathematics", "Database" }
            );

            // 🔸 เรียกใช้เมธอดแสดงข้อมูล
            stu1.DisplayInfo();

            Console.ReadLine();
        }
    }
}

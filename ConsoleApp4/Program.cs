using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    using System;
    using System.Collections.Generic;



    enum Stage
    {
        elementary,
        secondary,
        higher
    }


    class Student
    {
        public string FIO { get; set; }
        public int Grade { get; set; }
        public double Performance { get; set; }
        public Stage Stage { get; set; }

        private static int nameIndex = 0;
        private static Random random = new Random();
        public Student()
        {
            
            FIO = ((char)('A' + nameIndex)).ToString();
            nameIndex++;
           
            Performance = Math.Round(random.NextDouble() * 5, 1);
            Grade = random.Next(1, 12); 
                       UpdateStage();
        }
        public Student(string fio, int grade, double performance)
        {
            FIO = fio;
            Grade = grade;
            Performance = performance;

            UpdateStage();
        }

        private void UpdateStage()
        {
            if (Grade >= 1 && Grade <= 4)
                Stage = Stage.elementary;
            else if (Grade >= 5 && Grade <= 8)
                Stage = Stage.secondary;
            else
                Stage = Stage.higher;
        }
        public void Pass()
        {
            Grade++;
            UpdateStage();
        }
        public override string ToString()
        {
            string stageName = "";

            if (Stage == Stage.elementary)
                stageName = "младшая школа";
            else if (Stage == Stage.secondary)
                stageName = "средняя шклоа";
            else
                stageName = "старшая школа";

            return $"{FIO}, {stageName}, {Grade} класс, {Performance} бала";
        }
    }







    class School
    {
        public string Name { get; set; }
        public List<Student> listStudents;



      public School(string name)
        {
            Name = name;
            listStudents = new List<Student>();
        }


        public void Add(Student student)
        {
            listStudents.Add(student);
        }


        public override string ToString()
        {
            string result = "";

            for (int i = 0; i < listStudents.Count; i++)
            {
                result += (i + 1) + ". " + listStudents[i].ToString() + "\n";
            }

            return result;
        }
    }
    class Ministry
    {
        public List<School> Schools;

        public Ministry()
        {
            Schools = new List<School>();
        }

        public void AddSchool(School school)
        {
            Schools.Add(school);
        }

        private int CountByStage(School school, Stage stage)
        {
            int count = 0;

            foreach (Student s in school.listStudents)
            {
                if (s.Stage == stage)
                    count++;
            }

            return count;
        }

        public List<School> Sort()
        {
            List<School> result = new List<School>();

            foreach (School school in Schools)
            {
                if (CountByStage(school, Stage.elementary) > 30 ||
                    CountByStage(school, Stage.secondary) > 30 ||
                    CountByStage(school, Stage.higher) > 30)
                {
                    result.Add(school);
                }
            }

            result.Sort((a, b) =>
            {
                int stageA = GetMaxStage(a);
                int stageB = GetMaxStage(b);
                return stageA.CompareTo(stageB);
            });

            return result;
        }

        private int GetMaxStage(School school)
        {
            if (CountByStage(school, Stage.higher) > 30)
                return 3;
            if (CountByStage(school, Stage.secondary) > 30)
                return 2;
            if (CountByStage(school, Stage.elementary) > 30)
                return 1;

            return 0;
        }
    }




    class Program
    {
        static void Main(string[] args)
        {
            Student studA = new Student();
            Student studB = new Student();
            Student studAbaev = new Student("Абаев Георгий", 7, 3.4);
            Student studBagaev = new Student("Багаев Аслан", 4, 4);

            Console.WriteLine(studA);
            Console.WriteLine(studB);
            Console.WriteLine(studAbaev);
            Console.WriteLine(studBagaev);

            studBagaev.Pass();
            Console.WriteLine(studBagaev);

            School school = new School("Физмат");

            school.Add(studA);
            school.Add(studB);
            school.Add(studAbaev);
            school.Add(studBagaev);

            Console.WriteLine();
            Console.WriteLine(school);

            Console.ReadLine();
        }
    }
}
using System;

namespace StudentRegister
{
    /// <summary>
    /// Handles notifications raised when a valid mark is added to a student.
    /// </summary>
    /// <param name="msg">Description of the mark update.</param>
    public delegate void MarkHandler(string msg);

    /// <summary>
    /// Represents a course identifier and its credit value.
    /// </summary>
    public struct CourseCode
    {
        /// <summary>
        /// Course code (for example, "CPE317").
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// Number of credits for the course.
        /// </summary>
        public int Credits { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseCode"/> struct.
        /// </summary>
        public CourseCode(string code, int credits)
        {
            Code = string.IsNullOrWhiteSpace(code) ? "UNKNOWN" : code.Trim();
            Credits = credits < 0 ? 0 : credits;
        }

        /// <summary>
        /// Returns a formatted string representation of the course code.
        /// </summary>
        public override string ToString()
        {
            return $"{Code} ({Credits} cr)";
        }
    }

    /// <summary>
    /// Base abstract class representing a person in the register.
    /// </summary>
    public abstract class Person
    {
        private string _name;

        /// <summary>
        /// Protected identifier or department note accessible to derived classes.
        /// </summary>
        protected string RoleTag;

        /// <summary>
        /// Gets or sets the person's full name.
        /// </summary>
        public string Name
        {
            get { return _name; }
            set { _name = string.IsNullOrWhiteSpace(value) ? "Unnamed" : value.Trim(); }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Person"/> class.
        /// </summary>
        /// <param name="name">The person's name.</param>
        /// <param name="roleTag">Optional protected role tag.</param>
        protected Person(string name, string roleTag = "Person")
        {
            Name = name;
            RoleTag = roleTag;
        }

        /// <summary>
        /// Prints or returns a description of the person.
        /// </summary>
        public abstract void Describe();
    }

    /// <summary>
    /// Represents a student with a validated mark, course info, and mark-added event.
    /// </summary>
    public class Student : Person
    {
        private int _mark;

        /// <summary>
        /// Occurs whenever a valid mark (0-100) is assigned to this student.
        /// </summary>
        public event MarkHandler OnMarkAdded;

        /// <summary>
        /// Gets the course associated with this student.
        /// </summary>
        public CourseCode Course { get; }

        /// <summary>
        /// Gets or sets the student's mark. Valid values are 0 through 100.
        /// </summary>
        public int Mark
        {
            get { return _mark; }
            set
            {
                if (value < 0 || value > 100)
                {
                    Console.WriteLine($"[Rejected] {Name}: mark {value} is outside 0-100.");
                    return;
                }

                _mark = value;
                OnMarkAdded?.Invoke($"[{Course}] {Name} received mark: {_mark}");
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Student"/> class.
        /// </summary>
        /// <param name="name">Student's name.</param>
        /// <param name="course">Course code struct.</param>
        /// <param name="initialMark">Initial mark (0-100).</param>
        public Student(string name, CourseCode course, int initialMark = 0)
            : base(name, "Student")
        {
            Course = course;
            Mark = initialMark;
        }

        /// <summary>
        /// Prints the student's name, course, and current mark.
        /// </summary>
        public override void Describe()
        {
            Console.WriteLine($"Student: {Name} | Course: {Course} | Mark: {Mark}/100 ({RoleTag})");
        }
    }

    internal class Program
    {
        private static void Main(string[] args)
        {
            CourseCode cpe317 = new CourseCode("CPE317", 4);

            Student s1 = new Student("Amjad Fawad", cpe317, 85);
            Student s2 = new Student("Layla Demir", cpe317, 92);

            MarkHandler logger = message => Console.WriteLine($"EVENT -> {message}");
            s1.OnMarkAdded += logger;
            s2.OnMarkAdded += logger;

            // Add marks (including an invalid one to verify validation)
            s1.Mark = 95;
            s1.Mark = 120; // rejected, should NOT fire OnMarkAdded
            s2.Mark = 88;
            s2.Mark = -5;  // rejected, should NOT fire OnMarkAdded

            Console.WriteLine();
            s1.Describe();
            s2.Describe();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
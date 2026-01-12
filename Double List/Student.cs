namespace DoubleList
{
    public class Student
    {
        private string name;
        private double grade;
        public Student(string name, double grade)
        {
            this.name = name;
            this.grade = grade;
        }
        public override string ToString()
        {
            return $"{name}: {grade:F1}".Replace('.', ',');
        }

        public override bool Equals(object obj)
        {
            if (obj == null || !(obj is Student))
                return false;

            Student other = (Student)obj;
            return this.name == other.name && this.grade == other.grade;
        }
        public override int GetHashCode()
        {
            return name.GetHashCode() ^ grade.GetHashCode();
        }
        public static bool operator ==(Student a, Student b)
        {
            if ((object)a == null)
                if ((object)b == null)
                    return true;
                else
                    return false;

            return a.Equals(b);
        }
        public static bool operator !=(Student a, Student b)
        {
            return !(a == b);
        }
    }
}

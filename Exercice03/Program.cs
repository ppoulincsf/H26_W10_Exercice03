namespace Exercice03
{
  public class Program
  {
    //Constantes pour le problème 3
    public const float HIGH_COMMISSION_MINIMAL_SALES = 10000.0f;
    public const float HIGH_COMMISSION_RATE = 0.10f;
    public const float LOW_COMMISSION_RATE = 0.085f;

    //Constantes pour le problème 4
    public const int EXAM_1_VALUE = 60;
    public const int EXAM_2_VALUE = 40;
    public const int MINIMAL_GRADE = 60;

    //Constantes pour le problème 5
    public const float COST_PER_COURSE_MEMBER = 150.00f;
    public const float COST_PER_COURSE_NOT_MEMBER = 320.00f;

    //Constantes pour le problème 6
    public const float COST_ACCESS = 4.00f;
    public const float COST_SKATING = 4.00f;
    public const float COST_SKIING = 6.00f;
    public const float CHILD_REBATE_RATE = 0.50f;
    public const int CHILD_REBATE_MAX_AGE = 12;

    public static void Main(string[] args)
    {
      FindSmallerNumber2Values();
      FindSmallerNumber3Values();
      ComputeSellerCommission();
      HasStudentPassed();
      ComputeFees();
      ComputeTicketPrice();
    }

    public static void FindSmallerNumber2Values()
    {
      //Entrées
      int number1 = 1;
      int number2 = 2;

      // A compléter
    }

    public static void FindSmallerNumber3Values()
    {
      // Entrées
      int number1 = 1;
      int number2 = 2;
      int number3 = 3;

      // A compléter

    }

    public static void ComputeSellerCommission()
    {
      //Entrées
      float salesAmount = 15000f;

      // A compléter

    }

    public static void HasStudentPassed()
    {
      //Entrées 
      float gradeExam1 = 75.0f;
      float gradeExam2 = 35f;
      // A compléter    
    }

    public static void ComputeFees()
    {
      //Entrées 
      bool isMember = false;
      int nbCourses = 5;

      // A compléter

    }

    public static void ComputeTicketPrice()
    {
      // Entrées
      bool isSkating = false;
      bool isSkiing = false;
      int age = 13;

      // A compléter

    }
  }
}


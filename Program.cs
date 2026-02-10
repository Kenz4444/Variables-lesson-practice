using System.Security.Authentication;

namespace Variables_lesson_practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Topic one!
            string firstName,lastName, eyeColor, hairColor;
            int age, height, weight;

            firstName = "John";
            lastName = " Smith";
            age = 35;   //that is very young indeed
            height = 74; //inches
            weight = 180; //lbs
            eyeColor = "blue";
            hairColor = "brown";

            Console.WriteLine("Lets talk about " + firstName + lastName +".");
            Console.WriteLine("Hes " +height + " inches tall" + " (Or " + (height * 2.54) + ("cm tall)"));
            Console.WriteLine("hes " + weight + " pounds heavy" + " (Or " + (weight * 0.454) + (" kg heavy)"));
            Console.WriteLine("Actually thats not too heavy!");
            Console.WriteLine("His eyes are " + eyeColor + " and his hair is " + hairColor);
            Console.WriteLine("His teeth are usually white dependimg on the coffee");
            Console.WriteLine("If i add " + age + ", " + height + ", and " + weight + " I get " + (age + height + weight));
            Console.WriteLine();

            //Topic two
            string nickName, name;  int myNumber; double secondHeight;
            name = "Jonathan";
            nickName = "Jon";
            myNumber = 15;
            secondHeight = 1.62;

            Console.WriteLine("My name is " + name);
            Console.WriteLine("My nickname is " + nickName);
            Console.WriteLine("My number is " + myNumber);
            Console.WriteLine("My height is " + secondHeight);


        }
    }
}

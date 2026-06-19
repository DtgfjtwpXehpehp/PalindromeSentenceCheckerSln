namespace PalindromeChecker
{
    internal class Program
    {

        static string isPalindrome(string userInput)
        {
            string reversedString = "";

            for (int i = userInput.Length - 1; i >= 0; i--)
            {
                reversedString += userInput[i];
            }

            if (reversedString == userInput)
            {
                return $"The string '{userInput}' is a palindrome.";
            }
            else
            {
                return $"The string '{userInput}' is not a palindrome.";
            }


        }
        static void Main(string[] args)
        {

            string userInput = Console.ReadLine();
            Console.WriteLine(isPalindrome(userInput));

        }
    }
}

namespace PalindromeChecker
{
    internal class Program
    {

        static string isPalindrome(string userInput)
        {


            string cleanedInput = userInput.ToLower().Replace(" ", "").Replace(",", "").Replace(".", "").Replace("!", "").Replace("?", "").Replace("'", "").Replace("\"", "");

            string reversedString = "";

            for (int i = cleanedInput.Length - 1; i >= 0; i--)
            {
                reversedString += cleanedInput[i];
            }

            if (reversedString == cleanedInput)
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

            Console.WriteLine("Enter a sentence to check if it is a palindrome:");

            string userInput = Console.ReadLine();
          
            Console.WriteLine(isPalindrome(userInput));

        }
    }
}

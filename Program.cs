// Given an integer x, return true if x is a palindrome, and false otherwise.

int number = 121;

Console.WriteLine(IsPalindrome(number));

bool IsPalindrome(int num) 
{
    /*int reversedNum = 0;

    if (num < 0)
    {    
        return false;
    }

    while (num > 0) 
    {
        int digit = num % 10;
        reversedNum = (reversedNum * 10) + digit;
        num /= 10;
    }
    return num == reversedNum;
    */

    string numString = num.ToString();

    for (int i = 0; i < numString.Length - 1; i++)
    {
        if (numString[i] != numString[numString.Length - 1 - i])
        {
            return false;
        }
    }
    return true;
}

using System.Globalization;

namespace Problems.DP.Problems;

public class Ez
{
    public static bool isAlphabeticPalindrome(string code)
    {
        var ar = string.Concat(code.Where(x=> char.IsLetter(x))).ToLower(CultureInfo.InvariantCulture);
    
        if(string.IsNullOrEmpty(ar)) return false; 
        if(ar.Length == 1 ) return true;
    
        var i = 0;
        while(i < ar.Length/2)
        {
            if(ar[i] != ar[ar.Length -1-i])return false;
            i++;    
        }
    
        return true;
    }
}
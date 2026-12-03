using System;

[Serializable]
public struct IncrementalNumber
{
    public double Coefficient;
    public int Exponent;

    public IncrementalNumber(double coefficient, int exponent)
    {
        Coefficient = coefficient;
        Exponent = exponent;
    }

    public override string ToString()
    {
        if (Coefficient == 0 && Exponent == 0)
        {
            return "0";
        }

        int quotient = Exponent / 3;
        int remainder = Exponent % 3;

        string reverseDigit = "";
        int num = quotient;

        while (num > 0)
        {
            num--;
            reverseDigit += (char)('A' + num % 26);
            num /= 26;
        }
        char[] charArr = reverseDigit.ToCharArray();
        Array.Reverse(charArr);
        string digit = new(charArr);

        // 단위가 없을 때는 소수점 버림
        if (charArr.Length == 0)
        {
            return $"{Coefficient * MathF.Pow(10, remainder):F0}";
        }
        else
        {
            double coefficient = Coefficient * MathF.Pow(10, remainder);

            if (coefficient >= 100)
                return $"{(int)(Coefficient * MathF.Pow(10, remainder))} {digit}";
            else if (coefficient >= 10)
                return $"{Coefficient * MathF.Pow(10, remainder):F1} {digit}";
            else if (coefficient >= 1)
                return $"{Coefficient * MathF.Pow(10, remainder):F2} {digit}";
            else
                return $"{Coefficient * MathF.Pow(10, remainder):F3} {digit}";
        }
    }
}

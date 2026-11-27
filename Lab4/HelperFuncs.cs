using System;
using System.Numerics;

public static class HelperFuncs
{
    public static int Gcd(int a, int b)
    {
        if (a < 0 || b < 0)
        {
            throw new ArgumentOutOfRangeException("Ошибка gcd: аргументы должны быть неотрицательными.");
        }

        while (b != 0)
        {
            int remainder = a % b;
            a = b;
            b = remainder;
        }

        return a;
    }

    public static BigInteger ModPow(BigInteger value, BigInteger exponent, BigInteger modulus)
    {
        if (modulus <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(modulus));
        }
        if (exponent < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(exponent));
        }

        BigInteger result = 1 % modulus;
        BigInteger factor = value % modulus;

        if (factor < 0)
            factor += modulus;

        while (exponent > 0)
        {
            if (!exponent.IsEven)
                result = (result * factor) % modulus;

            factor = (factor * factor) % modulus;
            exponent >>= 1;
        }

        return result;
    }

    public static bool IsPrimitiveRoot(BigInteger g, BigInteger p, params BigInteger[] primeFactors)
    {
        if (p < 2 || g < 1 || g >= p)
            return false;

        BigInteger groupOrder = p - 1;

        foreach (BigInteger q in primeFactors)
        {
            if (ModPow(g, groupOrder / q, p) == 1)
                return false;
        }

        return true;
    }
}
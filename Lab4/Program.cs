using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Text;
using CryptoLab1;
using CryptoLab3;

// НАХОЖДЕНИЕ ВСЕХ ПРИМИТИВНЫХ КОРНЕЙ - MOMENTO UNO
// НАХОЖДЕНИЕ ВСЕХ ПРИМИТИВНЫХ КОРНЕЙ - MOMENTO UNO
// НАХОЖДЕНИЕ ВСЕХ ПРИМИТИВНЫХ КОРНЕЙ - MOMENTO UNO

// const int maxModulus = 100000;
// string outputPath = Path.GetFullPath("answer.txt");
// long totalRoots = 0;

// using (var writer = new StreamWriter(outputPath, append: false, encoding: new UTF8Encoding(false), bufferSize: 65536))
// {
//     for (int n = 2; n <= maxModulus; n++)
//     {
//         writer.Write(n);
//         writer.Write(':');

//         bool hasRoots = false;
//         foreach (var root in HelperFuncs.FindPrimitiveRoots(n))
//         {
//             writer.Write(' ');
//             writer.Write(root.ToString(CultureInfo.InvariantCulture));
//             hasRoots = true;
//             totalRoots++;
//         }

//         if (!hasRoots)
//             writer.Write(" нет корней");

//         writer.WriteLine();
//     }
// }

// Console.WriteLine($"Проверено модулей: {maxModulus - 1}.");
// Console.WriteLine($"Найдено корней: {totalRoots}.");
// Console.WriteLine($"Результаты записаны в {outputPath}");

// ДЕМОНСТРАЦИЯ ДИФФИ-ХЕЛЛМАНА - MOMENTO DOS
// ДЕМОНСТРАЦИЯ ДИФФИ-ХЕЛЛМАНА - MOMENTO DOS
// ДЕМОНСТРАЦИЯ ДИФФИ-ХЕЛЛМАНА - MOMENTO DOS


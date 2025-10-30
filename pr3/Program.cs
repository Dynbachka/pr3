using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

public class PolybiusSquare
{
    private static readonly char[,] square = {
        {'A', 'B', 'C', 'D', 'E'},
        {'F', 'G', 'H', 'I', 'K'},
        {'L', 'M', 'N', 'O', 'P'},
        {'Q', 'R', 'S', 'T', 'U'},
        {'V', 'W', 'X', 'Y', 'Z'}
    };

    public static string Encrypt(string text)
    {
        text = text.ToUpper().Replace("J", "I");
        StringBuilder encrypted = new StringBuilder();

        foreach (char c in text)
        {
            if (char.IsLetter(c))
            {
                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        if (square[i, j] == c)
                        {
                            encrypted.Append($"{i + 1}{j + 1} ");
                            break;
                        }
                    }
                }
            }
            else if (c == ' ')
            {
                encrypted.Append("  ");
            }
        }
        return encrypted.ToString().Trim();
    }

    public static string Decrypt(string encryptedText)
    {
        StringBuilder decrypted = new StringBuilder();
        string[] pairs = encryptedText.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string pair in pairs)
        {
            if (pair.Length == 2)
            {
                int row = int.Parse(pair[0].ToString()) - 1;
                int col = int.Parse(pair[1].ToString()) - 1;

                if (row >= 0 && row < 5 && col >= 0 && col < 5)
                {
                    decrypted.Append(square[row, col]);
                }
            }
        }
        return decrypted.ToString();
    }

    public static void SaveToFile(string text, string filename)
    {
        File.WriteAllText(filename, text);
    }

    public static string ReadFromFile(string filename)
    {
        return File.ReadAllText(filename);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Шифр Полибия");
        Console.WriteLine("1. Зашифровать текст");
        Console.WriteLine("2. Расшифровать текст");

        string choice = Console.ReadLine();

        if (choice == "1")
        {
            Console.Write("Введите текст для шифрования: ");
            string text = Console.ReadLine();

            string encrypted = PolybiusSquare.Encrypt(text);
            PolybiusSquare.SaveToFile(encrypted, "encrypted.txt");

            Console.WriteLine($"Зашифрованный текст: {encrypted}");
            Console.WriteLine("Текст сохранен в файл 'encrypted.txt'");
        }
        else if (choice == "2")
        {
            string encryptedText = PolybiusSquare.ReadFromFile("encrypted.txt");
            string decrypted = PolybiusSquare.Decrypt(encryptedText);

            Console.WriteLine($"Расшифрованный текст: {decrypted}");
        }
    }
}


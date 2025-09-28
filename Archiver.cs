using System.Text;

namespace ArchiverApp;

public static class Archiver
{
    /// <summary>
    /// Сжимает строку методом улучшенного RLE.
    /// Данное решение плохо работает (удлиняет строку) при единичной и двойной букве Z, так как использует их для учета повторов.
    /// Также данное решение имеет меньший коэффициент сжатия, но с большей вероятностью не удлиняет строку.
    /// </summary>
    public static string CompressString(string inputLine)
    {
        string output = "";
        int i = 0;
        while (i < inputLine.Length)
        {
            char currentChar = inputLine[i];
            int totalCount = 1;
            
            while (i + totalCount < inputLine.Length && inputLine[i + totalCount] == currentChar)
            {
                totalCount++;
            }
            
            int remainingCount = totalCount;
            
            if (currentChar == 'Z')
            {
                while (remainingCount > 0)
                {
                    int blockSize = remainingCount > 9 ? 9 : remainingCount;
                    
                    if (blockSize >= 3)
                    {
                        output += 'Z';
                        output += blockSize;
                        output += 'Z';
                    }
                    else
                    {
                        for (int j = 0; j < blockSize; j++)
                        {
                            output += "ZZ";
                        }
                    }
                    
                    remainingCount -= blockSize;
                }
            }
            else if (char.IsDigit(currentChar))
            {
                while (remainingCount > 0)
                {
                    int blockSize = remainingCount > 9 ? 9 : remainingCount;
                    
                    if (blockSize >= 4)
                    {
                        output += 'Z';
                        output += blockSize;
                        output += currentChar;
                    }
                    else
                    {
                        for (int j = 0; j < blockSize; j++)
                        {
                            output += currentChar;
                        }
                    }
                    
                    remainingCount -= blockSize;
                }
            }
            else
            {
                while (remainingCount > 0)
                {
                    int blockSize = remainingCount > 9 ? 9 : remainingCount;
                    
                    if (blockSize >= 3)
                    {
                        output += 'Z';
                        output += blockSize;
                        output += currentChar;
                    }
                    else
                    {
                        for (int j = 0; j < blockSize; j++)
                        {
                            output += currentChar;
                        }
                    }
                    
                    remainingCount -= blockSize;
                }
            }
            
            i += totalCount;
        }
        
        return output;
    }

    /// <summary>
    /// Разжимает строку, сжатую методом RLE.
    /// </summary>
    public static string DecompressString(string compressed)
    {
        string output = "";
        int i = 0;
        
        while (i < compressed.Length)
        {
            if (compressed[i] == 'Z')
            {
                if (i + 1 < compressed.Length)
                {
                    if (char.IsDigit(compressed[i + 1]))
                    {
                        int count = compressed[i + 1] - '0';
                        char symbol = compressed[i + 2];

                        for (int j = 0; j < count; j++)
                        {
                            output += symbol;
                        }

                        i += 3;
                    }
                    else
                    {
                        output += compressed[i + 1];
                        i += 2;
                    }
                }
                else
                {
                    output += 'Z';
                    i++;
                }
            }
            else
            {
                output += compressed[i];
                i++;
            }
        }
        
        return output;
    }

    /// <summary>
    /// Записывает пару (count, symbol) в выходной буфер, учитывая другую реализацию RLE.
    /// </summary>
    public static void WriteRun(String output, char symbol, int count)
    {
        while (count > 0)
        {
            int blockSize = count > 9 ? 9 : count;
            
            if (symbol == 'Z')
            {
                if (blockSize >= 3)
                {
                    output += 'Z';
                    output += blockSize;
                    output += 'Z';
                }
                else
                {
                    for (int i = 0; i < blockSize; i++)
                    {
                        output += "ZZ";
                    }
                }
            }
            else if (char.IsDigit(symbol))
            {
                if (blockSize >= 4)
                {
                    output += 'Z';
                    output += blockSize;
                    output += symbol;
                }
                else
                {
                    for (int i = 0; i < blockSize; i++)
                    {
                        output += symbol;
                    }
                }
            }
            else
            {
                if (blockSize >= 3)
                {
                    output += 'Z';
                    output += blockSize;
                    output += symbol;
                }
                else
                {
                    for (int i = 0; i < blockSize; i++)
                    {
                        output += symbol;
                    }
                }
            }
            
            count -= blockSize;
        }
    }
}
// See https://aka.ms/new-console-template for more information
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

WordSearch wordSearch1 = new WordSearch(10, 10);
char[][] grid = wordSearch1.MakeJaggedArray();
char[][] filledGrid = wordSearch1.InsertWord(grid);
WordSearch.PrintArray(filledGrid);


class WordSearch(int height, int width)
{
    public int rowsSize = height;
    public int colsSize = width;

    readonly Random random = new Random();


    public char[][] MakeJaggedArray()
    {
        char[] letters = ['A','B','C','D','E','F','G','H','I','J','K','L','M','N','O','P','Q','R','S','T','U','V','W','X','Y','Z'];
        
        char[] rows = new char[this.rowsSize];

        char[][] grid = new char[rows.Length][];
        
        for (int r = 0; r < this.rowsSize; r++)
        {
            grid[r] = new char[this.colsSize];
        }

        
        foreach(char[] row in grid)
        {
            for (int i = 0; i < this.colsSize; i++)
            {
                int randomIdx = random.Next(0, letters.Length);
                char randomLetter = letters[randomIdx];
                row[i] = randomLetter;
            }
        }
        return grid;
    }

    public char[][] InsertWord(char[][] grid)
    {
        char[][] newGrid = grid;
        
        string[] words = ["RACECAR", "TABLE", "BALLOON", "YELLOW", "POLAR", "EYE", "OFFER"]; 
        // TODO Make words backwards or forwards at runtime (not hardcoded) that way the "Can you find __?" isn't backwards
        int randomIdx = random.Next(0, words.Length);
        string randomWord = words[randomIdx];
        Console.WriteLine($"Can you find the word {randomWord}?");
        int randomWordLength = randomWord.Length;

        
        
        if(randomWordLength <= this.rowsSize && random.Next(0, 2) == 0) // Check for room to insert vertically
        {
            int x = random.Next(0, this.colsSize - randomWordLength);
            int y = random.Next(0, this.rowsSize); // need to subtract wordlength from the max so it doesn't go off the grid
            
            for (int i = 0; i < randomWordLength; i++)
            {
                newGrid[x][y] = randomWord[i];
                x++;
            }
        }

        else if(randomWordLength <= this.colsSize) // Check for room to insert horizontally
        {
            int x = random.Next(0, this.colsSize);
            int y = random.Next(0, this.rowsSize - randomWordLength); // need to subtract wordlength from the max so it doesn't go off the grid
            
            for (int i = 0; i < randomWordLength; i++)
            {
                newGrid[x][y] = randomWord[i];
                y++;
            }
        }

        else
        {
            Console.WriteLine("Could not fit a word in the wordsearch.");
        }

        return newGrid;

    }

    public static void PrintArray(char[][] grid)
    {
        foreach(char[] row in grid)
        {
            string rowString = "";
            for(int i = 0; i < row.Length; i++)
            {
                rowString += row[i] + " ";
            }
            Console.WriteLine(rowString);
        }
    }
}


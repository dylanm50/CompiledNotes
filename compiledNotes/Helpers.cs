using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace compiledNotes
{
    public class Helpers
    {
        const char slash = '/';
        public static void ColorWord(RichTextBox textBox, string word, Color color)
        {
            textBox.SuspendLayout();

            int savedCursor = textBox.SelectionStart;

            string text = textBox.Text;

            int index = 0;
            int l = word.Length;

            while ((index = text.IndexOf(word, index)) != -1)
            {
                if ((index == text.Length - l  || text[index + l].ToString().IsWhiteSpace() || text[index + l] == '}') && (index == 0  || text[index - 1].ToString().IsWhiteSpace() || text[index - 1] == '{'))
                {
                    textBox.Select(index, l);
                    textBox.SelectionColor = color;
                }

                index += l;
            }

            textBox.SelectionStart = savedCursor;
            textBox.SelectionLength = 0;

            textBox.ResumeLayout();
        }

        public static void ColorComments(RichTextBox textBox, Color color)
        {
            char previous = 'a'; // store placeholder value
            string text = textBox.Text;

            textBox.SuspendLayout();

            int savedCursor = textBox.SelectionStart;
            bool check = false;
            int start = 0;

            for (int i = 0; i < text.Length; i ++)
            {
                char c = text[i];
                
                if (previous == slash && c == slash && !check)
                {
                    check = true;
                    start = i - 1;
                }
                if (check)
                {
                    //Debug.WriteLine($"index: {i} character {c}");
                    
                    if (c == '\n' || i == text.Length - 1)
                    {
                        int end = i;

                        textBox.Select(start, end - (start - 1));
                        textBox.SelectionColor = color;

                        check = false;

                        Debug.WriteLine($"{start} {end - start}");
                    }
                }

                previous = c;
            }

            textBox.SelectionStart = savedCursor;
            textBox.SelectionLength = 0;

            textBox.ResumeLayout();
        }

        private static bool CheckComments(RichTextBox textBox, int i)
        {
            string text = textBox.Text;
            bool check = false;
            
            while(true)
            {
                char c = text[i];

                if (!check)
                {
                    if (c == '\n')
                    {
                        break;
                    }
                    else if (i == 0)
                    {
                        break;
                    }
                    else if (c == slash)
                    {
                        check = true;
                    }
                }else
                {
                    if (c == slash)
                    {
                        //Debug.WriteLine("Got here");

                        return true;
                    }

                    check = false;

                    if (i == 0 || c == '\n')
                    {
                        break;
                    }
                }

                i --;
            }

            return false;
        }

        private static void PrintError(RichTextBox textBox, string error)
        {
            textBox.Clear();

            textBox.Text = error;

            textBox.SelectAll();
            textBox.SelectionColor = Color.Red;
        }

        public static bool CheckBrackets(RichTextBox input, RichTextBox output)
        {
            string text = input.Text;

            int opens = 0;
            int closed = 0;

            for (int i = 0; i < text.Length; i ++)
            {
                char c = text[i];
                bool comment = CheckComments(input, i);

                Debug.WriteLine(comment);

                if (c == '{' && !comment)
                {
                    opens ++;
                }
                else if (c == '}' && !comment)
                {
                    closed ++;
                }
            }

            Debug.WriteLine($"opens = {opens} closed = {closed}");

            bool result = true;

            if (opens > closed)
            {
                PrintError(output, "Unclosed bracket");

                result = false;
            }
            else if (closed > opens)
            {
                PrintError(output, "Uneven number of brackets");

                result = false;
            }   

            return result;
        }

        //Claude helped write this
        public static bool CheckClassName(RichTextBox input, RichTextBox output, string keyword, Color color, ref List<string> names)
        {
            string text = input.Text;
            int index = 0;

            //Creating string of keyword with leading captial letter
            string capitalKeyword = keyword;
            char first = capitalKeyword[0];
            capitalKeyword = capitalKeyword.Remove(0, 1);
            first = char.ToUpper(first);
            capitalKeyword = first + capitalKeyword;

            while ((index = text.IndexOf(keyword, index)) != -1)
            {
                bool comment = CheckComments(input, index);

                for (int i = index - 1; i > -1; i--)
                {
                    if (text[i] == '}')
                    {
                        break;
                    }
                    else if (text[i] == '{' && !comment)
                    {
                        PrintError(output, $"{capitalKeyword}es cannot be initalsed inside {keyword}es");

                        return false;
                    }
                }

                int afterKeyword = index + keyword.Length;

                // Make sure "class" is a whole word, not e.g. "subclass"
                if (afterKeyword >= text.Length || !char.IsWhiteSpace(text[afterKeyword]))
                {
                    index += 5;
                    continue;
                }

                // Find the start of the class name
                int wordStart = afterKeyword;
                while (wordStart < text.Length && char.IsWhiteSpace(text[wordStart]))
                    wordStart++;

                // Find the end of the class name
                int wordEnd = wordStart;
                while (wordEnd < text.Length && !char.IsWhiteSpace(text[wordEnd]))
                    wordEnd++;

                string word = text.Substring(wordStart, wordEnd - wordStart);

                // Check the class name is valid
                if ((string.IsNullOrEmpty(word) || word[0] == '{') && !comment)
                {
                    PrintError(output, $"{capitalKeyword} not given valid name");
                    return false;
                }

                string[] keywords = { "class", "interface" };

                if (keywords.Contains(word) && !comment)
                {
                    PrintError(output, "Unexpected keyword");
                    return false;
                }

                if (names.Contains(word))
                {
                    PrintError(output, $"Variable called \"{word}\" already exists");
                    return false;
                }

                // Find the opening brace
                int braceIndex = wordEnd;
                while (braceIndex < text.Length && char.IsWhiteSpace(text[braceIndex]))
                    braceIndex++;

                if ((braceIndex >= text.Length || text[braceIndex] != '{'))
                {
                    if (text[text.Length - 1] == '}')
                    {
                        PrintError(output, "");
                    }
                    else if (!comment)
                    {
                        PrintError(output, "End of file expecting '{'");
                        return false;
                    }

                    break;
                }
                

                // Move past the '{' for the next iteration
                index = braceIndex + 1;

                if (!comment)
                {
                    names.Add(word);

                    ColorWord(input, word, color);
                }
            }

            return true;
        }
    }
}

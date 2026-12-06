
namespace AOC_2026_Day_05;

using BKH.Base10Converter;

internal class Keypad
{
    private enum ButtonTypes
    {
        APPEND,
        MULT,
        DIVIDE,
        REPLACE,
        OCT,
        BKSP
    }

    private readonly Dictionary<int, (ButtonTypes Op, long Value, long Value2)> _keypad = [];

    public bool DoPart2 = false;

    public Keypad(string[] puzzleInput)
    {
        for(int i = 0; i < puzzleInput.Length; i++)
        {
            if (puzzleInput[i] == "[bksp]")     _keypad.Add(i, (ButtonTypes.BKSP, 0, 0));
            if (puzzleInput[i] == "[oct]")      _keypad.Add(i, (ButtonTypes.OCT, 0, 0));
            if (puzzleInput[i].Contains("->"))  _keypad.Add(i, (ButtonTypes.REPLACE, puzzleInput[i][1] - '0', puzzleInput[i][4] - '0'));
            if (puzzleInput[i].Contains('/'))   _keypad.Add(i, (ButtonTypes.DIVIDE, puzzleInput[i][2] - '0', 0));
            
            if (puzzleInput[i].Contains('*'))   _keypad.Add(i, (ButtonTypes.MULT, puzzleInput[i][2] - '0', 0));
            
            if (puzzleInput[i].Length == 3)     _keypad.Add(i, (ButtonTypes.APPEND, puzzleInput[i][1] - '0', 0));
        }
    }

    static long KeyBKSP(long CurrentValue) => CurrentValue / 10;

    static long KeyOCT(long CurrentValue) => long.Parse(Base10Converter.FromBase10(CurrentValue, TranslationMap.Maps["OCT"]));


    static long KeyREPLACE(long CurrentValue, long from, long to)
    {
        //this is such a bad way to do this... :P 
        string temp = CurrentValue.ToString();
        temp = temp.Replace(from.ToString(), to.ToString());
        return long.Parse(temp);
    }

    static long KeyAPPEND(long Currentvalue, long newDigit) => (Currentvalue * 10) + newDigit;

    static long KeyMult(long CurrentValue, long factor) => CurrentValue * factor;

    static long KeyDIVIDE(long CurrentValue, long factor) => CurrentValue / factor;

    public long PressKey(int keyIndex, long CurrentValue)
    {
        long returnValue = (_keypad[keyIndex].Op) switch
        {
            ButtonTypes.APPEND => KeyAPPEND(CurrentValue, _keypad[keyIndex].Value),
            ButtonTypes.MULT => KeyMult(CurrentValue, _keypad[keyIndex].Value),
            ButtonTypes.DIVIDE => KeyDIVIDE(CurrentValue, _keypad[keyIndex].Value),
            ButtonTypes.REPLACE => KeyREPLACE(CurrentValue, _keypad[keyIndex].Value, _keypad[keyIndex].Value2),
            ButtonTypes.OCT => KeyOCT(CurrentValue),
            ButtonTypes.BKSP => KeyBKSP(CurrentValue),
            _ => throw new NotImplementedException()
        };

        if (DoPart2 && returnValue > 9999) return CurrentValue;

        return returnValue;
    }

    public long PressDigits(int first, int second, int third)
    {
        long returnValue = 0;

        returnValue = PressKey(first, returnValue);
        returnValue = PressKey(second, returnValue);
        returnValue = PressKey(third, returnValue);

        return returnValue;
    }
}

namespace AOC_2025_Day_10;

internal class ElfMachine
{
    private readonly List<List<int>> _buttons = [];
    private readonly int _targetLights = 0;
    private readonly List<int> _targetJoltage = [];

    private int _light = 0;
    private List<int> _joltage = [];
    

    static private int GetBit(int x, int pos) => (x & (1 << pos)) != 0 ? 1 : 0;
    static private int SetBit(int x, int pos) => x |= 1 << pos;
    static private int ClearBit(int x, int pos) => x &= ~(1 << pos);


    public ElfMachine(ElfMachine clone)
    {
        _buttons = [.. clone._buttons];

        _light = clone._light;
        _targetLights = clone._targetLights;

        _joltage = [.. clone._joltage];
        _targetJoltage = [.. clone._targetJoltage];
    }

    public ElfMachine(string init)
    {
        var temp = init.Split(' ');
        foreach(string s in temp)
        {
            switch (s[0])
            {
                case '[':
                    for (int i = 1; i < s.Length - 1;  i++)
                    {
                        if (s[i] == '#') _targetLights = SetBit(_targetLights, i - 1); //i - 1 to account for bracket offset
                    }
                    break;
                case '(':
                    _buttons.Add([.. s[1..^1].Split(',').Select(int.Parse)]);
                    break;
                case '{':
                    _targetJoltage = [.. s[1..^1].Split(',').Select(int.Parse).ToList()];
                    foreach(int _ in _targetJoltage)
                    {
                        _joltage.Add(0);
                    }
                    break;
                default:
                    throw new NotImplementedException(s);
            }
        }
    }

    public int NumButtons() => _buttons.Count;

    public void PressButton(int index)
    {
        if (index > _buttons.Count) return; 
        foreach(int button in _buttons[index])
        {
            Toggle(button);
            AddJoltage(button);
        }
    }

    private void AddJoltage(int button)
    {
        _joltage[button] = _joltage[button] + 1;
    }

    private void Toggle(int button)
    {
        if (GetBit(_light, button) == 0)
            _light = SetBit(_light, button);
        else
            _light = ClearBit(_light, button);
    }

    public int CurrentLight() => _light;

    public bool IsIndicatorCorrect() => _light == _targetLights;

    public bool IsOverJoltage()
    {
        for (int i = 0; i < _targetJoltage.Count; i++)
        {
            if (_joltage[i] > _targetJoltage[i]) return true;
        }
        return false;
    }

    public bool IsJoltageCorrect()
    {
        for (int i = 0; i < _targetJoltage.Count; i++)
        {
            if (_joltage[i] != _targetJoltage[i]) return false;
        }
        return true;
    }

    public int JoltageHash()
    {
        HashCode hash = new(); 
        for(int i = 0; i < _targetJoltage.Count; i++)
        {
            hash.Add(_joltage[i]);
        }
        hash.Add(_light);
        return hash.ToHashCode();
    }
}
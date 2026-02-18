using System;
using System.Collections.Generic;
using System.Linq;

public class VoiceCommandService
{
    private readonly Dictionary<string, Action> commandMap = new();

    public void RegisterCommand(string keyword, Action action)
    {
        commandMap[keyword.ToLowerInvariant()] = action;
    }

    /// <summary>
    /// returns true if a command was found in the input and executes the corresponding
    /// action it is mapped to. If no command is found in the input, returns false.
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public bool TryExecuteCommand(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;

        string cleaned = new string(input.Where(c => !char.IsPunctuation(c)).ToArray()).ToLowerInvariant();

        foreach (var kvp in commandMap)
        {
            if (cleaned.Contains(kvp.Key))
            {
                kvp.Value.Invoke();
                return true;
            }
        }

        return false;
    }
}

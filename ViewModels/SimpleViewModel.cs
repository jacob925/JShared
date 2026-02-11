using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Command = Helpers.Command;

namespace ViewModels;

public class SimpleViewModel : INotifyPropertyChanged
{
    #region Properties

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void RaisePropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    [JsonIgnore] 
    protected readonly Dictionary<string, object?> propertyDictionary = new();

    protected virtual void SetProperty<T>(T? newValue, [CallerMemberName] string propertyName = "")
    {
        if (propertyDictionary.ContainsKey(propertyName))
        {
            var oldValue = (T?)propertyDictionary[propertyName];

            if (newValue == null && oldValue == null) return;

            if (newValue != null && newValue.Equals(oldValue))
                return;

            propertyDictionary[propertyName] = newValue;
            ////Debug.WriteLine($"Setting property : {propertyName} to {newValue}");
            RaisePropertyChanged(propertyName);
        }
        else
        {
            propertyDictionary.Add(propertyName, newValue);
            RaisePropertyChanged(propertyName);
        }
    }
    
    protected virtual void SetPropertyDebug<T>(T? newValue, [CallerMemberName] string propertyName = "")
    {
        if (propertyDictionary.ContainsKey(propertyName))
        {
            var oldValue = (T?)propertyDictionary[propertyName];

            if (newValue == null && oldValue == null)
            {
                //Debug.WriteLine($"FAILED Setting property 1: {propertyName} to {newValue}");
                return;
            }

            if (newValue != null && newValue.Equals(oldValue))
            {
                //Debug.WriteLine($"FAILED Setting property 2: {propertyName} to {newValue}");
                return;
            }

            propertyDictionary[propertyName] = newValue;
            //Debug.WriteLine($"Setting property : {propertyName} to {newValue}");
            RaisePropertyChanged(propertyName);
        }
        else
        {
            //Debug.WriteLine($"Creating property : {propertyName} to {newValue}");
            propertyDictionary.Add(propertyName, newValue);
            RaisePropertyChanged(propertyName);
        }
    }

    protected void SetProperty<TProp>(TProp? newValue, Action<TProp?, TProp?> onChange,
        [CallerMemberName] string propertyName = "")
    {
        ////Debug.WriteLine($"Setting property : {propertyName}");
        if (propertyDictionary.ContainsKey(propertyName))
        {
            var oldValue = (TProp?)propertyDictionary[propertyName];

            if ((newValue == null && oldValue == null) ||
                (newValue != null && oldValue != null && newValue.Equals(oldValue)))
                return;

            propertyDictionary[propertyName] = newValue;

            onChange(oldValue, newValue);

            RaisePropertyChanged(propertyName);
        }
        else
        {
            propertyDictionary.Add(propertyName, newValue);

            onChange(default, newValue);

            RaisePropertyChanged(propertyName);
        }
    }

    protected T? GetProperty<T>([CallerMemberName] string propertyName = "")
    {
        if (propertyDictionary.ContainsKey(propertyName)) return (T?)propertyDictionary[propertyName];

        return default;
    }
    
    protected T GetProperty<T>(T defaultValue, [CallerMemberName] string propertyName = "")
    {
        if (propertyDictionary.ContainsKey(propertyName)) 
            return (T?)propertyDictionary[propertyName] ?? defaultValue;

        return defaultValue;
    }
    
    protected string GetProperty([CallerMemberName] string propertyName = "")
    {
        if (propertyDictionary.ContainsKey(propertyName)) return (string?)propertyDictionary[propertyName] ?? string.Empty;

        return string.Empty;
    }
    
    protected T GetPropertyDef<T>(T defaultValue, [CallerMemberName] string propertyName = "")
    {
        if (propertyDictionary.ContainsKey(propertyName)) return (T?)propertyDictionary[propertyName] ?? defaultValue;

        return defaultValue;
    }
    
    protected T? GetPropertyDebug<T>([CallerMemberName] string propertyName = "")
    {
        if (propertyDictionary.ContainsKey(propertyName))
        {
            var val = (T?)propertyDictionary[propertyName];
            //Debug.WriteLine($"Getting Property {propertyName} : {val}");

            return val;
        }

        return default;
    }


    #endregion

    #region Commands


    [JsonIgnore]
    protected bool IsWorking { get; set; }

    [JsonIgnore]
    protected readonly Dictionary<string, Command> commands = new();

    protected Command GetCommand(Action action, [CallerMemberName] string? propertyName = null)
    {
        ArgumentNullException.ThrowIfNull(propertyName);

        if (!commands.ContainsKey(propertyName)) commands.Add(propertyName, new Command(action));

        return commands[propertyName];
    }

    protected Command GetCommand(Action action, Func<bool> canExecute, [CallerMemberName] string propertyName = "")
    {
        if (!commands.ContainsKey(propertyName))
        {
            var cmd = new Command(action, canExecute);
            commands.Add(propertyName, cmd);
        }

        return commands[propertyName];
    }

    protected Command GetCommand<T>(Action<T?> action, [CallerMemberName] string propertyName = "")
    {
        if (!commands.ContainsKey(propertyName)) commands.Add(propertyName, new Helpers.Command<T>(action));

        return commands[propertyName];
    }

    protected Command GetCommand(Func<Task> action, Func<bool> canExecute, [CallerMemberName] string propertyName = "")
    {
        if (!commands.ContainsKey(propertyName)) 
            commands.Add(propertyName, new Command(() => EnsureSingle(action), canExecute));

        return commands[propertyName];
    }
    
    protected Command GetCommand<T>(Func<T?, Task> action, [CallerMemberName] string propertyName = "")
    {
        if (!commands.ContainsKey(propertyName))
            commands.Add(propertyName, new Helpers.Command<T>(obj => EnsureSingle(() => action.Invoke(obj))));

        return commands[propertyName];
    }
    
    protected Command GetCommand<T>(Func<T?, Task> action, Func<T?, bool> canExecute, [CallerMemberName] string propertyName = "")
    {
        if (!commands.ContainsKey(propertyName))
            commands.Add(propertyName, 
                new Helpers.Command<T>(obj => EnsureSingle(() => action.Invoke(obj)), canExecute));

        return commands[propertyName];
    }

    protected Command GetCommand(Func<Task> action, [CallerMemberName] string propertyName = "")
    {
        if (!commands.ContainsKey(propertyName)) 
            commands.Add(propertyName, new Command(() => EnsureSingle(action)));

        return commands[propertyName];
    }

    public async void EnsureSingle(Func<Task> action)
    {
        if (IsWorking)
        {
            //Debug.WriteLine("Stopped multiple actions");
            return;
        }

        IsWorking = true;
        await Task.Yield();

        try
        {
            await action();
            await Task.Yield();
        }
        finally
        {
            IsWorking = false;
        }
    }
    
    // public async void EnsureSingle<T>(Func<T, Task> action)
    // {
    //     if (IsWorking)
    //     {
    //         //Debug.WriteLine("Stopped multiple actions");
    //         return;
    //     }
    //
    //     IsWorking = true;
    //     await Task.Yield();
    //
    //     try
    //     {
    //         await action();
    //         await Task.Yield();
    //     }
    //     finally
    //     {
    //         IsWorking = false;
    //     }
    // }

    #endregion
}
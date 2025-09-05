using System;
using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using CommunityToolkit.Mvvm.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using MultiRDP.ViewModels;

namespace MultiRDP
{
    public class ViewLocator : IDataTemplate
    {
        public Control? Build(object? param)
        {
            if (param is null)
                return null;

            var name = param.GetType().FullName!.Replace("ViewModel", "View", StringComparison.Ordinal);
            var type = Type.GetType(name);

            if (type is not null)
            {
                return (Control)ActivatorUtilities.CreateInstance(Ioc.Default,type)!;
            }
            
            name = param.GetType().FullName!.Replace("ViewModel", "", StringComparison.Ordinal);
            type = Type.GetType(name);

            if (type is not null)
            {
                return (Control)ActivatorUtilities.CreateInstance(Ioc.Default,type)!;
            }

            return new TextBlock { Text = "Not Found: " + name };
        }

        public bool Match(object? data)
        {
            return data is ViewModelBase;
        }
    }
}
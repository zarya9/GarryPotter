using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;
using System.Linq;
using GirriPideras.Data;

namespace GirriPideras.Views
{
    public class SpellLearnedIconConverter : IValueConverter
    {
        public static SpellLearnedIconConverter Instance { get; } = new SpellLearnedIconConverter();

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Spell spell && App.CurrentUser?.Wizards?.FirstOrDefault() is Wizard currentWizard)
            {
                bool isLearned = spell.WizardSpells?.Any(ws => ws.WizardId == currentWizard.IdWizard) == true;
                return isLearned ? "✅" : "❌";
            }
            return "❌";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class SpellLearnedTextConverter : IValueConverter
    {
        public static SpellLearnedTextConverter Instance { get; } = new SpellLearnedTextConverter();

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Spell spell && App.CurrentUser?.Wizards?.FirstOrDefault() is Wizard currentWizard)
            {
                bool isLearned = spell.WizardSpells?.Any(ws => ws.WizardId == currentWizard.IdWizard) == true;
                return isLearned ? "Изучено" : "Не изучено";
            }
            return "Не изучено";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class SpellLearnedColorConverter : IValueConverter
    {
        public static SpellLearnedColorConverter Instance { get; } = new SpellLearnedColorConverter();

        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Spell spell && App.CurrentUser?.Wizards?.FirstOrDefault() is Wizard currentWizard)
            {
                bool isLearned = spell.WizardSpells?.Any(ws => ws.WizardId == currentWizard.IdWizard) == true;
                return isLearned ? "#4CAF50" : "#FF6B6B";
            }
            return "#FF6B6B";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

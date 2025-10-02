using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using System;
using System.Linq;

namespace GirriPideras.Views
{
    public partial class SpellsControl : UserControl
    {
        private MainWindowViewModel? viewModel;
        private DataGrid? spellsGrid;

        public SpellsControl()
        {
            InitializeComponent();
            
            spellsGrid = this.FindControl<DataGrid>("SpellsGrid");
        }

        private void InitializeComponent()
        {
            Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
        }

        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);
            viewModel = DataContext as MainWindowViewModel;
            
            var learnButton = this.FindControl<Button>("LearnSpellButton");
            if (learnButton != null)
            {
                learnButton.IsVisible = false;
                System.Diagnostics.Debug.WriteLine("Learn button initialized and hidden");
            }
        }

        private void OnAddClick(object? sender, RoutedEventArgs e)
        {
            var editWindow = new EditSpellWindow();
            var parentWindow = this.FindAncestorOfType<Window>();
            if (parentWindow != null)
            {
                editWindow.ShowDialog(parentWindow);
            }
            else
            {
                editWindow.Show();
            }
        }

        private void OnDeleteClick(object? sender, RoutedEventArgs e)
        {
            if (spellsGrid?.SelectedItem is Spell selectedSpell)
            {
                try
                {
                    App.DbContext.Spells.Remove(selectedSpell);
                    App.DbContext.SaveChanges();
                    viewModel?.RefreshData();
                    viewModel?.SetStatusMessage($"Заклинание {selectedSpell.Name} удалено");
                }
                catch (Exception ex)
                {
                    viewModel?.SetStatusMessage($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void OnEditClick(object? sender, RoutedEventArgs e)
        {
            if (spellsGrid?.SelectedItem is Spell selectedSpell)
            {
                var editWindow = new EditSpellWindow(selectedSpell);
                var parentWindow = this.FindAncestorOfType<Window>();
                if (parentWindow != null)
                {
                    editWindow.ShowDialog(parentWindow);
                }
                else
                {
                    editWindow.Show();
                }
            }
        }

        private void OnSpellSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            var editButton = this.FindControl<Button>("EditButton");
            var deleteButton = this.FindControl<Button>("DeleteButton");
            var learnButton = this.FindControl<Button>("LearnSpellButton");
            
            System.Diagnostics.Debug.WriteLine($"Spell selection changed. IsAdmin: {viewModel?.IsAdmin}");
            System.Diagnostics.Debug.WriteLine($"Buttons found - Edit: {editButton != null}, Delete: {deleteButton != null}, Learn: {learnButton != null}");
            
            if (spellsGrid?.SelectedItem is Spell selectedSpell)
            {
                System.Diagnostics.Debug.WriteLine($"Selected spell: {selectedSpell.Name}");
                viewModel?.SetStatusMessage($"Выбрано: {selectedSpell.Name}");
                viewModel!.SelectedSpell = selectedSpell;
                
                if (viewModel?.IsAdmin == true)
                {
                    System.Diagnostics.Debug.WriteLine("Showing admin buttons");
                    if (editButton != null) editButton.IsVisible = true;
                    if (deleteButton != null) deleteButton.IsVisible = true;
                    if (learnButton != null) learnButton.IsVisible = false;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Showing wizard learn button");
                    if (editButton != null) editButton.IsVisible = false;
                    if (deleteButton != null) deleteButton.IsVisible = false;
                    if (learnButton != null) 
                    {
                        learnButton.IsVisible = true;
                        System.Diagnostics.Debug.WriteLine("Learn button set to visible");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Learn button not found!");
                    }
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("No spell selected, hiding all buttons");
                if (editButton != null) editButton.IsVisible = false;
                if (deleteButton != null) deleteButton.IsVisible = false;
                if (learnButton != null) learnButton.IsVisible = false;
            }
        }

        private async void OnGridCellEditEnded(object? sender, DataGridCellEditEndedEventArgs e)
        {
            if (viewModel == null)
                return;

            if (spellsGrid?.SelectedItem is Spell edited)
            {
                try
                {
                    App.DbContext.Spells.Update(edited);
                    await App.DbContext.SaveChangesAsync();
                    viewModel.SetStatusMessage($"Сохранено: {edited.Name}");
                }
                catch (Exception ex)
                {
                    viewModel.SetStatusMessage($"Ошибка сохранения: {ex.Message}");
                }
            }
        }

        private async void OnLearnSpellClick(object? sender, RoutedEventArgs e)
        {
            if (spellsGrid?.SelectedItem is Spell selectedSpell && viewModel?.CurrentWizard != null)
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"Learning spell: {selectedSpell.Name} for wizard: {viewModel.CurrentWizard.IdWizard}");
                    
                    var existingWizardSpell = App.DbContext.WizardSpells
                        .FirstOrDefault(ws => ws.WizardId == viewModel.CurrentWizard.IdWizard && 
                                            ws.SpellId == selectedSpell.IdSpell);
                    
                    if (existingWizardSpell != null)
                    {
                        viewModel.SetStatusMessage($"Заклинание {selectedSpell.Name} уже изучено!");
                        return;
                    }

                    var wizardSpell = new WizardSpell
                    {
                        WizardId = viewModel.CurrentWizard.IdWizard,
                        SpellId = selectedSpell.IdSpell,
                        LearnAt = DateOnly.FromDateTime(DateTime.Now)
                    };

                    System.Diagnostics.Debug.WriteLine($"Adding WizardSpell: WizardId={wizardSpell.WizardId}, SpellId={wizardSpell.SpellId}, LearnAt={wizardSpell.LearnAt}");

                    App.DbContext.WizardSpells.Add(wizardSpell);
                    await App.DbContext.SaveChangesAsync();
                    
                    viewModel.RefreshData();
                    viewModel.SetStatusMessage($"Заклинание {selectedSpell.Name} успешно изучено!");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error learning spell: {ex}");
                    System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException}");
                    viewModel.SetStatusMessage($"Ошибка изучения заклинания: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
            else
            {
                viewModel?.SetStatusMessage("Выберите заклинание для изучения");
            }
        }
    }
}


using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseManager.Helpers;
using ExpenseManager.Models;
using ExpenseManager.Services;

namespace ExpenseManager.ViewModels;

public partial class CategoriesViewModel(
    ICategoryService categoryService,
    ISessionService sessionService,
    INavigationService navigationService,
    IUiDialogService dialogService)
    : ObservableObject
{
    private int _editingCategoryId;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _hasNoCategories;

    [ObservableProperty]
    private string _formName = string.Empty;

    [ObservableProperty]
    private bool _formIsDefault;

    [ObservableProperty]
    private string _formErrorMessage = string.Empty;

    [ObservableProperty]
    private bool _formHasError;

    public bool IsAdmin => sessionService.CurrentUser?.IsAdmin ?? false;
    public bool IsEditMode => _editingCategoryId > 0;
    public string FormTitle => IsEditMode ? "Edit Category" : "New Category";

    public ObservableCollection<Category> Categories { get; } = new();

    partial void OnFormErrorMessageChanged(string value) =>
        FormHasError = !string.IsNullOrEmpty(value);

    [RelayCommand]
    private Task GoBackAsync() => navigationService.GoBackAsync();

    [RelayCommand]
    private async Task AppearingAsync()
    {
        using var _ = new BusyScope(b => IsLoading = b);
        var cats = IsAdmin
            ? await categoryService.GetAllAsync()
            : await categoryService.GetForUserAsync(sessionService.CurrentUser!.Id);

        Categories.ReplaceAll(cats);
        HasNoCategories = Categories.Count == 0;
    }

    [RelayCommand]
    private void NewCategory()
    {
        _editingCategoryId = 0;
        FormName = string.Empty;
        FormIsDefault = false;
        FormErrorMessage = string.Empty;
        OnPropertyChanged(nameof(FormTitle));
        OnPropertyChanged(nameof(IsEditMode));
    }

    [RelayCommand]
    private void SelectCategory(Category category)
    {
        if (category.IsDefault && !IsAdmin)
        {
            return;
        }

        _editingCategoryId = category.Id;
        FormName = category.Name;
        FormIsDefault = category.IsDefault;
        FormErrorMessage = string.Empty;
        OnPropertyChanged(nameof(FormTitle));
        OnPropertyChanged(nameof(IsEditMode));
    }

    [RelayCommand]
    private async Task SaveFormAsync()
    {
        FormErrorMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(FormName))
        {
            FormErrorMessage = "Category name cannot be empty.";
            return;
        }

        var trimmedName = FormName.Trim();
        var isDuplicate = IsEditMode
            ? Categories.Any(c => c.Id != _editingCategoryId && string.Equals(c.Name, trimmedName, StringComparison.OrdinalIgnoreCase))
            : Categories.Any(c => string.Equals(c.Name, trimmedName, StringComparison.OrdinalIgnoreCase));
        if (isDuplicate)
        {
            FormErrorMessage = "A category with this name already exists.";
            return;
        }

        using var _ = new BusyScope(b => IsLoading = b);
        try
        {
            if (IsEditMode)
            {
                var category = await categoryService.GetByIdAsync(_editingCategoryId);
                if (category != null)
                {
                    if (category.IsDefault && !IsAdmin)
                    {
                        return;
                    }

                    category.Name = trimmedName;
                    if (IsAdmin)
                    {
                        category.IsDefault = FormIsDefault;
                    }
                    await categoryService.UpdateAsync(category);

                    var index = Categories.IndexOf(Categories.First(c => c.Id == _editingCategoryId));
                    Categories[index] = category;
                }
            }
            else
            {
                var category = new Category
                {
                    Name = trimmedName,
                    IsDefault = IsAdmin && FormIsDefault,
                    UserId = IsAdmin && FormIsDefault ? null : sessionService.CurrentUser!.Id
                };
                await categoryService.CreateAsync(category);
                Categories.Add(category);
                HasNoCategories = false;
            }

            NewCategory();
        }
        catch (Exception ex)
        {
            FormErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task DeleteCategoryAsync(Category category)
    {
        if (category.IsDefault && !IsAdmin)
        {
            return;
        }

        if (category.UserId != sessionService.CurrentUser!.Id && !IsAdmin)
        {
            return;
        }

        var confirmed = await dialogService.ShowConfirmAsync(
            "Delete Category",
            $"Delete \"{category.Name}\"?",
            "Delete",
            "Cancel");

        if (!confirmed)
        {
            return;
        }

        await categoryService.DeleteAsync(category.Id);
        Categories.Remove(category);
        HasNoCategories = Categories.Count == 0;
    }
}

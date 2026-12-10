// Copyright (c) Files Community
// Licensed under the MIT License.

using Files.App.Data.Models;
using Files.App.Services.Settings;
using System.Windows.Input;

namespace Files.App.ViewModels.Dialogs
{
	public sealed partial class CategoryDialogViewModel : ObservableObject
	{
		private readonly IFileTagsCategoriesSettingsService _fileTagsCategoriesSettingsService;

		private bool _isEditMode;
		public bool IsEditMode
		{
			get => _isEditMode;
			private set => SetProperty(ref _isEditMode, value);
		}

		private string _title = string.Empty;
		public string Title
		{
			get => _title;
			set => SetProperty(ref _title, value);
		}

		private string _name = string.Empty;
		public string Name
		{
			get => _name;
			set
			{
				if (!SetProperty(ref _name, value))
					return;

				ValidateName();
				OnPropertyChanged(nameof(CanCommit));
			}
		}

		private void ValidateName()
		{
			if (string.IsNullOrWhiteSpace(Name))
			{
				_isNameValid = false;
				return;
			}

			var existingCategories = _fileTagsCategoriesSettingsService.FileCategoryList ?? [];
			if (!_isEditMode)
			{
				_isNameValid = !existingCategories.Any(c => c.Name == Name);
			}
			else
			{
				_isNameValid = !existingCategories.Any(c => c.Name == Name && c.Uid != EditingCategoryId);
			}
		}

		private string? EditingCategoryId
		{
			get
			{
				if (!_isEditMode)
					return null;

				var existingCategories = _fileTagsCategoriesSettingsService.FileCategoryList ?? [];
				return existingCategories.FirstOrDefault(c => c.Name == Name)?.Uid;
			}
		}

		private string _details = string.Empty;
		public string Details
		{
			get => _details;
			set
			{
				if (!SetProperty(ref _details, value))
					return;

				OnPropertyChanged(nameof(CanCommit));
			}
		}

		private bool _isNameValid = true;
		public bool IsNameValid
		{
			get => _isNameValid;
			private set
			{
				if (SetProperty(ref _isNameValid, value))
					OnPropertyChanged(nameof(CanCommit));
			}
		}

		public bool CanCommit => !string.IsNullOrWhiteSpace(Name) && IsNameValid;

		public ICommand PrimaryButtonCommand { get; }
		public ICommand SecondaryButtonCommand { get; }

		public CategoryDialogViewModel()
		{
			_fileTagsCategoriesSettingsService = Ioc.Default.GetRequiredService<IFileTagsCategoriesSettingsService>();

			PrimaryButtonCommand = new RelayCommand(OnPrimaryClick);
			SecondaryButtonCommand = new RelayCommand(OnSecondaryClick);
		}

		public void InitializeCreate()
		{
			_isEditMode = false;
			Title = "CreateNewCategory";
			Name = string.Empty;
			Details = string.Empty;
			_isNameValid = true;
		}

		public void InitializeEdit(CategoryViewModel category)
		{
			_isEditMode = true;
			Title = "EditCategory";
			Name = category.Name;
			Details = category.Details ?? string.Empty;
			_isNameValid = true;
		}

		public string GetResultName() => Name.TrimEnd('.');

		public string? GetResultDetails() => string.IsNullOrWhiteSpace(Details) ? null : Details;

		private void OnPrimaryClick()
		{
			// Validation already happens in Name setter
		}

		private void OnSecondaryClick()
		{
			// Handled by dialog closing
		}
	}
}

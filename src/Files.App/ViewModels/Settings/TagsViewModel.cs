// Copyright (c) Files Community
// Licensed under the MIT License.

using Files.App.Dialogs;
using System.Windows.Input;

namespace Files.App.ViewModels.Settings
{
	public sealed partial class TagsViewModel : ObservableObject
	{
		private readonly IFileTagsSettingsService fileTagsSettingsService = Ioc.Default.GetRequiredService<IFileTagsSettingsService>();
		private readonly IFileTagsCategoriesSettingsService fileTagsCategoriesSettingsService = Ioc.Default.GetRequiredService<IFileTagsCategoriesSettingsService>();

		private bool isBulkOperation = true;

		private bool isDragStarting = true;

		public ObservableCollection<ListedTagViewModel> Tags { get; set; }

		public ICommand AddTagCommand { get; }

		// Categories
		private const string UncategorizedCategoryId = "00000000-0000-0000-0000-000000000000";

		public ObservableCollection<ListedCategoryViewModel> Categories { get; set; }

		public ICommand AddCategoryCommand { get; }

		public TagsViewModel()
		{
			// Tags Commands
			AddTagCommand = new RelayCommand(DoAddNewTag);

			Tags = [];
			Tags.CollectionChanged += Tags_CollectionChanged;
			fileTagsSettingsService.FileTagList?.ForEach(tag => Tags.Add(new ListedTagViewModel(tag, fileTagsCategoriesSettingsService)));

			// Categories Commands
			AddCategoryCommand = new RelayCommand(DoAddNewCategory);

			Categories = [];
			Categories.CollectionChanged += Categories_CollectionChanged;
			fileTagsCategoriesSettingsService.FileCategoryList
				?.Where(c => c.Uid != UncategorizedCategoryId)
				.ForEach(category => Categories.Add(new ListedCategoryViewModel(category)));
		}

		private void Tags_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
		{
			if (isBulkOperation)
				return;

			// Reaordering ListView has no events, but its collection is updated twice,
			// first to remove the selected item, and second to add the item at the selected position.
			if (isDragStarting)
			{
				isDragStarting = false;
				return;
			}
			isDragStarting = true;

			fileTagsSettingsService.FileTagList = Tags.Select(tagVM => tagVM.Tag).ToList();
		}

		private void DoAddNewTag()
		{
			_ = ShowTagDialogAsync(null);
		}

		public async Task ShowTagDialogAsync(ListedTagViewModel? existingTag)
		{
			var dialog = new TagDialog
			{
				ViewModel = new TagDialogViewModel()
			};

			if (existingTag is null)
			{
				dialog.ViewModel.InitializeCreate();
			}
			else
			{
				dialog.ViewModel.InitializeEdit(existingTag);
			}

			var result = await dialog.ShowAsync();
			if (result != DialogResult.Primary)
				return;

			var vm = dialog.ViewModel;
			var newName = vm.GetResultName();
			var newColor = vm.GetResultColor();
			var newCategoryId = vm.GetResultCategoryId();

			if (existingTag is null)
			{
				// Create new tag
				var newTag = new TagViewModel(newName, newColor, Guid.NewGuid().ToString(), newCategoryId, dialog.ViewModel.GetResultDetails());
				var oldTags = fileTagsSettingsService.FileTagList?.ToList() ?? [];
				oldTags.Add(newTag);
				fileTagsSettingsService.FileTagList = oldTags;

				isBulkOperation = true;
				Tags.Add(new ListedTagViewModel(newTag, fileTagsCategoriesSettingsService));
				isBulkOperation = false;
			}
			else
			{
				// Edit existing tag
				fileTagsSettingsService.EditTag(existingTag.Tag.Uid, newName, newColor, newCategoryId, dialog.ViewModel.GetResultDetails());

				isBulkOperation = true;
				Tags.Clear();
				fileTagsSettingsService.FileTagList?.ForEach(tag => Tags.Add(new ListedTagViewModel(tag, fileTagsCategoriesSettingsService)));
				isBulkOperation = false;
			}
		}

		public void EditExistingTag(ListedTagViewModel item)
		{
			_ = ShowTagDialogAsync(item);
		}

		private void DoAddNewCategory()
		{
			_ = ShowCategoryDialogAsync(null);
		}

		public async Task ShowCategoryDialogAsync(CategoryViewModel? existingCategory)
		{
			var dialog = new CategoryDialog
			{
				ViewModel = new CategoryDialogViewModel()
			};

			if (existingCategory is null)
			{
				dialog.ViewModel.InitializeCreate();
			}
			else
			{
				dialog.ViewModel.InitializeEdit(existingCategory);
			}

			var result = await dialog.ShowAsync();
			if (result != DialogResult.Primary)
				return;

			var vm = dialog.ViewModel;
			var newName = vm.GetResultName();
			string? newDetails = vm.GetResultDetails();

			if (existingCategory is null)
			{
				// Create new category
				fileTagsCategoriesSettingsService.CreateNewCategory(newName, newDetails);

				isBulkOperation = true;
				Categories.Clear();
				fileTagsCategoriesSettingsService.FileCategoryList
					?.Where(c => c.Uid != UncategorizedCategoryId)
					.ForEach(category => Categories.Add(new ListedCategoryViewModel(category)));
				isBulkOperation = false;
			}
			else
			{
				// Edit existing category
				fileTagsCategoriesSettingsService.EditCategory(existingCategory.Uid, newName, newDetails);

				isBulkOperation = true;
				Categories.Clear();
				fileTagsCategoriesSettingsService.FileCategoryList
					?.Where(c => c.Uid != UncategorizedCategoryId)
					.ForEach(category => Categories.Add(new ListedCategoryViewModel(category)));

				// Refresh tags so DisplayText reflects the renamed category
				Tags.Clear();
				fileTagsSettingsService.FileTagList?.ForEach(tag => Tags.Add(new ListedTagViewModel(tag, fileTagsCategoriesSettingsService)));

				isBulkOperation = false;
			}
		}

		public void EditExistingCategory(ListedCategoryViewModel item)
		{
			_ = ShowCategoryDialogAsync(item.Category);
		}

		public void DeleteExistingTag(ListedTagViewModel item)
		{
			isBulkOperation = true;
			Tags.Remove(item);
			isBulkOperation = false;

			fileTagsSettingsService.DeleteTag(item.Tag.Uid);
		}

		private void Categories_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
		{
			if (isBulkOperation)
				return;

			if (isDragStarting)
			{
				isDragStarting = false;
				return;
			}
			isDragStarting = true;

			var savedCategories = Categories.Select(categoryVM => categoryVM.Category).ToList();
			savedCategories.Insert(0, new CategoryViewModel("Uncategorized", UncategorizedCategoryId));
			fileTagsCategoriesSettingsService.FileCategoryList = savedCategories;
		}

		public void DeleteExistingCategory(ListedCategoryViewModel item)
		{
			var deletedCategoryId = item.Category.Uid;

			// Reassign tags from deleted category to Uncategorized
			var allTags = fileTagsSettingsService.FileTagList?.ToList() ?? [];
			foreach (var tag in allTags)
			{
				if (tag.CategoryId == deletedCategoryId)
				{
					tag.CategoryId = UncategorizedCategoryId;
				}
			}
			fileTagsSettingsService.FileTagList = allTags;

			isBulkOperation = true;
			Categories.Remove(item);

			// Refresh tags so DisplayText reflects the reassigned categories
			Tags.Clear();
			fileTagsSettingsService.FileTagList?.ForEach(tag => Tags.Add(new ListedTagViewModel(tag, fileTagsCategoriesSettingsService)));

			isBulkOperation = false;

			fileTagsCategoriesSettingsService.DeleteCategory(deletedCategoryId);
		}
	}
}

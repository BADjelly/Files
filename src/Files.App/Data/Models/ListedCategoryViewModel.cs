// Copyright (c) Files Community
// Licensed under the MIT License.

namespace Files.App.Data.Models
{
	public sealed partial class ListedCategoryViewModel : ObservableObject
	{
		private CategoryViewModel _Category;
		public CategoryViewModel Category
		{
			get => _Category;
			set => SetProperty(ref _Category, value);
		}

		public ListedCategoryViewModel(CategoryViewModel category)
		{
			_Category = category;
		}
	}
}

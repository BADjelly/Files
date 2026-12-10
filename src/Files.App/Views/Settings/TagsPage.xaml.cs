// Copyright (c) Files Community
// Licensed under the MIT License.

using CommunityToolkit.WinUI;
using Files.App.Data.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

using WinRT;

namespace Files.App.Views.Settings
{
	public sealed partial class TagsPage : Page
	{
		private readonly IWindowContext WindowContext = Ioc.Default.GetRequiredService<IWindowContext>();

		private FlyoutBase? deleteCategoryItemFlyout;

		public bool AllowItemsDrag
			=> WindowContext.CanDragAndDrop;

		public bool CanDragCategories
			=> WindowContext.CanDragAndDrop;

		public TagsPage()
		{
			InitializeComponent();
		}

		[DynamicWindowsRuntimeCast(typeof(Button))]
		private void EditTag_Click(object sender, RoutedEventArgs e)
		{
			if (sender is not Button { DataContext: ListedTagViewModel tag })
				return;

			_ = ViewModel.ShowTagDialogAsync(tag);
		}

		private FlyoutBase? deleteTagItemFlyout;

		[DynamicWindowsRuntimeCast(typeof(Button))]
		private void PreRemoveTag_Click(object sender, RoutedEventArgs e)
		{
			deleteTagItemFlyout = ((Button)sender).Flyout;
		}

		private void CancelRemoveTag_Click(object sender, RoutedEventArgs e)
		{
			deleteTagItemFlyout?.Hide();
		}

		[DynamicWindowsRuntimeCast(typeof(Microsoft.UI.Xaml.Controls.Button))]
		private void RemoveTag_Click(object sender, RoutedEventArgs e)
		{
			ViewModel.DeleteExistingTag((ListedTagViewModel)((Button)sender).DataContext);
		}

		[DynamicWindowsRuntimeCast(typeof(Button))]
		private void EditCategory_Click(object sender, RoutedEventArgs e)
		{
			if (sender is not Button { DataContext: ListedCategoryViewModel category })
				return;

			ViewModel.EditExistingCategory(category);
		}



		[DynamicWindowsRuntimeCast(typeof(Button))]
		private void PreRemoveCategory_Click(object sender, RoutedEventArgs e)
		{
			deleteCategoryItemFlyout = ((Button)sender).Flyout;
		}

		private void CancelRemoveCategory_Click(object sender, RoutedEventArgs e)
		{
			deleteCategoryItemFlyout?.Hide();
		}

		[DynamicWindowsRuntimeCast(typeof(Button))]
		private void RemoveCategory_Click(object sender, RoutedEventArgs e)
		{
			ViewModel.DeleteExistingCategory((ListedCategoryViewModel)((Button)sender).DataContext);
		}


	}
}

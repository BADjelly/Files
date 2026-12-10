// Copyright (c) Files Community
// Licensed under the MIT License.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinRT;

namespace Files.App.Dialogs
{
	public sealed partial class CategoryDialog : ContentDialog, IDialog<CategoryDialogViewModel>
	{
		private FrameworkElement RootAppElement
		{
			[DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
			get => (FrameworkElement)MainWindow.Instance.Content;
		}

		public CategoryDialogViewModel ViewModel
		{
			get => (CategoryDialogViewModel)DataContext;
			set => DataContext = value;
		}

		public new string PrimaryButtonText
		{
			get => ViewModel.IsEditMode ? "Save" : "Create";
		}

		public CategoryDialog()
		{
			InitializeComponent();
		}

		public new async Task<DialogResult> ShowAsync()
		{
			// Set title based on mode
			Title = ViewModel.IsEditMode
				? "EditCategory".GetLocalizedResource()
				: "CreateNewCategory".GetLocalizedResource();

			// Set XamlRoot so ContentDialog can display (matches UIHelpers.SetContentDialogRoot pattern)
			if (Windows.Foundation.Metadata.ApiInformation.IsApiContractPresent("Windows.Foundation.UniversalApiContract", 8))
			{
				XamlRoot = MainWindow.Instance.Content.XamlRoot;
			}

			return (DialogResult)await base.ShowAsync();
		}
	}
}

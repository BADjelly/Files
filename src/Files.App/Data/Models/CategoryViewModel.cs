// Copyright (c) Files Community
// Licensed under the MIT License.

namespace Files.App.Data.Models
{
	[Serializable]
	[WinRT.GeneratedBindableCustomProperty([nameof(Name), nameof(Uid)], [])]
	public sealed partial class CategoryViewModel : ObservableObject
	{
		[JsonPropertyName("CategoryName")]
		public string Name { get; set; }

		[JsonPropertyName("Uid")]
		public string Uid { get; set; }

		[JsonPropertyName("Details")]
		public string? Details { get; set; }

		[JsonConstructor]
		public CategoryViewModel(string name, string uid, string? details = null)
		{
			Name = name;
			Uid = uid;
			Details = details;
		}
	}
}

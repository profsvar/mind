using System;
using System.Collections.Generic;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Styling;

namespace SensorPositioner2.AvaloniaUI;

internal sealed class StyleStorage
{
	private const string _baseDir = "avares://SensorPositioner2.AvaloniaUI/Styles/";

	private readonly Uri _baseUri;

	private readonly Dictionary<string, string> _styleFiles = new Dictionary<string, string> { { "nanopi", "NanoPiStyles.axaml" } };

	public StyleStorage()
	{
		_baseUri = new Uri("avares://SensorPositioner2.AvaloniaUI/Styles/");
	}

	public bool TryGetStyle(string styleName, out IStyle style)
	{
		if (_styleFiles.TryGetValue(styleName, out var value) && Uri.TryCreate(_baseUri, value, out Uri result))
		{
			style = new StyleInclude(result)
			{
				Source = result
			};
			return true;
		}
		style = null;
		return false;
	}
}

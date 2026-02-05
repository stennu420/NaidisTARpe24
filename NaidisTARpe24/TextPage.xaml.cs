namespace NaidisTARpe24;

public partial class TextPage : ContentPage
{
	Label lbl;
	Editor editor;
	HorizontalStackLayout hsl;
	List<string> button = new List<string> { "Tagasi", "Avaleht", "Edasi" };

	public TextPage( int k)
	{
		lbl = new Label
		{
			Text = "Pealkiri",
			TextColor = Color.FromRgb(100, 10, 10),
			FontFamily = "Socafe 400",
			FontAttributes = FontAttributes.Bold,
			TextDecorations = TextDecorations.Underline,
			HorizontalTextAlignment = TextAlignment.Center,
			FontSize = 28,
		};
		editor = new Editor
		{
			Placeholder = "Vihje:Sisesta siia tekts",
			PlaceholderColor = Color.FromRgb(250, 200, 100),
			TextColor = Color.FromRgb(200, 200, 100),
			BackgroundColor = Color.FromRgb(100, 50, 200),
			FontSize = 28,
			FontAttributes = FontAttributes.Italic,
		};
		editor.TextChanged += Teksti_sisestamine, // lisame TextChanged, mis käivitab funktsiooni Tekste:sisestamine
		hsl = new HorizontalStackLayout { };
		for (int i = 0; < 3; i++) 
		{
			Button b = new Button
			{
				Text = buttons[i],
				ZIndex = i,
				WidthRequest = DeviceDisplay.Current.MainDisplayInfo.Width / 8.3,
			};
			hsl.Add(b);
			b.Clicked += Liikumine;
		}
		VerticalStackLayout vst =new VerticalStackLayout
	}
}
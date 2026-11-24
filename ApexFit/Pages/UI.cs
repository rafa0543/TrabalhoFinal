using Microsoft.Maui.Controls.Shapes;

namespace ApexFit.Pages;

/// <summary>Componentes visuais reutilizáveis da interface.</summary>
public static class UI
{
    public static readonly Color Fundo = Color.FromArgb("#0B1020");
    public static readonly Color Painel = Color.FromArgb("#171F30");
    public static readonly Color Painel2 = Color.FromArgb("#202C42");
    public static readonly Color Destaque = Color.FromArgb("#B1F36D");
    public static readonly Color Texto = Color.FromArgb("#F6F8FC");
    public static readonly Color Muted = Color.FromArgb("#A8B4C9");
    public static readonly Color Borda = Color.FromArgb("#31405B");
    public static readonly Color Perigo = Color.FromArgb("#FF7C87");

    public static Label Titulo(string texto) => new()
    {
        Text = texto, FontSize = 27, FontAttributes = FontAttributes.Bold, TextColor = Texto
    };

    public static Label Subtitulo(string texto) => new()
    {
        Text = texto, FontSize = 13, TextColor = Muted, LineBreakMode = LineBreakMode.WordWrap
    };

    public static Label Rotulo(string texto) => new()
    {
        Text = texto, FontSize = 13, TextColor = Muted, FontAttributes = FontAttributes.Bold
    };

    public static Border Cartao(View conteudo, Thickness? padding = null) => new()
    {
        BackgroundColor = Painel,
        Stroke = new SolidColorBrush(Borda),
        StrokeThickness = 1,
        StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(18) },
        Padding = padding ?? new Thickness(16),
        Content = conteudo
    };

    public static Button Botao(string texto, bool primario = true) => new()
    {
        Text = texto, FontAttributes = FontAttributes.Bold, FontSize = 14,
        BackgroundColor = primario ? Destaque : Painel2,
        TextColor = primario ? Fundo : Texto,
        CornerRadius = 13, HeightRequest = 48, Padding = new Thickness(15, 8)
    };

    public static Button BotaoPequeno(string texto, bool excluir = false) => new()
    {
        Text = texto, FontSize = 12, HeightRequest = 38, CornerRadius = 10,
        Padding = new Thickness(12, 5),
        BackgroundColor = excluir ? Color.FromArgb("#492735") : Painel2,
        TextColor = excluir ? Perigo : Texto
    };

    public static Entry Entrada(string placeholder, Keyboard? teclado = null) => new()
    {
        Placeholder = placeholder, Keyboard = teclado ?? Keyboard.Default,
        TextColor = Texto, PlaceholderColor = Muted,
        BackgroundColor = Painel2, HeightRequest = 51, Margin = new Thickness(0, 3, 0, 0)
    };

    public static VerticalStackLayout Campo(string label, View input) => new()
    {
        Spacing = 5, Children = { Rotulo(label), input }
    };

    public static Label TextoCartao(string texto, double tamanho = 17) => new()
    {
        Text = texto, FontSize = tamanho,
        FontAttributes = FontAttributes.Bold, TextColor = Texto
    };

    public static Grid DuasColunas(View a, View b, double gap = 12)
    {
        var g = new Grid { ColumnSpacing = gap,
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) } };
        g.Children.Add(a);
        Grid.SetColumn(b, 1);
        g.Children.Add(b);
        return g;
    }

    public static Grid BotoesRegistro(Button editar, Button excluir)
    {
        var g = DuasColunas(editar, excluir, 8);
        g.Margin = new Thickness(0, 5, 0, 0);
        return g;
    }

    public static SearchBar Pesquisa(string placeholder = "Pesquisar em tempo real...") => new()
    {
        Placeholder = placeholder, BackgroundColor = Painel, TextColor = Texto,
        PlaceholderColor = Muted, CancelButtonColor = Destaque
    };

    public static Label Vazio(string texto) => new()
    {
        Text = texto, TextColor = Muted, FontSize = 14,
        HorizontalTextAlignment = TextAlignment.Center,
        VerticalTextAlignment = TextAlignment.Center,
        Margin = new Thickness(16, 48)
    };

    public static CheckBox Caixa(bool valor) => new()
    {
        IsChecked = valor, Color = Destaque, VerticalOptions = LayoutOptions.Center
    };

    public static RadioButton Radio(string texto, string grupo, bool marcado) => new()
    {
        Content = texto, Value = texto, GroupName = grupo, IsChecked = marcado,
        TextColor = Texto, FontSize = 13
    };

    public static VerticalStackLayout Corpo() => new()
    {
        Padding = new Thickness(20, 18, 20, 24), Spacing = 15
    };
}

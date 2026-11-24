using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ApexFit.ViewModels;

public abstract class ListViewModelBase<T> : ObservableObject
{
    private string _pesquisa = "";
    private List<T> _originais = new();

    public ObservableCollection<T> Itens { get; } = new();

    public string Pesquisa
    {
        get => _pesquisa;
        set
        {
            if (SetProperty(ref _pesquisa, value ?? "")) Filtrar();
        }
    }

    protected void Atualizar(IEnumerable<T> dados)
    {
        _originais = dados.ToList();
        Filtrar();
    }

    protected abstract bool Corresponde(T item, string consulta);

    private void Filtrar()
    {
        Itens.Clear();
        var q = _pesquisa.Trim();
        foreach (var item in _originais.Where(x => q.Length == 0 || Corresponde(x, q)))
            Itens.Add(item);
    }

    protected static bool Contem(string? texto, string consulta) =>
        (texto ?? "").Contains(consulta, StringComparison.CurrentCultureIgnoreCase);
}

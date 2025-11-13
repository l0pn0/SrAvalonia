using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using SrAvalonia.Data;
using System.Linq;

namespace SrAvalonia;

public partial class SuppliersForMaterialWindow : Window
{
    private readonly Material _material;

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
    public SuppliersForMaterialWindow(Material material)
    {
        InitializeComponent();
        _material = material;

        // Установка заголовка окна
        this.Title = $"Поставщики для: {_material.MaterialName}";

        // Загрузка и отображение поставщиков для материала
        LoadSuppliersForMaterial();
    }

    private void LoadSuppliersForMaterial()
    {
        var suppliers = App.dbContext.Supplies
            .Include(s => s.Supplier)
                .ThenInclude(st => st.SupplierType) 
            .Where(s => s.MaterialId == _material.MaterialId)
            .ToList();

        var materialNameTextBlock = this.FindControl<TextBlock>("MaterialNameTextBlock");
        materialNameTextBlock.Text = $"Поставщики для: {_material.MaterialName}";

        var dataGrid = this.FindControl<DataGrid>("dgSuppliers");
        dataGrid.ItemsSource = suppliers;
    }


}
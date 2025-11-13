using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SrAvalonia.Data;
using System.Xml.Linq;
using System;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using Avalonia.Interactivity;
using System.Data;
using System.Linq;


namespace SrAvalonia;

public partial class AddEditMaterialWindow : Window
{
    Material currentMaterial = new Material();

    public AddEditMaterialWindow()
    {
        InitializeComponent();
        LoadComboBoxData();
        DataContext = this.currentMaterial;
    }

    public AddEditMaterialWindow(Material material)
    {
        InitializeComponent();
        this.currentMaterial = material;
        LoadComboBoxData();
        DataContext = this.currentMaterial;
    }

    private void LoadComboBoxData()
    {
        var types = App.dbContext.Materialtypes.OrderBy(x => x.MaterialTypeName).ToList();
        cmbType.ItemsSource = types;

        if (currentMaterial.MaterialTypeId > 0)
        {
            cmbType.SelectedItem = types.FirstOrDefault(x => x.MaterialTypeId == currentMaterial.MaterialTypeId);
        }

        var units = App.dbContext.MaterialUnits.OrderBy(x => x.UnitName).ToList();
        cmbUnit.ItemsSource = units;

        if (currentMaterial.UnitId > 0)
        {
            cmbUnit.SelectedItem = units.FirstOrDefault(x => x.UnitId == currentMaterial.UnitId);
        }
    }

    private void btnClose_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }

    private void btnSave_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(currentMaterial.MaterialName))
        {
            return;
        }

        if (cmbType.SelectedItem is Materialtype selectedType)
        {
            currentMaterial.MaterialTypeId = selectedType.MaterialTypeId;
        }

        if (cmbUnit.SelectedItem is MaterialUnit selectedUnit)
        {
            currentMaterial.UnitId = selectedUnit.UnitId;
        }

        if (currentMaterial.MaterialId == 0)
        {

            App.dbContext.Add(currentMaterial);

        }

        App.dbContext.SaveChanges();
        Close();
    }
}

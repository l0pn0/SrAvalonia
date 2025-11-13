using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SrAvalonia.Data;
using System;
using System.Linq;

namespace SrAvalonia;

public partial class Cal : UserControl
{
    public Cal()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        var productTypes = App.dbContext.Producttypes.ToList();
        var materialTypes = App.dbContext.Materialtypes.ToList();

        cmbProductType.ItemsSource = productTypes;
        cmbMaterialType.ItemsSource = materialTypes;

        if (productTypes.Any()) cmbProductType.SelectedIndex = 0;
        if (materialTypes.Any()) cmbMaterialType.SelectedIndex = 0;
    }

    private void btnCalculate_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        txtResult.Text = string.Empty;

        var selectedProduct = cmbProductType.SelectedItem as Producttype;
        var selectedMaterial = cmbMaterialType.SelectedItem as Materialtype;

        if (selectedProduct == null || selectedMaterial == null)
        {
            txtResult.Text = "Пожалуйста, выберите тип продукции и тип материала";
            return;
        }

        if (!int.TryParse(txtMaterialQty.Text, out int materialQuantity) || materialQuantity <= 0)
        {
            txtResult.Text = "Количество материала должно быть положительным целым числом";
            return;
        }

        if (!double.TryParse(txtParam1.Text, out double paramA) || paramA <= 0)
        {
            txtResult.Text = "Параметр 1 должен быть положительным числом";
            return;
        }

        if (!double.TryParse(txtParam2.Text, out double paramB) || paramB <= 0)
        {
            txtResult.Text = "Параметр 2 должен быть положительным числом";
            return;
        }

        try
        {
            int unitsProduced = ComputeProductionUnits(
                selectedProduct.ProductTypeId,
                selectedMaterial.MaterialTypeId,
                materialQuantity,
                paramA,
                paramB
            );

            if (unitsProduced < 0)
            {
                txtResult.Text = "Невозможно выполнить расчет с указанными данными";
            }
            else
            {
                txtResult.Text = $"Получаемое количество продукции: {unitsProduced} шт.";
            }
        }
        catch (Exception ex)
        {
            txtResult.Text = $"Ошибка при расчете: {ex.Message}";
        }
    }
    private int ComputeProductionUnits(int productTypeId, int materialTypeId, int availableMaterial,
                                      double factorA, double factorB)
    {
        if (availableMaterial <= 0 || factorA <= 0 || factorB <= 0)
            return -1;

        var productType = App.dbContext.Producttypes.FirstOrDefault(pt => pt.ProductTypeId == productTypeId);
        var materialType = App.dbContext.Materialtypes.FirstOrDefault(mt => mt.MaterialTypeId == materialTypeId);

        if (productType == null || materialType == null)
            return -1;

        decimal param1 = (decimal)factorA;
        decimal param2 = (decimal)factorB;
        decimal availableMat = (decimal)availableMaterial;

        decimal baseConsumption = param1 * param2 * productType.TypeCoefficient;

        decimal effectiveMaterial = availableMat / (1 + materialType.LossPercent / 100m);

        int totalUnits = (int)(effectiveMaterial / baseConsumption);

        return totalUnits >= 0 ? totalUnits : 0;
    }

}


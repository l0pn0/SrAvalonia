using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SrAvalonia.Data;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace SrAvalonia;

public partial class AddAndEditSupplier : Window
{
    Supplier currentSupplier = new Supplier();

    public AddAndEditSupplier()
    {
        InitializeComponent();
        LoadComboBoxData();
        DataContext = this.currentSupplier;
    }

    public AddAndEditSupplier(Supplier supplier)
    {
        InitializeComponent();
        this.currentSupplier = supplier;
        LoadComboBoxData();
        DataContext = this.currentSupplier;
    }

    private void LoadComboBoxData()
    {
        var types = App.dbContext.Suppliertypes.OrderBy(x => x.SupplierTypeName).ToList();
        cmbType.ItemsSource = types;

        if (currentSupplier.SupplierTypeId > 0)
        {
            cmbType.SelectedItem = types.FirstOrDefault(x => x.SupplierTypeId == currentSupplier.SupplierTypeId);
        }

        if (currentSupplier.StartDate != default(DateOnly))
        {
            dpStartDate.SelectedDate = new DateTimeOffset(currentSupplier.StartDate.ToDateTime(TimeOnly.MinValue));
        }
    }

    private void btnClose_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }

    private void btnSave_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(currentSupplier.SupplierName))
        {
            return;
        }

        if (cmbType.SelectedItem is Suppliertype selectedType)
        {
            currentSupplier.SupplierTypeId = selectedType.SupplierTypeId;
        }

        if (dpStartDate.SelectedDate.HasValue)
        {
            currentSupplier.StartDate = DateOnly.FromDateTime(dpStartDate.SelectedDate.Value.DateTime);
        }

        if (currentSupplier.SupplierId == 0)
        {

            App.dbContext.Add(currentSupplier);

        }

        App.dbContext.SaveChanges();
        Close();
    }
}
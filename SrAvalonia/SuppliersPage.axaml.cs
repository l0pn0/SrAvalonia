using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;
using MsBox.Avalonia;
using SrAvalonia.Data;
using System.Linq;

namespace SrAvalonia;

public partial class SuppliersPage : UserControl
{

    public SuppliersPage()
    {
        InitializeComponent();
        Refresh();
    }

    public void Refresh()
    {
        var items = App.dbContext.Suppliers
            .Include(x => x.SupplierType)
            .OrderBy(x => x.SupplierId)
            .ToList();
        dgSuppliers.ItemsSource = items;
    }

    private async void AddSupplier_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var addSupplier = new AddAndEditSupplier();

        var parent = this.VisualRoot as Window;
        await addSupplier.ShowDialog(parent);

        Refresh();
    }

    private async void btnEditSupplier_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var supplier = (sender as Button).Tag as Supplier;

        if (supplier != null)
        {
            var editSupplier = new AddAndEditSupplier(supplier);

            var parent = this.VisualRoot as Window;
            await editSupplier.ShowDialog(parent);

            Refresh();
        }
    }
    private async void btnDeleteSupplier_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var supplier = (sender as Button).Tag as Supplier;
        if (supplier == null) return;

        var confirmBox = MessageBoxManager.GetMessageBoxStandard(
            "Подтверждение",
            $"Удалить поставщика {supplier.SupplierName}?",
            ButtonEnum.YesNo,
            Icon.Question
        );

        var result = await confirmBox.ShowAsPopupAsync(this.VisualRoot as Window);

        if (result == ButtonResult.Yes)
        {
            try
            {
                App.dbContext.Suppliers.Remove(supplier);
                App.dbContext.SaveChanges();
                Refresh();
            }
            catch (DbUpdateException ex)
            {
                await MessageBoxManager.GetMessageBoxStandard(new MessageBoxStandardParams
                {
                    ButtonDefinitions = ButtonEnum.Ok,
                    ContentTitle = "Ошибка",
                    ContentMessage = $"Невозможно удалить поставщика: {ex.Message}",
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                }).ShowAsPopupAsync(this.VisualRoot as Window);
            }
        }
    }
}

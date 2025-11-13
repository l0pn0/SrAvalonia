using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;
using MsBox.Avalonia;
using SrAvalonia.Data;
using System;
using System.Linq;
using System.Xml.Linq;

namespace SrAvalonia;

public partial class MaterialsPage : UserControl
{
    public MaterialsPage()
    {
        InitializeComponent();
        Refresh();
    }

    public void Refresh()
    {
        var items = App.dbContext.Materials
            .Include(x => x.MaterialType)
            .Include(x => x.Unit)
            .OrderBy(x => x.MaterialId)
            .ToList();
        dgMaterials.ItemsSource = items;
    }

    private async void AddMaterial_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var addMaterial = new AddEditMaterialWindow();

        var parent = this.VisualRoot as Window;
        await addMaterial.ShowDialog(parent);

        Refresh();
    }

    private async void btnEditMaterial_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var material = (sender as Button).Tag as Material;

        if (material != null)
        {
            var editMaterial = new AddEditMaterialWindow(material);

            var parent = this.VisualRoot as Window;
            await editMaterial.ShowDialog(parent);

            Refresh();
        }
    }


    private async void btnDeleteMaterial_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var material = (sender as Button).Tag as Material;
        if (material == null) return;

        var confirmBox = MessageBoxManager.GetMessageBoxStandard(
            "Подтверждение",
            $"Удалить материал {material.MaterialName}?",
            ButtonEnum.YesNo,
            Icon.Question
        );

        var result = await confirmBox.ShowAsPopupAsync(this.VisualRoot as Window);

        if (result == ButtonResult.Yes)
        {
            try
            {
                // Загружаем материал со связанными поставками
                var materialWithSupplies = App.dbContext.Materials
                    .Include(m => m.Supplies)
                    .FirstOrDefault(m => m.MaterialId == material.MaterialId);

                if (materialWithSupplies != null)
                {
                    // Удаляем связанные поставки
                    App.dbContext.Supplies.RemoveRange(materialWithSupplies.Supplies);

                    // Удаляем материал
                    App.dbContext.Materials.Remove(materialWithSupplies);

                    App.dbContext.SaveChanges();
                    Refresh();
                }
            }
            catch (DbUpdateException ex)
            {
                await MessageBoxManager.GetMessageBoxStandard(new MessageBoxStandardParams
                {
                    ButtonDefinitions = ButtonEnum.Ok,
                    ContentTitle = "Ошибка",
                    ContentMessage = $"Не удалось удалить материал: {ex.InnerException?.Message ?? ex.Message}",
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                }).ShowAsPopupAsync(this.VisualRoot as Window);
            }
            catch (Exception ex)
            {
                await MessageBoxManager.GetMessageBoxStandard(new MessageBoxStandardParams
                {
                    ButtonDefinitions = ButtonEnum.Ok,
                    ContentTitle = "Ошибка",
                    ContentMessage = $"Ошибка при удалении: {ex.Message}",
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                }).ShowAsPopupAsync(this.VisualRoot as Window);
            }
        }
    }

    private async void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var material = (sender as Button)?.Tag as Material;

        if (material != null)
        {
            var suppliersWindow = new SuppliersForMaterialWindow(material);

            var parent = this.VisualRoot as Window;
            await suppliersWindow.ShowDialog(parent);

        }
    }
}
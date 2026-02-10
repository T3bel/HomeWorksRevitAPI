using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Microsoft.Extensions.DependencyInjection;
using Task8_WallAnalyzer.DI;
using Task8_WallAnalyzer.ViewModels;
using Task8_WallAnalyzer.Views;

namespace Task8_WallAnalyzer.Command
{
    [Transaction(TransactionMode.Manual)]
    public class AnalyzeWallCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var services = ServiceConfigurator.Configure(commandData);

            var vm = services.GetRequiredService<MainViewModel>();

            var window = new MainWindow
            {
                DataContext = vm
            };

            window.Show();

            return Result.Succeeded;
        }
    }
}

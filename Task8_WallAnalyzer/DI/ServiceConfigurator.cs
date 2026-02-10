using Autodesk.Revit.UI;
using Microsoft.Extensions.DependencyInjection;
using System;
using Task8_WallAnalyzer.Interfaces;
using Task8_WallAnalyzer.Services;
using Task8_WallAnalyzer.ViewModels;
using Task8_WallAnalyzer.Views;

namespace Task8_WallAnalyzer.DI
{
    public static class ServiceConfigurator
    {
        public static IServiceProvider Configure(ExternalCommandData data)
        {
            var services = new ServiceCollection();

            services.AddSingleton(data);
            services.AddSingleton<IWallSelectionService, WallSelectionService>();
            services.AddSingleton<IWallGeometryService, WallGeometryService>();

            services.AddTransient<MainViewModel>();

            return services.BuildServiceProvider();
        }
    }
}

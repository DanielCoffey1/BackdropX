using System;
using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using Microsoft.Windows.ApplicationModel.WindowsAppRuntime;

namespace BackdropX;

class Program
{
    [DllImport("Microsoft.ui.xaml.dll")]
    private static extern void XamlCheckProcessRequirements();

    [STAThread]
    static void Main(string[] args)
    {
        try
        {
            // Try to initialize Windows App SDK Bootstrapper for unpackaged apps
            // This may throw an exception for unpackaged apps, which we'll handle
            DeploymentResult? deploymentResult = null;
            try
            {
                deploymentResult = DeploymentManager.Initialize();
                System.Diagnostics.Debug.WriteLine($"Windows App SDK Deployment Status: {deploymentResult.Status}");
            }
            catch (Exception bootEx)
            {
                // For unpackaged apps, Initialize() may throw "no package identity" exception
                // This is expected - we'll proceed anyway as the runtime should still be available
                System.Diagnostics.Debug.WriteLine($"Bootstrapper initialization exception (may be expected for unpackaged apps): {bootEx.Message}");
            }
            
            // Proceed with XAML initialization regardless of bootstrapper result
            // The runtime should be available if it's installed
            try
            {
                XamlCheckProcessRequirements();
                
                WinRT.ComWrappersSupport.InitializeComWrappers();
                Microsoft.UI.Xaml.Application.Start((p) =>
                {
                    var context = new Microsoft.UI.Dispatching.DispatcherQueueSynchronizationContext(
                        Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread());
                    System.Threading.SynchronizationContext.SetSynchronizationContext(context);
                    new App();
                });
            }
            catch (Exception initEx)
            {
                System.Console.WriteLine($"Failed to start application: {initEx.Message}");
                System.Diagnostics.Debug.WriteLine($"Initialization exception: {initEx}");
                Environment.Exit(1);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Unexpected exception during startup: {ex}");
            System.Console.WriteLine($"Error: {ex.Message}");
            Environment.Exit(1);
        }
    }
}


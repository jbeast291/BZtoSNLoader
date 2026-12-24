using System;
using System.Threading.Tasks;
using Nautilus.Commands;

namespace BZtoSNLoader;

internal static class GenerateLookupCachesCommand
{
    private static bool running;
    [ConsoleCommand("BZtoSNLoaderGenerateCaches")]
    private static void GenerateLookupCaches()
    {
        ErrorMessage.AddMessage("Started Generating Lookup Caches. Check console for progress and completion");
        if (running) {
            throw new Exception("Already generating lookup caches.");
        }
        running = true;
        Task.Run(() => {
            try {
                BundleDependencyExporter.DumpDependencyData();
                FMODBankDataExport.DumpAudioPathData();
                Plugin.Logger.LogInfo("All Exports finished!");
            } catch(Exception e) {
                Plugin.Logger.LogError(e.Message);
                throw;
            } finally { 
                running = false;
            }
        });
    }
}

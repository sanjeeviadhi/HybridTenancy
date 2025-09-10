using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace HybridTenancy.Service.Helpers
{
    public static class MigrationBundleRunner
    {
        public static async Task RunAsync(string bundlePath, string connectionString)
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = bundlePath,
                    Arguments = $"--connection \"{connectionString}\" --idempotent",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();

            string output = await process.StandardOutput.ReadToEndAsync();
            string error = await process.StandardError.ReadToEndAsync();

            process.WaitForExit();

            if (!string.IsNullOrWhiteSpace(output))
                Console.WriteLine(output);

            if (!string.IsNullOrWhiteSpace(error))
                Console.WriteLine(error);
        }
    }
}

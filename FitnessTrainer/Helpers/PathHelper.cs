using System.IO;

namespace FitnessTrainer.Helpers
{
    public static class PathHelper
    {
        public static string ProjectRoot =>
            Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));

        public static string GetDataFile(string fileName)
            => Path.Combine(ProjectRoot, "Data", fileName);
    }
}

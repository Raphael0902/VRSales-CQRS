using System.IO;
using System.Reflection;
using System.Runtime.Loader;

namespace StorIA_Lite.Api.Loaders
{
    /// <summary>
    /// Custom AssemblyLoadContext implementation for resolving assemblies from a specific library directory.
    /// </summary>
    /// <remarks>
    /// This class is used to load assemblies from a 'lib' folder relative to the application's base directory.
    /// It helps in managing dependencies for plugins or extensions that are not part of the standard output.
    /// </remarks>
    internal sealed class LibResolver : AssemblyLoadContext
    {
        private readonly string _libPath;

        /// <summary>
        /// Initializes a new instance of the <see cref="LibResolver"/> class.
        /// </summary>
        /// <param name="baseDir">
        /// The base directory of the application. The resolver will look for a 'lib' subdirectory here.
        /// </param>
        public LibResolver(string baseDir)
        {
            _libPath = Path.Combine(baseDir, "lib");
        }

        /// <summary>
        /// Overrides the default load behavior to resolve assemblies from the configured library path.
        /// </summary>
        /// <param name="assemblyName">The name of the assembly to load.</param>
        /// <returns>
        /// The loaded <see cref="Assembly"/> if found; otherwise, <c>null</c>.
        /// </returns>
        protected override Assembly? Load(AssemblyName assemblyName)
        {
            // Standard resolution: Look for a DLL with the exact name in the root of the lib folder.
            string assemblyPath = Path.Combine(_libPath, $"{assemblyName.Name}.dll");
            if (File.Exists(assemblyPath))
            {
                // LOAD CONTEXT:
                // Loads the assembly into the current context, respecting dependencies.
                return LoadFromAssemblyPath(assemblyPath);
            }

            // RECURSIVE SEARCH:
            // Some packages (like runtimes) might have complex folder structures.
            // We attempt to find the DLL in subdirectories if the direct lookup fails.
            if (Directory.Exists(_libPath))
            {
                var files = Directory.GetFiles(_libPath, $"{assemblyName.Name}.dll", SearchOption.AllDirectories);
                if (files.Length > 0)
                {
                    // FIRST MATCH WINS:
                    // We return the first occurrence found. This implies that duplicate assembly names
                    // across different subfolders are not supported deterministically.
                    return LoadFromAssemblyPath(files[0]);
                }
            }

            return null;
        }
    }
}

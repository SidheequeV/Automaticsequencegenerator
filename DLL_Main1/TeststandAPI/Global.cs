using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using DLL_Main.DLL;
using Mono.Cecil;
using Mono.Cecil.Cil;
using NationalInstruments.TestStand.Interop.API;

namespace TestStandAPIapplication
{


    public class DllManager
    {
        /// <summary>
        /// Replaces a dependency DLL in the executable folder and loads it dynamically.
        /// </summary>
        /// <param name="sourceDllPath">Full path to the new DLL you want to copy.</param>
        /// <param name="dllFileName">The name of the DLL (e.g., "MyDependency.dll").</param>
        /// <returns>The loaded Assembly, or null if failed.</returns>
        public static Assembly ReplaceAndLoadDll(string sourceDllPath, string dllFileName)
        {
            string exeFolder = AppDomain.CurrentDomain.BaseDirectory;
            string targetDllPath = Path.Combine(exeFolder, dllFileName);

            // Step 1: Delete old DLL if it exists and is not loaded
            if (File.Exists(targetDllPath))
            {
                try
                {
                    // Check if file is locked
                    using (FileStream stream = File.Open(targetDllPath, FileMode.Open, FileAccess.Read, FileShare.None))
                    {
                        
                    }

                    File.Delete(targetDllPath);
                }
                catch (IOException)
                {
                    MessageBox.Show($"Cannot delete {dllFileName} because it is currently in use. Please stop using it before replacing.", "File Locked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
            }

            // Step 2: Copy new DLL to exe folder
            try
            {
                File.Copy(sourceDllPath, targetDllPath, overwrite: true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to copy DLL: {ex.Message}", "Copy Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            // Step 3: Load DLL dynamically
            try
            {
                Assembly assembly = Assembly.LoadFrom(targetDllPath);
                return assembly;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load DLL: {ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
    }



    public static class Global
    {
        public static List<string> ClassList = new List<string>();
        public static List<string> mets = new List<string>();
        public static List<Step> stepList = new List<Step>();
        public static List<Sequence> SequencesList = new List<Sequence>();

        public static (List<Step> setstepList, List<Step> MainstepList, List<Step> CleanupStepList) MystepList
            = (new List<Step>(), new List<Step>(), new List<Step>());

        // Example: dictionary to store methods per class
        public static Dictionary<string, List<string>> MethodsByClass = new Dictionary<string, List<string>>();

        // Example: store class instances if needed
        public static Dictionary<string, object> ClassInstances = new Dictionary<string, object>();

        public static List<sequences> Datacontainer = new List<sequences>();


        public static string Findtesttype(string assemblyPath, string stepname, string class1, string namespace1)
        {
            try
            {
                // Load the assembly definition
                AssemblyDefinition assembly = AssemblyDefinition.ReadAssembly(assemblyPath);
                List<string> targetFunctionName = new List<string> { "AddTest", "AddTestPassFail" };

                // Console.WriteLine($"Analyzing assembly: {assembly.Name.Name}");

                // Iterate through all modules, types, and methods
                foreach (var module in assembly.Modules)
                {

                    var groupedByNamespace = module.Types
              .Where(t => !string.IsNullOrEmpty(t.Namespace))
              .GroupBy(t => t.Namespace);

                    foreach (var nsGroup in groupedByNamespace)
                    {


                        if (nsGroup.Key == namespace1)
                        {

                            foreach (var type in nsGroup)
                            {
                                if (type.Name == class1)
                                {
                                    foreach (var method in type.Methods
        .Where(m => m.IsPublic && !m.IsConstructor && !m.IsGetter && !m.IsSetter)) // This includes all methods (public, private, etc.)
                                    {

                                        if (method.Name == stepname && method.Name != "Initialize" && method.Name != "Dispose" && method.Name != "Release")
                                        {
                                            if (method.HasBody)
                                            {

                                                var instructions = method.Body.Instructions;
                                                int addTestCount = 0;
                                                bool isInsideLoop = false;

                                                
                                                for (int i = 0; i < instructions.Count; i++)
                                                {
                                                    var inst = instructions[i];

                                                    
                                                    if ((inst.OpCode == OpCodes.Br || inst.OpCode == OpCodes.Br_S ||
                                                         inst.OpCode == OpCodes.Brtrue || inst.OpCode == OpCodes.Brtrue_S ||
                                                         inst.OpCode == OpCodes.Brfalse || inst.OpCode == OpCodes.Brfalse_S) &&
                                                        inst.Operand is Instruction target &&
                                                        instructions.IndexOf(target) < i)
                                                    {
                                                        isInsideLoop = true;
                                                    }

                                                    
                                                    if ((inst.OpCode == OpCodes.Call || inst.OpCode == OpCodes.Callvirt))
                                                    {
                                                        var called = inst.Operand as MethodReference
                                                                     ?? (inst.Operand as GenericInstanceMethod)?.ElementMethod;

                                                        if (called == null)
                                                            continue;

                                                        
                                                        if (called.Name.StartsWith("get_") || called.Name.StartsWith("set_"))
                                                            continue;
                                                        if (called.DeclaringType.FullName.StartsWith("System.") ||
                                                            called.DeclaringType.FullName.Contains("Collections.Generic"))
                                                            continue;

                                                        
                                                        if (called.Name.Equals("AddTest", StringComparison.OrdinalIgnoreCase))
                                                        {
                                                            addTestCount++;
                                                        }
                                                    }
                                                }

                                                
                                                if (addTestCount == 0)
                                                    return "PassFailTestWithNameChange"; // no AddTest found

                                                if (addTestCount > 1 || isInsideLoop)
                                                    return "MultipleNumericLimitTestWithNameChange"; // multiple or looped AddTest

                                                return "NumericLimitTestWithNameChange"; // single AddTest
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                return "sorry";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sorry Error occured");
                return "sorry";
            }
        }

    }


    public class sequences
    {
        public string Name { get; set; }
        public List<Steps> stepss = new List<Steps>();
    }

    public class Steps
    {
        public string Name { get; set; }

        public string DupName { get; set; }

        public List<parameterandreturn> parameterss = new List<parameterandreturn>();
        public string Steptype { get; set; }

        public string? methodreturn { get; set; }

        public string? methodreturnvalue { get; set; }

        // public int index {get; set; }}
    }


    public class parameterandreturn
    {
        public String Name { get; set; }
        //if that parameter is not return type then true else its false
        //public bool parameter { get; set; }

        public string? datatype { get; set; }

        public string? value { get; set; }
        public string? Action { get; set; }
        // public string? Action { get; set; }


    }
}

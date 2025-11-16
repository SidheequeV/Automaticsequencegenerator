using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mono.Cecil;

namespace DLL_Main.DLL
{
    public class DataModelFun
    {

        protected List<DllNamespace> Dllnamespaces = new List<DllNamespace>();

        public List<DllNamespace> Data_model(string selectedPath)
        {
            List<string> options = new List<string>();

            var assembly = AssemblyDefinition.ReadAssembly(selectedPath);

            foreach (var module in assembly.Modules)
            {
                var groupedByNamespace = module.Types
                    .Where(t => !string.IsNullOrEmpty(t.Namespace))
                    .GroupBy(t => t.Namespace);

                foreach (var nsGroup in groupedByNamespace)
                {
                    var ns = new DllNamespace { Name = nsGroup.Key };

                    foreach (var type in nsGroup)
                    {
                        var cls = new DllClass { Name = type.Name };

                        foreach (var method in type.Methods
    .Where(m => m.IsPublic && !m.IsConstructor && !m.IsGetter && !m.IsSetter))
                        {
                            var m = new DllMethod { Name = method.Name, DupName = method.Name };

                            m.method_ret = method.ReturnType.FullName;


                            foreach (var param in method.Parameters)
                            {
                                var resolvedType = param.ParameterType.Resolve();

                                var dllParam = new DllParameter
                                {
                                    Name = param.Name,
                                    Type = param.ParameterType.FullName,
                                    Value = null // To be filled in UI

                                };




                                m.Parameters.Add(dllParam);

                                //If parameter is there then need to add that much step
                                //First will check for ENUM
                                if (resolvedType != null && resolvedType.IsEnum)
                                {
                                    dllParam.Type = "Enum";

                                    options = resolvedType.Fields
                                        .Where(f => f.IsLiteral)
                                        .Select(f => f.Name)
                                        .ToList();  // list of enum values
                                }

                                //check for list also same
                                if (param.ParameterType is GenericInstanceType git &&
                                 git.ElementType.FullName.StartsWith("System.Collections.Generic.List"))
                                {
                                    dllParam.Type = "List";

                                    var elementType = git.GenericArguments[0].Resolve();
                                    options = elementType?.Fields?
                                        .Where(f => f.IsLiteral)
                                        .Select(f => f.Name)
                                        .ToList();
                                }


                            }

                            if(options.Count>0)
                            {
                                foreach(var methodname in options)
                                {
                                    DllMethod tempmethod = new DllMethod { Name = m.Name };
                                    tempmethod.method_ret = m.method_ret;
                                    tempmethod.DupName = methodname;
                                    tempmethod.method_val = m.method_val;
                                    tempmethod.Parameters = m.Parameters;
                                    cls.Methods.Add(tempmethod);
                                   
                                }
                                options.Clear(); 
                            }
                            else
                            {
                                cls.Methods.Add(m);
                            }

                                





                        }

                        ns.Classes.Add(cls);
                    }

                    Dllnamespaces.Add(ns);
                }
            }

            return Dllnamespaces;
        }


    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mono.Cecil;


namespace DLL_Main.DLL
{

    
    #region Namespace

    public class DllNamespace
    {
        public string Name { get; set; }
        public List<DllClass> Classes { get; set; } = new();


    }

    #endregion
    #region Dllclass
    public class DllClass
    {
        public string Name { get; set; }
        
        public List<DllMethod> Methods { get; set; } = new();

    }

    #endregion
    #region DllMethod
    public class DllMethod
    {
        public string Name { get; set; }

        public string DupName { get; set; }
        public List<DllParameter> Parameters { get; set; } = new();

        public string? Methodsteptype { get; set; }// this is where will store the step type

        public string? method_ret { get; set; }

        public string? method_val { get; set; }

        bool methodselected = false;

    }

    #endregion

    #region Dllparameter
    public class DllParameter
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string? Value { get; set; } // This is where you store user input
    }

    #endregion
}

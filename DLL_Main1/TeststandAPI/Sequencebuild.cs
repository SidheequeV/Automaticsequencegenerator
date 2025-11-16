using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Authentication.ExtendedProtection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DLL_Main.DLL;
using Microsoft.VisualBasic;
using NationalInstruments.TestStand.Interop.API;
using TSAdp;
using DLL_Main;
using System.Xml.Linq;
using Module = NationalInstruments.TestStand.Interop.API.Module;
using Mono.Cecil;
using static System.Windows.Forms.Design.AxImporter;
using Thread = NationalInstruments.TestStand.Interop.API.Thread;
using static System.Windows.Forms.DataFormats;
using System.DirectoryServices.ActiveDirectory;
using System.Runtime.CompilerServices;
using static System.Net.Mime.MediaTypeNames;
using Step = NationalInstruments.TestStand.Interop.API.Step;
using Devices.Library.Family.PowerSupply;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using TestSet.MATS.Attributes;
using TestSet.RCTS;
using System.Linq.Expressions;


namespace TestStandAPIapplication
{
    #region Sequenceclass

    public static class SequenceFileClass
    {
        public static EngineClass engineClass = new EngineClass();
        public static SequenceFile mySequenceFile;
        public static string assemblypath;
        public static string nameSpaceName;
        public static SequenceContext seq_context = null;





        public static void CreateSeqFile(string path, string SeqFileName)
        {




            engineClass.SetConfigDirectory(@"C:\RW_APPS\TestStand19.0\TSSA - 022\TestStand 2019\Cfg", true);



            PropertyObjectFile myPalette =
                engineClass.NewPropertyObjectFile((PropertyObjectFileTypes.FileType_TypePaletteFile));

            myPalette.Path = @"C:\RW_APPS\TestStand19.0\TSSA-022\TestStand 2019\Components\TypePalettes\MyTypes.ini";

            engineClass.LoadTypePaletteFilesEx();

            PropertyObjectFile[] myPalettes = new PropertyObjectFile[] { };

            myPalettes = engineClass.GetTypePaletteFileList();




            List<PropertyObjectFile> combined = new List<PropertyObjectFile>(myPalettes);

            combined.Add(myPalette);

            PropertyObjectFile[] newPaletteList = combined.ToArray();

            myPalette.ReadFile(TypeConflictHandlerTypes.ConflictHandler_Error);

            engineClass.SetTypePaletteFileList(newPaletteList);

            engineClass.LoadTypePaletteFilesEx();


            mySequenceFile = engineClass.NewSequenceFile();

            mySequenceFile.Path = path + '/' + SeqFileName;

            mySequenceFile.AsPropertyObjectFile()

                .WriteFile((NationalInstruments.TestStand.Interop.API.WriteFileFormat.WriteFileFormat_Current));

            mySequenceFile.Save(mySequenceFile.Path);

            if (mySequenceFile.NumSequences == 1)

            {

                MessageBox.Show("Adding New Sequence File");

                //go to click convert button

            }




        }

    }


    public static class SequenceClass
    {


        public static List<string> classnames;

        public static List<string> MethodsList;

        public static List<Sequence> myseSequences = new List<Sequence>() { };


        public static void Add_para(string sequencename, Dictionary<string, string> para_steps, string seq_path, string dll_path)
        {

            int metatoken = -1;

            SequenceFileClass.engineClass.LoadTypePaletteFilesEx();
            PropertyObjectFile myPalette =
                SequenceFileClass.engineClass.NewPropertyObjectFile(PropertyObjectFileTypes.FileType_TypePaletteFile);
            myPalette.Path = @"C:\RW_APPS\TestStand19.0\TSSA-022\TestStand 2019\Components\TypePalettes\MyTypes.ini";


            SequenceFileClass.engineClass.LoadTypePaletteFilesEx(TypeConflictHandlerTypes.ConflictHandler_Prompt, 0);


            SequenceFile mySequenceFiles = SequenceFileClass.engineClass.GetSequenceFileEx(seq_path, 0);

            Sequence MySequence = mySequenceFiles.GetSequenceByName(sequencename);


                foreach (var pair in para_steps)
                {

                    try
                    {
                        Step s = MySequence.GetStepByName(pair.Value, StepGroups.StepGroup_Main);

                        if (s.StepGroup == StepGroups.StepGroup_Main)
                        {

                            PropertyObject po = s.AsPropertyObject();

                            po.SetValString("TestSubParagraphNumber", 1, "." + pair.Key);
                        }
                    }
                    catch
                    {

                    }
                }
                mySequenceFiles.Save(seq_path);



            }


        public static List<sequences> LoadSequence(SequenceContext sequenceContext, string seqfileName)
        {

            List<sequences> datacont = new List<sequences>();
            int index = 0;

            SequenceFile seqF = SequenceFileClass.engineClass.GetSequenceFileEx(seqfileName);
            int seqcount = seqF.NumSequences;



            if (seqcount > 0)
            {
                for (int i = 0; i < seqcount; i++)
                {

                    Sequence s = seqF.GetSequence(i);
                    var sequences1 = new sequences { Name = s.Name };

                    for (int j = 0; j < s.GetNumSteps(0); j++)
                    {

                        Step setStep1 = s.GetStep(j, 0);
                        Steps s1 = new Steps() { Name = setStep1.Name };

                        sequences1.stepss.Add(s1);
                    }



                    for (int j = 0; j < s.GetNumSteps(StepGroups.StepGroup_Main); j++)
                    {

                        Step setStep2 = s.GetStep(j, StepGroups.StepGroup_Main);
                        Steps s2 = new Steps() { Name = setStep2.Name };
                        sequences1.stepss.Add(s2);
                    }

                    for (int j = 0; j < s.GetNumSteps(StepGroups.StepGroup_Cleanup); j++)
                    {

                        Step setStep3 = s.GetStep(j, StepGroups.StepGroup_Cleanup);
                        Steps s3 = new Steps() { Name = setStep3.Name };
                        sequences1.stepss.Add(s3);
                    }

                    datacont.Add(sequences1);

                }


            }
            else
            {




            }

            return datacont;

        }



        public static void CreateSequence(SequenceContext sequenceContext, sequences clasReferences, string path,
            string DllPath, string Name_space, string subsequenceaction)
        {
            int i = 0;
            string assemblyout;

            int metatoken = -1;

            SequenceFileClass.engineClass.LoadTypePaletteFilesEx();
            PropertyObjectFile myPalette =
                SequenceFileClass.engineClass.NewPropertyObjectFile(PropertyObjectFileTypes.FileType_TypePaletteFile);
            myPalette.Path = @"C:\RW_APPS\TestStand19.0\TSSA-022\TestStand 2019\Components\TypePalettes\MyTypes.ini";


            SequenceFileClass.engineClass.LoadTypePaletteFilesEx(TypeConflictHandlerTypes.ConflictHandler_Prompt, 0);


            SequenceFile mySequenceFiles = SequenceFileClass.engineClass.GetSequenceFileEx(path, 0);
            Sequence MySequence = SequenceFileClass.engineClass.NewSequence();
            MySequence.Name = clasReferences.Name;
            mySequenceFiles.InsertSequenceEx(1, MySequence);

            //get the Acceptance sequence
            Sequence mainSequence = mySequenceFiles.GetSequenceByName("Acceptance Test");

            //whatever step adding , that adding in Acceptance also
            if (mainSequence.Name == "Acceptance Test")
            {

                foreach (var data in Global.Datacontainer)
                {

                    if (data.Name == "Acceptance Test")
                    {

                        if (!data.stepss.Any(x => x.Name == MySequence.Name + "s"))
                        {


                            Step s = SequenceFileClass.engineClass.NewStep("", subsequenceaction);


                            s.Name = MySequence.Name + "s";



                            PropertyObject po = s.AsPropertyObject();

                            po.SetValString("TS.SData.SFPath", 0, path);

                            po.SetValString("TS.SData.SeqName", 0, MySequence.Name);

                            mainSequence.InsertStep(s, mainSequence.GetNumSteps(StepGroups.StepGroup_Main), StepGroups.StepGroup_Main);
                        }


                    }

                }


            }

            PropertyObject locals = MySequence.Locals;

            mySequenceFiles.Save(path);
            SequenceFileClass.engineClass.LoadTypePaletteFilesEx();


            MySequence.Locals.NewSubProperty("TestObject", PropertyValueTypes.PropValType_Reference, false, "", 0);


            mySequenceFiles.Save(path);

            foreach (var stepss in clasReferences.stepss)
            {




                Step step = SequenceFileClass.engineClass.NewStep("DotNet Adapter", stepss.Steptype);
                mySequenceFiles.Save(path);



                step.Name = stepss.Name;
                if (stepss.Name.IndexOf("Init", StringComparison.OrdinalIgnoreCase) >= 0)
                    MySequence.InsertStep(step, 0, StepGroups.StepGroup_Setup);
                else if (stepss.Name.IndexOf(("dispose"), StringComparison.OrdinalIgnoreCase) >= 0)
                    MySequence.InsertStep(step, 0, StepGroups.StepGroup_Cleanup);
                else if (stepss.Name.IndexOf(("release"), StringComparison.OrdinalIgnoreCase) >= 0)
                    MySequence.InsertStep(step, 0, StepGroups.StepGroup_Cleanup);
                else
                    MySequence.InsertStep(step, 0, StepGroups.StepGroup_Main);
                DotNetModule myModule = (DotNetModule)step.Module;
                //DotNetCall dotNetCall=new DotNetCall();
                // Assembly.LoadFrom(DllPath);
                step.AsPropertyObject().SetValString("TS.SData.AssemblyPath", 0, DllPath);
                //myModule.SetAssembly(DotNetModuleAssemblyLocations.DotNetModule_AssemblyLocation_File, "TS.SData.AssemblyPath");

                try
                {
                    


                    Assembly assembly = Assembly.LoadFrom(DllPath);

                int metadataToken = -1;
                myModule.ClassName = $"{Name_space}.{clasReferences.Name}";
                Type mytType = assembly.GetType(myModule.ClassName);

                
                    MethodInfo mymethinfo = mytType.GetMethod(step.Name);
                    metatoken = mymethinfo.MetadataToken;

                   step.Name = stepss.DupName;
                   // mySequenceFiles.Save(path);
                }
                catch
                {
                    MessageBox.Show("Please check whether loaded the correct Assembly Version RCTS or MATS");
                    return;
                }




                try
                {

                    //common thing is to add function parameters and returntype add that here

                    if (stepss.Name.IndexOf("Init", StringComparison.OrdinalIgnoreCase) >= 0)
                    {

                        int flag = 0; // to check the returntype
                        myModule.CreateObject = true; // constructor calling
                        var x = myModule.ConstructorPrototype;

                        var y = myModule.ConstructorParameters;

                        var z = myModule.Parameters;

                        myModule.MemberName = step.Name; //giving the class name


                        myModule.LoadPrototypeFromMetadataToken(metatoken, 0); //loading the function
                                                                               //  dotNetCall.LoadPrototypeFromSignature(step.Name, true, 0);
                        myModule.LoadMemberInfo(); //loading

                        mySequenceFiles.Save(path); //save to edit


                        //going through the table and checking the parameter values
                        foreach (var methods in clasReferences.stepss)
                        {
                            if (methods.Name == step.Name)
                            {
                                int j = 1;

                                //maintaining the return type to avoid the clash
                                if (methods.methodreturn == "System.Void")
                                    j = 0;
                                else
                                {
                                    j = 1;
                                    flag = 1;

                                }


                                foreach (var param in methods.parameterss)
                                {


                                    if (param.value != null)
                                    {
                                        step.AsPropertyObject().SetValString($"TS.SData.Calls[1].Params[{j}].ArgVal", 0,
                                            param.value);
                                        j++;

                                    }


                                }

                                if (flag != 0)
                                {
                                    step.AsPropertyObject().SetValString($"TS.SData.Calls[1].Params[{0}].ArgVal", 0,
                                        methods.methodreturnvalue);
                                    flag = 0;
                                }
                            }


                        }

                        //Need to load for constructor 
                        //as of now just embedd the value

                        var test = step.AsPropertyObject().GetPropertyObject("TS.SData.Calls[0].Params[0]", 0);


                        if (test != null) ;
                        {
                            step.AsPropertyObject().SetValString("TS.SData.Calls[0].Params[0].ArgVal", 0, "Locals.TestObject");
                        }

                        test = step.AsPropertyObject().GetPropertyObject("TS.SData.Calls[0].Params[1]", 0);

                        if (test != null) ;
                        {
                            step.AsPropertyObject().SetValString("TS.SData.Calls[0].Params[1].ArgVal", 0, "FileGlobals.TestState");
                        }

                        test = step.AsPropertyObject().GetPropertyObject("TS.SData.Calls[0].Params[2]", 0);

                        if (test != null) ;
                        {
                            step.AsPropertyObject().SetValString("TS.SData.Calls[0].Params[2].ArgVal", 0, "ThisContext.ThisContext");
                        }
                    }

                    else
                    {



                        myModule.Calls.New(0);
                        DotNetCall dotNetCall = myModule.Calls[0];
                        dotNetCall.LoadPrototypeFromSignature("Use Existing Object", true, 0);

                        var objparam = dotNetCall.Parameters[0];
                        objparam.DisposeObject = true;
                        objparam.ValueExpr = "Locals.TestObject";

                        myModule.MemberType = DotNetModuleMemberTypes.DotNetMember_GetProperty;
                        myModule.MemberType = DotNetModuleMemberTypes.DotNetMember_CallMethod;
                        myModule.MemberName = stepss.Name;
                        myModule.LoadPrototypeFromMetadataToken(metatoken, 0);
                        myModule.LoadMemberInfo();
                        myModule.UseStepLoadOptions = true;


                        mySequenceFiles.Save(path);

                        int flag = 0;
                        //going through the table and checking the parameter values
                        foreach (var methods in clasReferences.stepss)
                        {
                            if (methods.Name == step.Name)
                            {
                                int j = 1;

                                //maintaining the return type to avoid the clash
                                if (methods.methodreturn == "System.Void")
                                    j = 0;
                                else
                                {
                                    j = 1;
                                    flag = 1;

                                }



                                foreach (var param in methods.parameterss)
                                {

                                    if (methods.methodreturn == "System.String")
                                    {

                                        param.value = "\"" + param.value + "\"";
                                    }



                                    if (param.value != null)
                                    {
                                        step.AsPropertyObject().SetValString($"TS.SData.Calls[1].Params[{j}].ArgVal", 0,
                                            param.value);
                                        j++;

                                    }


                                }

                                if (flag != 0)
                                {

                                    if (methods.methodreturn == "System.String")
                                    {

                                        methods.methodreturnvalue = "\"" + methods.methodreturnvalue + "\"";
                                    }

                                    step.AsPropertyObject().SetValString($"TS.SData.Calls[1].Params[{0}].ArgVal", 0,
                                        methods.methodreturnvalue);
                                    flag = 0;
                                }
                            }


                        }



                    }
                    


                }
                catch
                {

                }





                // mySequenceFiles.Save(path);

            }

            int stepcount = MySequence.GetNumSteps(StepGroups.StepGroup_Cleanup);

            Step End_step = SequenceFileClass.engineClass.NewStep("", "SequenceCall");
            //End_step.Name = "Check For Run-Time Errors";
           
            //end.SetValString("TS.SData.SeqName", 0, "Check For Run-Time Error");

          
           
           // End_step = (Step)se;
            End_step.Name = "Check For Run-Time Error";

            PropertyObject end = End_step.AsPropertyObject();
            end.SetValString("TS.SData.SFPath", 0, @"C:\RW_APPS\TestStand19.0\TSSA-022\TestStand 2019\Components\Models\TestStandModel.Seq");
            end.SetValString("TS.SData.SeqName", 0, "Check For Run-Time Error");
            Module End_mod = (Module)End_step.Module;
            bool pro = End_mod.LoadPrototype(0);            
            MySequence.InsertStep(End_step, stepcount, StepGroups.StepGroup_Cleanup);

            //Need to add the Check For Run-Time Errors in Data container
            foreach (var data in Global.Datacontainer)
            {

                if (data.Name == MySequence.Name)
                {

                    if (!data.stepss.Any(x => x.Name == End_step.Name))
                    {
                        data.stepss.Add(new Steps { Name = End_step.Name });
                    }


                }

            }


            mySequenceFiles.Save(path);// changed from top to here.


            
        }
    }


    #endregion

    #region Steps

    public static class StepClass
    {
        private static int stepindex = 1;
        public static List<Step> StepsList;



        public static List<Step> StepBox()
        {
            return StepsList;
        }



        public static void DeleteSequence(string sequenceName, string path)
        {
            // Load type palettes if needed
            SequenceFileClass.engineClass.LoadTypePaletteFilesEx();

            // Open the sequence file
            SequenceFile mySequenceFile = SequenceFileClass.engineClass.GetSequenceFileEx(path, 0);

            // Check if the sequence exists
            int index = 0;
            if ((index = mySequenceFile.GetSequenceIndex(sequenceName)) != -1)
            {
                // Remove the sequence
                mySequenceFile.RemoveSequence(index);
                MessageBox.Show($"Sequence '{sequenceName}' deleted.");

                // Save the updated file
                mySequenceFile.Save(path);


            }
            else
            {
                MessageBox.Show($"Sequence '{sequenceName}' not found.");


            }
        }





    }
    #endregion
}





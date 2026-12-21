#region license
// This file is part of Vocaluxe.
// 
// Vocaluxe is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// Vocaluxe is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with Vocaluxe. If not, see <http://www.gnu.org/licenses/>.
#endregion

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using Vocaluxe.Base.ThemeSystem;
using VocaluxeLib;
using VocaluxeLib.Log;
using VocaluxeLib.Menu;
using VocaluxeLib.PartyModes;
using VocaluxeLib.Xml;

namespace Vocaluxe.Base
{
    static class CParty
    {
        private const int _PartyModeSystemVersion = 2;

        private static readonly Dictionary<int, SPartyMode> _PartyModes = new Dictionary<int, SPartyMode>();
        private static int _NextId;
        private static IPartyMode _CurrentPartyMode;

        #region public stuff
        public static bool Init()
        {
            if (_PartyModes.Count > 0)
            {
                return false; //Already initialized
            }

            var pm = new SPartyMode
            {
                Info = new SPartyModeInfos { Author = "Vocaluxe Team", Description = "Normal game", Name = "Normal", TargetAudience = "Just a normal game for everyone" },
                PartyMode = new CPartyModeNormal(-1),
                PartyModeSystemVersion = _PartyModeSystemVersion,
                ScreenFiles = new List<string>()
            };
            _PartyModes.Add(-1, pm);
            _CurrentPartyMode = pm.PartyMode;
            Debug.Assert(_CurrentPartyMode != null && _CurrentPartyMode.Id == -1);

            //load other party modes
            _LoadPartyModes();
            return _CurrentPartyMode.Init();
        }

        public static int CurrentPartyModeId
        {
            get { return _CurrentPartyMode.Id; }
            set
            {
                if (_CurrentPartyMode.Id == value)
                {
                    _CurrentPartyMode.SetDefaults();
                    return;
                }

                if (value != -1 && !_PartyModes.ContainsKey(value))
                {
                    throw new ArgumentException("Partymode with Id=" + value + " does not exist!");
                }

                var pm = _PartyModes[value].PartyMode;
                if (pm.Init())
                {
                    _CurrentPartyMode = pm;
                }
                else
                {
                    CLog.Error("Could not init PartyMode \"" + _PartyModes[value].Info.Name + "\"! Removing...", true);
                    _PartyModes.Remove(value);
                }
            }
        }

        public static int Count
        {
            get { return _PartyModes.Count; }
        }

        public static void ReloadTheme()
        {
            foreach (var pm in _PartyModes.Values)
            {
                pm.PartyMode.ReloadTheme();
            }
        }

        public static void ReloadSkin()
        {
            foreach (var pm in _PartyModes.Values)
            {
                pm.PartyMode.ReloadSkin();
            }
        }

        public static void SaveThemes()
        {
            foreach (var pm in _PartyModes.Values)
            {
                pm.PartyMode.SaveScreens();
            }
        }

        public static List<SPartyModeInfos> GetPartyModeInfos()
        {
            var list = new List<SPartyModeInfos>();
            foreach (var pm in _PartyModes.Values)
            {
                if (pm.PartyMode.Id >= 0)
                {
                    list.Add(pm.Info);
                }
            }

            return list;
        }

        public static void SetNormalGameMode()
        {
            CSongs.ResetPartySongSung();
            CurrentPartyModeId = -1;
        }

        public static bool SetPartyMode(int partyModeId)
        {
            CurrentPartyModeId = partyModeId;
            return _CurrentPartyMode.Id == partyModeId;
        }
        #endregion public stuff

        #region Interface
        public static void UpdateGame()
        {
            _CurrentPartyMode.UpdateGame();
        }

        public static IMenu GetStartScreen()
        {
            return _CurrentPartyMode.GetStartScreen();
        }

        public static SScreenSongOptions GetSongSelectionOptions()
        {
            return _CurrentPartyMode.GetScreenSongOptions();
        }

        public static void OnSongChange(int songIndex, ref SScreenSongOptions screenSongOptions)
        {
            _CurrentPartyMode.OnSongChange(songIndex, ref screenSongOptions);
        }

        public static void OnCategoryChange(int categoryIndex, ref SScreenSongOptions screenSongOptions)
        {
            _CurrentPartyMode.OnCategoryChange(categoryIndex, ref screenSongOptions);
        }

        public static void SetSearchString(string searchString, bool visible)
        {
            _CurrentPartyMode.SetSearchString(searchString, visible);
        }

        public static void JokerUsed(int teamNr)
        {
            _CurrentPartyMode.JokerUsed(teamNr);
        }

        public static void SongSelected(int songId)
        {
            _CurrentPartyMode.SongSelected(songId);
        }

        public static void FinishedSinging()
        {
            _CurrentPartyMode.FinishedSinging();
        }

        public static void LeavingScore()
        {
            _CurrentPartyMode.LeavingScore();
        }

        public static void LeavingHighscore()
        {
            _CurrentPartyMode.LeavingHighscore();
        }
        #endregion Interface

        #region private stuff
        private static void _LoadPartyModes()
        {
            var files = new List<string>();
            files.AddRange(CHelper.ListFiles(CSettings.FolderNamePartyModes, "*.xml", false, true));

            foreach (var file in files)
            {
                SPartyMode pm;
                if (_LoadPartyMode(file, out pm))
                {
                    _PartyModes.Add(pm.PartyMode.Id, pm);
                }
            }
        }

        private static bool _LoadPartyMode(string filePath, out SPartyMode pm)
        {
            var deser = new CXmlDeserializer();
            try
            {
                pm = deser.Deserialize<SPartyMode>(filePath);
                if (pm.PartyModeSystemVersion != _PartyModeSystemVersion)
                {
                    throw new Exception("Wrong PartyModeSystemVersion " + pm.PartyModeSystemVersion + " expected: " + _PartyModeSystemVersion);
                }

                if (pm.ScreenFiles.Count == 0)
                {
                    throw new Exception("No ScreenFiles found");
                }
            }
            catch (Exception e)
            {
                pm = new SPartyMode();
                CLog.Error("Error loading PartyMode file " + filePath + ": " + e.Message);
                return false;
            }

            var pathToPm = Path.Combine(CSettings.ProgramFolder, CSettings.FolderNamePartyModes, pm.Info.Folder);
            var pathToCode = Path.Combine(pathToPm, CSettings.FolderNamePartyModeCode);

            var filesToCompile = new List<string>();
            filesToCompile.AddRange(CHelper.ListFiles(pathToCode, "*.cs", false, true));

            var output = _LoadOrCompileFiles(filesToCompile.ToArray(), pm.Info.Folder);
            if (output == null)
            {
                return false;
            }

            var instance = output.CreateInstance(typeof(IPartyMode).Namespace + "." + pm.Info.Folder + "." + pm.Info.PartyModeFile, false,
                BindingFlags.Public | BindingFlags.Instance, null, new object[] { _NextId++ }, null, null);
            if (instance == null)
            {
                CLog.Error("Error creating Instance of PartyMode file: " + filePath);
                return false;
            }

            try
            {
                pm.PartyMode = (IPartyMode)instance;
            }
            catch (Exception e)
            {
                CLog.Error("Error casting PartyMode file: " + filePath + "; " + e.Message);
                return false;
            }

            if (!CLanguage.LoadPartyLanguageFiles(pm.PartyMode.Id, Path.Combine(pathToPm, CSettings.FolderNamePartyModeLanguages)))
            {
                CLog.Error("Error loading language files for PartyMode: " + filePath);
                return false;
            }

            if (!CThemes.ReadThemesFromFolder(Path.Combine(pathToPm, CSettings.FolderNameThemes), pm.PartyMode.Id))
            {
                return false;
            }

            if (!CThemes.LoadPartymodeTheme(pm.PartyMode.Id))
            {
                return false;
            }

            foreach (var screenfile in pm.ScreenFiles)
            {
                var screen = _GetPartyScreenInstance(output, screenfile, pm.Info.Folder);

                if (screen != null)
                {
                    screen.AssignPartyMode(pm.PartyMode);
                    pm.PartyMode.AddScreen(screen, screenfile);
                }
                else
                {
                    return false;
                }
            }

            pm.PartyMode.LoadTheme();
            pm.Info.ExtInfo = pm.PartyMode;
            return true;
        }

        private static Assembly _LoadOrCompileFiles(string[] files, string partyModeName)
        {
            if (files == null || files.Length == 0)
            {
                return null;
            }

            var cacheFolder = Path.Combine(CSettings.DataFolder, CSettings.FolderNamePartyModeCache);
            var cacheFilePrefix = partyModeName + "_";
            var cachePath = Path.Combine(cacheFolder, cacheFilePrefix + _GetSourceHash(files) + ".dll");

            if (File.Exists(cachePath))
            {
                try
                {
                    using (CBenchmark.Time("Load cached PartyMode " + partyModeName))
                    {
                        return Assembly.LoadFrom(cachePath);
                    }
                }
                catch (Exception e)
                {
                    CLog.Error("Error loading cached PartyMode assembly " + cachePath + ": " + e.Message);
                }
            }

            using (CBenchmark.Time("Compile PartyMode " + partyModeName))
            {
                try
                {
                    Directory.CreateDirectory(cacheFolder);
                    foreach (var oldFile in Directory.GetFiles(cacheFolder, cacheFilePrefix + "*"))
                    {
                        File.Delete(oldFile);
                    }
                }
                catch (Exception e)
                {
                    CLog.Error("Error preparing PartyMode cache folder " + cacheFolder + ": " + e.Message);
                    return _CompileFiles(files, null);
                }

                return _CompileFiles(files, cachePath);
            }
        }

        private static string _GetSourceHash(string[] files)
        {
            var sortedFiles = files.OrderBy(f => Path.GetFileName(f), StringComparer.OrdinalIgnoreCase).ToArray();

            var key = _PartyModeSystemVersion + "|" + typeof(IPartyMode).Assembly.ManifestModule.ModuleVersionId;
#if DEBUG
            key += "|Debug";
#endif

            using (var sha = SHA256.Create())
            {
                var header = Encoding.UTF8.GetBytes(key + "|");
                sha.TransformBlock(header, 0, header.Length, null, 0);

                foreach (var file in sortedFiles)
                {
                    var name = Encoding.UTF8.GetBytes(Path.GetFileName(file) + "|");
                    sha.TransformBlock(name, 0, name.Length, null, 0);

                    var content = File.ReadAllBytes(file);
                    sha.TransformBlock(content, 0, content.Length, null, 0);
                }

                sha.TransformFinalBlock(new byte[0], 0, 0);
                return BitConverter.ToString(sha.Hash, 0, 16).Replace("-", "");
            }
        }

        private static Assembly _CompileFiles(string[] files, string outputPath)
        {
            SyntaxTree[] syntaxTrees;

            try
            {
                syntaxTrees = files.Select(f => CSharpSyntaxTree.ParseText(File.ReadAllText(f), path: f, encoding: Encoding.UTF8)).ToArray();
            }
            catch (Exception e)
            {
                CLog.Error("Error Compiling Source (" + CHelper.ListStrings(files) + "): " + e.Message);
                return null;
            }

            var assemblyName = outputPath == null ? "PartyMode_" + Guid.NewGuid().ToString("N") : Path.GetFileNameWithoutExtension(outputPath);
#if DEBUG
            var optimization = OptimizationLevel.Debug;
            var emitOptions = new EmitOptions(debugInformationFormat: DebugInformationFormat.Embedded);
#else
            var optimization = OptimizationLevel.Release;
            var emitOptions = new EmitOptions();
#endif
            var compilation = CSharpCompilation.Create(assemblyName, syntaxTrees, _GetCompilerReferences(),
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, optimizationLevel: optimization));

            using (var peStream = new MemoryStream())
            {
                EmitResult compileResult;

                try
                {
                    compileResult = compilation.Emit(peStream, options: emitOptions);
                }
                catch (Exception e)
                {
                    CLog.Error("Error Compiling Source (" + CHelper.ListStrings(files) + "): " + e.Message);
                    return null;
                }

                if (!compileResult.Success)
                {
                    foreach (var e in compileResult.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error))
                    {
                        var position = e.Location.GetLineSpan();
                        CLog.Error("Error Compiling Source (" + CHelper.ListStrings(files) + "): " + e.GetMessage() + " in '" + position.Path + "' (" +
                                   (position.StartLinePosition.Line + 1) + ")");
                    }

                    return null;
                }

                if (outputPath == null)
                {
                    return Assembly.Load(peStream.ToArray());
                }

                try
                {
                    File.WriteAllBytes(outputPath, peStream.ToArray());
                    return Assembly.LoadFrom(outputPath);
                }
                catch (Exception e)
                {
                    CLog.Error("Error loading compiled PartyMode assembly " + outputPath + ": " + e.Message);
                    return null;
                }
            }
        }

        private static IEnumerable<MetadataReference> _GetCompilerReferences()
        {
            var paths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var platformAssemblies = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string;
            if (platformAssemblies != null)
            {
                foreach (var path in platformAssemblies.Split(new[] { Path.PathSeparator }, StringSplitOptions.RemoveEmptyEntries))
                {
                    paths[Path.GetFileName(path)] = path;
                }
            }

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies().Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location)))
            {
                paths[Path.GetFileName(assembly.Location)] = assembly.Location;
            }

            paths[Path.GetFileName(typeof(IPartyMode).Assembly.Location)] = typeof(IPartyMode).Assembly.Location;

            return paths.Values.Where(_HasMetadata).Select(p => MetadataReference.CreateFromFile(p));
        }

        private static bool _HasMetadata(string path)
        {
            try
            {
                using (var stream = File.OpenRead(path))
                using (var reader = new PEReader(stream))
                {
                    return reader.HasMetadata;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static CMenuParty _GetPartyScreenInstance(Assembly assembly, string screenName, string partyModeName)
        {
            if (assembly == null)
            {
                return null;
            }

            var instance = assembly.CreateInstance(typeof(IPartyMode).Namespace + "." + partyModeName + "." + screenName);
            if (instance == null)
            {
                CLog.Error("Error creating Instance of PartyScreen: " + screenName);
                return null;
            }

            CMenuParty screen;
            try
            {
                screen = (CMenuParty)instance;
            }
            catch (Exception e)
            {
                CLog.Error("Error casting PartyScreen: " + screenName + "; " + e.Message);
                return null;
            }

            return screen;
        }
        #endregion private stuff
    }
}
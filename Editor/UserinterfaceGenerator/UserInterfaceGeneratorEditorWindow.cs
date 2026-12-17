using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using VCustomComponents.Runtime;
using Object = UnityEngine.Object;
using Path = System.IO.Path;

namespace UserInterfaceGenerator.Editor
{
    public class UserInterfaceGeneratorEditorWindow : EditorWindow
    {
        private const string PendingLogKey = "UIGenerator_PendingLog";
        private const string GenerateFilesText = "Generate files";
        private const string GenerateFileText = "Generate file";
        
        private const string MultipleFilesSourceFolder = "Assets";
        
        private const string AnalyzerName = ".UserInterfaceGenerator";
        private const string ExtensionForAnalyzer = ".additionalfile";

        [SerializeField]
        private VisualTreeAsset VisualTreeAsset;

        private UserInterfaceGeneratorElements _elements;
        private UserInterfaceGeneratorSingleton _singleton;

        [MenuItem("Tools/UI Generator")]
        public static void ShowExample()
        {
            var wnd = GetWindow<UserInterfaceGeneratorEditorWindow>();
            wnd.titleContent = new GUIContent("UI Generator");
        }

        public void CreateGUI()
        {
            var uxmlRoot = VisualTreeAsset.Instantiate();
            _elements = new UserInterfaceGeneratorElements(uxmlRoot, VisualTreeAsset);
            rootVisualElement.Add(uxmlRoot);

            _singleton = UserInterfaceGeneratorSingleton.instance;

            _elements.GeneratedFilesFolderObjectField.value = AssetDatabase.LoadAssetAtPath<DefaultAsset>(_singleton.generatedFilesFolderPath);

            _elements.GenerationTypeRadioButtonGroup.value = _singleton.generationType;

            _elements.FileToGenerateObjectField.value = _singleton.fileToGenerate;

            HandleGenerationType();
            HandleButtonEnabled();

            _elements.GeneratedFilesFolderObjectField.RegisterCallback<ChangeEvent<Object>>(OnGeneratedFilesFolderChanged);
            _elements.GenerationTypeRadioButtonGroup.RegisterCallback<ChangeEvent<int>>(OnGenerationTypeChanged);
            _elements.FileToGenerateObjectField.RegisterCallback<ChangeEvent<Object>>(OnFileToGenerateChanged);
            _elements.GenerateButton.clicked += GenerateButtonClicked;
        }

        private void HandleButtonEnabled()
        {
            var hasFolderSelected = _elements.GeneratedFilesFolderObjectField.value as DefaultAsset != null;
            var hasUxmlSelected = _elements.FileToGenerateObjectField.value != null;

            _elements.GenerateButton.SetEnabled(
                    hasFolderSelected &&
                    (hasUxmlSelected && _elements.GenerationTypeRadioButtonGroup.value == 1 || _elements.GenerationTypeRadioButtonGroup.value == 0));
        }

        private void HandleGenerationType()
        {
            if (_singleton.generationType == 1)
            {
                _elements.FileToGenerateObjectField.SetDisplay(true);
                _elements.GenerateButton.text = GenerateFileText;
            }
            else
            {
                _elements.FileToGenerateObjectField.SetDisplay(false);
                _elements.GenerateButton.text = GenerateFilesText;
            }
        }

        private void GenerateFiles()
        {
            var modifiedPaths = new List<string>();
            var hasChanges = false;

            try
            {
                AssetDatabase.StartAssetEditing();

                switch (_singleton.generationType)
                {
                    // Multiple Uxml files
                    case 0:
                    {
                        var uxmlGuids = AssetDatabase.FindAssets("t:VisualTreeAsset", new[] { MultipleFilesSourceFolder });
                        var expectedFileNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                        foreach (var guid in uxmlGuids)
                        {
                            var sourcePath = AssetDatabase.GUIDToAssetPath(guid);
                            var outputPath = GetOutputAssetPath(sourcePath);
                            expectedFileNames.Add(Path.GetFileName(outputPath));

                            if (SyncAdditionalFile(sourcePath, outputPath))
                            {
                                modifiedPaths.Add(outputPath);
                                hasChanges = true;
                            }
                        }

                        if (Directory.Exists(_singleton.generatedFilesFolderPath))
                        {
                            foreach (var existingFile in Directory.EnumerateFiles(_singleton.generatedFilesFolderPath, $"*{ExtensionForAnalyzer}"))
                            {
                                var existingFileName = Path.GetFileName(existingFile);
                                if (!expectedFileNames.Contains(existingFileName))
                                {
                                    AssetDatabase.DeleteAsset($"{_singleton.generatedFilesFolderPath}/{existingFileName}");
                                    hasChanges = true;
                                }
                            }
                        }

                        break;
                    }
                    // One Uxml file
                    case 1:
                    {
                        if (_singleton.fileToGenerate == null)
                            break;

                        var sourcePath = AssetDatabase.GetAssetPath(_singleton.fileToGenerate);
                        var outputPath = GetOutputAssetPath(sourcePath);

                        if (SyncAdditionalFile(sourcePath, outputPath))
                        {
                            modifiedPaths.Add(outputPath);
                            hasChanges = true;
                        }

                        break;
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();

                if (hasChanges)
                {
                    SessionState.SetBool(PendingLogKey, true);

                    foreach (var path in modifiedPaths)
                    {
                        AssetDatabase.ImportAsset(path);
                    }
                }
            }
        }

        private string GetOutputAssetPath(string originalPath)
        {
            var fileName = Path.GetFileNameWithoutExtension(originalPath);
            var newFileName = fileName + AnalyzerName + ExtensionForAnalyzer;
            return $"{_singleton.generatedFilesFolderPath}/{newFileName}".Replace('\\', '/');
        }

        private static bool SyncAdditionalFile(string sourcePath, string outputPath)
        {
            if (File.Exists(outputPath))
            {
                var sourceInfo = new FileInfo(sourcePath);
                var outputInfo = new FileInfo(outputPath);

                if (sourceInfo.Length == outputInfo.Length && File.ReadAllBytes(sourcePath).AsSpan().SequenceEqual(File.ReadAllBytes(outputPath)))
                {
                    return false;
                }
            }

            File.Copy(sourcePath, outputPath, overwrite: true);

            return true;
        }

        private void OnFileToGenerateChanged(ChangeEvent<Object> evt)
        {
            if (evt.newValue == null)
            {
                Debug.LogWarning("You must select a UXML in: File to generate");
            }

            _singleton.fileToGenerate = (VisualTreeAsset)evt.newValue;
            HandleButtonEnabled();
            _singleton.Save();
        }

        private void OnGeneratedFilesFolderChanged(ChangeEvent<Object> evt)
        {
            HandleButtonEnabled();

            var defaultAsset = evt.newValue as DefaultAsset;
            if (!defaultAsset)
            {
                Debug.LogWarning("You must select a folder in: Generated files folder. This value has not been saved");
                return;
            }

            _singleton.generatedFilesFolderPath = AssetDatabase.GetAssetPath(defaultAsset);
            _singleton.Save();
        }

        private void OnGenerationTypeChanged(ChangeEvent<int> evt)
        {
            _singleton.generationType = evt.newValue;

            HandleGenerationType();
            HandleButtonEnabled();
            _singleton.Save();
        }

        private void GenerateButtonClicked()
        {
            GenerateFiles();
        }
        
        [InitializeOnLoadMethod]
        private static void OnPostAssemblyReload()
        {
            if (!SessionState.GetBool(PendingLogKey, true)) 
                return;
            
            SessionState.SetBool(PendingLogKey, false);
            Debug.Log("Elements classes have been generated.");
        }
    }
}
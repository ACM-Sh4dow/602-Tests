using System;
using System.IO;
using UnityEngine;

public static class ScriptLogger
{
    private static readonly string BackupLocation = "Assets/Logs";

    public static void CreateLog(string[] scriptsToCopy)
    {
        string timestamp = DateTime.Now.ToString(
            "yyyy-MM-dd_HH-mm-ss"
        );

        string projectRoot = Directory.GetCurrentDirectory();

        string logFolder = Path.Combine(
            projectRoot,
            BackupLocation,
            timestamp
        );

        Directory.CreateDirectory(logFolder);

        int copiedCount = 0;

        foreach (string scriptPath in scriptsToCopy)
        {
            string sourcePath = Path.Combine(
                projectRoot,
                scriptPath
            );

            if (!File.Exists(sourcePath))
            {
                Debug.LogWarning(
                    $"Log: Script not found: {scriptPath}"
                );

                continue;
            }

            string fileName = Path.GetFileNameWithoutExtension(scriptPath) + ".txt";
            
            string destinationPath = Path.Combine(
                logFolder,
                fileName
            );

            string destinationDirectory =
                Path.GetDirectoryName(destinationPath);

            Directory.CreateDirectory(destinationDirectory);

            File.Copy(
                sourcePath,
                destinationPath,
                true
            );

            copiedCount++;
        }
        
        string metadataPath = Path.Combine(
            logFolder,
            "LogInfo.txt"
        );

        File.WriteAllText(
            metadataPath,
            "Script Logger\n" +
            "Date: " + DateTime.Now + "\n" +
            "Scripts Copied: " + copiedCount + "\n"
        );

        Debug.Log(
            $"Code log created: {logFolder}\n" +
            $"Scripts copied: {copiedCount}"
        );
    }
}

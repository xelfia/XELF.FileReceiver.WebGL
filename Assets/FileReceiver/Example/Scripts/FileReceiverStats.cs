using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

/**
 * Shows info of files that have been dragged to the canvas.
 */
public class FileReceiverStats : MonoBehaviour {
    [Serializable]
    public class FilesData {
        public List<FileData> files;
        public int count;
    }

    [Serializable]
    public class FileData {
        public string path;
        public string url;
        public string name;
        public long size;
        public string type;
        public long lastModified;
    }

    public TMPro.TextMeshProUGUI Url;
    public TMPro.TextMeshProUGUI Size;
    public TMPro.TextMeshProUGUI Error;

    /**
     * Method called from JavaScript to handle dropped file data.
     * See index.html of WebGLTemplate
     */
    public void FilesSelected(string jsonData) {
        FilesData filesData = null;
        try {
            filesData = JsonUtility.FromJson<FilesData>(jsonData);
        } catch (Exception e) {
            Error.text = $"JSON Parse Error: {e.Message}";
            Debug.LogException(e);
        }

        try {
            Debug.Log($"Received {filesData.count} file(s)");
            if (filesData.count <= 0) {
                return;
            }

            // Display summary
            long totalSize = 0;
            foreach (var file in filesData.files) {
                Debug.Log(
                    $"  - path: '{file.path}', type: {file.type}, size: {FormatBytes(file.size)}, last modified: {file.lastModified}, url: {file.url}");
                totalSize += file.size;
            }

            Url.text = filesData.count == 1 ? filesData.files[0].url : $"Total files: {filesData.count}";
            Size.text = $"Total file size: {FormatBytes(totalSize)}";
            Error.text = "Success";

            StartCoroutine(LoadFile(filesData.files[0]));
        } catch (Exception e) {
            Error.text = $"Error processing files: {e.Message}";
            Debug.LogException(e);
        }
    }

    private void ProcessFileByType(FileData fileData, byte[] data) {
        string type = fileData.type.ToLower();

        if (type.StartsWith("image/")) {
            Debug.Log($"Processing image: {fileData.name}");
        } else if (type.StartsWith("audio/")) {
            Debug.Log($"Processing audio: {fileData.name}");
        } else if (type.StartsWith("video/")) {
            Debug.Log($"Processing video: {fileData.name}");
        } else if (type.StartsWith("text/") || fileData.name.EndsWith(".txt")) {
            Debug.Log($"Processing text: {fileData.name}");
            string textContent = System.Text.Encoding.UTF8.GetString(data);
            Debug.Log($"Loaded text content: {textContent}");
        } else {
            Debug.Log($"Processing other file type: {fileData.name}");
        }
    }

    private IEnumerator LoadFile(FileData fileData) {
        using UnityWebRequest www = UnityWebRequest.Get(fileData.url);
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success) {
            Debug.Log($"Successfully loaded: {fileData.path} ({www.downloadHandler.data.Length} bytes)");
            ProcessFileByType(fileData, www.downloadHandler.data);
        } else {
            Debug.LogError($"Failed to load {fileData.path}: {www.error}");
        }
    }

    private string FormatBytes(long bytes) {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1) {
            order++;
            len = len / 1024;
        }

        return $"{len:0.##} {sizes[order]}";
    }
}

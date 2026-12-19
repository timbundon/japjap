using App.Data;

namespace App.Services;

public class UploadsService {
    public string DefaultPath = "Uploads";
    public UploadsService() {
        if (!Directory.Exists(DefaultPath)) {
            Directory.CreateDirectory(DefaultPath);
        }
    }
    public async Task<string> UploadFile(byte[] content) {
        string file_id = Guid.NewGuid().ToString();
        string path = Path.Combine(DefaultPath, file_id);
        await File.WriteAllBytesAsync(path, content);
        return file_id;
    }
    public async Task<byte[]> GetFile(string id) {
        string final_path = Path.Combine(DefaultPath, id);
        byte[] content = await File.ReadAllBytesAsync(final_path);
        return content;
    }
    public string GetFilePath(string id) {
        string final_path = Path.Combine(DefaultPath, id);
        return Path.GetFullPath(final_path);
    }
    public void DeleteFile(string id) {
        string final_path = Path.Combine(DefaultPath, id);
        File.Delete(final_path);
    }
}
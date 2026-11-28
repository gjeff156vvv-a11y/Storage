
namespace StorageLib
{
    public class StorageFile
    {
        public string FileName{get;private set;}

        StorageFile(string name)
        {
            FileName = name;
        }

        public void SaveAll(string fileContent)
        {
            StorageLib.Storage.SaveAll(fileContent,FileName);
        }

        public string? ReadAll()
        {
            return StorageLib.Storage.ReadAll(FileName);
        }
    }
}

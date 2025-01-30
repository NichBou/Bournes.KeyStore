namespace Bournes.KeyStore.Games;

public class RequirementsDto
{
    public string OS { get; set; }
    public string Processor { get; set; }
    public int MemoryInGB { get; set; }
    public string Graphics { get; set; }
    public string DirectX { get; set; }
    public string Network { get; set; }
    public int StorageInGB { get; set; }
    public string SoundCard { get; set; }
    public bool VRSupport {get;set;}
    public string AdditionalNotes { get; set; }
}
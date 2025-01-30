using System.Collections.Generic;
using Volo.Abp.Domain.Values;

namespace Bournes.KeyStore.Games;

public class Requirements : ValueObject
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

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return OS;
        yield return Processor;
        yield return MemoryInGB;
        yield return Graphics;
        yield return DirectX;
        yield return Network;
        yield return StorageInGB;
        yield return SoundCard;
        yield return VRSupport;
        yield return AdditionalNotes;
    }
}
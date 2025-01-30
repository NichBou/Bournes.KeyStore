using Bournes.KeyStore.Localization;
using Volo.Abp.AspNetCore.Components;

namespace Bournes.KeyStore.Blazor;

public abstract class KeyStoreComponentBase : AbpComponentBase
{
    protected KeyStoreComponentBase()
    {
        LocalizationResource = typeof(KeyStoreResource);
    }
}

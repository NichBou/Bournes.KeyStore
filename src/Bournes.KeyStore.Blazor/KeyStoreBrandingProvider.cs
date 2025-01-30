using Microsoft.Extensions.Localization;
using Bournes.KeyStore.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace Bournes.KeyStore.Blazor;

[Dependency(ReplaceServices = true)]
public class KeyStoreBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<KeyStoreResource> _localizer;

    public KeyStoreBrandingProvider(IStringLocalizer<KeyStoreResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}

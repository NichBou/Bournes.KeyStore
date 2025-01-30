using Bournes.KeyStore.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Bournes.KeyStore.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class KeyStoreController : AbpControllerBase
{
    protected KeyStoreController()
    {
        LocalizationResource = typeof(KeyStoreResource);
    }
}

using Bournes.KeyStore.Localization;
using Volo.Abp.Application.Services;

namespace Bournes.KeyStore;

/* Inherit your application services from this class.
 */
public abstract class KeyStoreAppService : ApplicationService
{
    protected KeyStoreAppService()
    {
        LocalizationResource = typeof(KeyStoreResource);
    }
}

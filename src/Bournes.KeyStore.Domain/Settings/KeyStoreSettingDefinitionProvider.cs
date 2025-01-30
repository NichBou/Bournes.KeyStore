using Volo.Abp.Settings;

namespace Bournes.KeyStore.Settings;

public class KeyStoreSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(KeyStoreSettings.MySetting1));
    }
}

using Bournes.KeyStore.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Bournes.KeyStore.Permissions;

public class KeyStorePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(KeyStorePermissions.GroupName);

        //Define your own permissions here. Example:
        //myGroup.AddPermission(KeyStorePermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<KeyStoreResource>(name);
    }
}

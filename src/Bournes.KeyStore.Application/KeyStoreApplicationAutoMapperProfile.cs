using AutoMapper;
using Bournes.KeyStore.Games;

namespace Bournes.KeyStore;

public class KeyStoreApplicationAutoMapperProfile : Profile
{
    public KeyStoreApplicationAutoMapperProfile()
    {
        CreateMap<Game, GameDto>();
        CreateMap<Requirements, RequirementsDto>();
    }
}

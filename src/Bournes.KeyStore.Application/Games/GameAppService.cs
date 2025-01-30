using System;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Bournes.KeyStore.Games;

public class GameAppService(IRepository<Game, Guid> repository)
    : CrudAppService<Game, GameDto, Guid>(repository), IGameAppService;
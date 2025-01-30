using System;
using Volo.Abp.Application.Services;

namespace Bournes.KeyStore.Games;

public interface IGameAppService : ICrudAppService<GameDto, Guid>;
using System;
using Volo.Abp.Domain.Repositories;

namespace Bournes.KeyStore.Games;

public interface IGameRepository : IRepository<Game, Guid>;
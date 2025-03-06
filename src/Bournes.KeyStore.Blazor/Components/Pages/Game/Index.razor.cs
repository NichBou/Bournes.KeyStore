using System;
using System.Threading.Tasks;
using Bournes.KeyStore.Games;
using Microsoft.AspNetCore.Components;

namespace Bournes.KeyStore.Blazor.Components.Pages.Game;

public partial class Index : ComponentBase
{
    [Parameter] public Guid GameId { get; set; }
    [Inject] private IGameAppService _gameAppService { get; set; }

    private GameDto _game = new();

    protected override async Task OnInitializedAsync()
    {
        _game = await _gameAppService.GetAsync(GameId);
    }
}
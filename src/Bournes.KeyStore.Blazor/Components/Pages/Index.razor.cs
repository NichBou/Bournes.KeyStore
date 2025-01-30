using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Bournes.KeyStore.Games;
using Microsoft.AspNetCore.Components;
using Radzen;
using Volo.Abp.Application.Dtos;

namespace Bournes.KeyStore.Blazor.Components.Pages;

public partial class Index
{
    [Inject]
    private IGameAppService _gameAppService { get; set; }
    [Inject]
    private NavigationManager _navigationManager { get; set; }
    
    private Variant _cardVarient = Variant.Flat;
    private IReadOnlyList<GameDto> _games = [];

    protected override async Task OnInitializedAsync()
    {
        _games = (await _gameAppService.GetListAsync(new PagedAndSortedResultRequestDto())).Items;
    }

    private void NavigateToGame(Guid gameId)
    {
        _navigationManager.NavigateTo($"/Game/{gameId.ToString()}");
    }
}

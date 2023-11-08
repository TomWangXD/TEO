using Microsoft.AspNetCore.Components;

namespace TEO.Models.Extensions;

public static class NavigationManagerExtensions
{

    /// <summary>
    /// Navigates the user to the form for the given TEO
    /// </summary>
    public static void NavigateToForm(this NavigationManager nav, TEOFormExtended teoFormExtended) => nav.NavigateTo($"Form/{teoFormExtended.Gkey}");
}
// SPDX-FileCopyrightText: 2026 sleepyyapril
//
// SPDX-License-Identifier: AGPL-3.0-or-later

using System.Net.Http;
using System.Threading.Tasks;
using Content.Server._DEN.Redial;
using Content.Server.ServerUpdates;
using Robust.Server.ServerStatus;

// ReSharper disable once CheckNamespace
namespace Content.Server.Administration;


public sealed partial class ServerApi
{
    [Dependency] private readonly RedialManager _redialManager = null!;
    [Dependency] private readonly ServerUpdateManager _updateManager = null!;

    public void InitializeDen()
    {
        RegisterHandler(HttpMethod.Post, "/admin/actions/setredial", ActionSetRedial);
        RegisterHandler(HttpMethod.Post, "/admin/actions/softrestart", ActionSoftRestart);
    }

    /// <summary>
    /// Tells the server to either send a message to connected clients or attempt to redial them
    /// to the specified server.
    /// </summary>
    private async Task ActionSetRedial(IStatusHandlerContext context)
    {
        var body = await ReadJson<ActionSetRedialBody>(context);

        if (body == null)
        {
            await RespondBadRequest(context, "Body not provided");
            return;
        }

        await RunOnMainThread(() =>
        {
            var redialSystem = _entityManager.System<RedialSystem>();

            if (string.IsNullOrEmpty(body.Address) || string.IsNullOrEmpty(body.Message))
            {
                _redialManager.ClearSavedRedial();
                return;
            }

            redialSystem.SetSavedRedial(body.Address, body.Message);
        });

        await RespondOk(context);
    }

    private async Task ActionSoftRestart(IStatusHandlerContext context)
    {
        var body = await ReadJson<ActionSoftRestartBody>(context);

        if (body == null)
        {
            await RespondBadRequest(context, "Body not provided");
            return;
        }

        _updateManager.SoftRestart(body.Message);
        await RespondOk(context);
    }
}

internal sealed partial class ActionSetRedialBody
{
    public required string Address { get; init; }
    public required string Message { get; init; }
}

internal sealed partial class ActionSoftRestartBody
{
    public required string Message { get; init; }
}

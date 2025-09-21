// SPDX-FileCopyrightText: 2023 Debug
// SPDX-FileCopyrightText: 2023 DrSmugleaf
// SPDX-FileCopyrightText: 2023 metalgearsloth
// SPDX-FileCopyrightText: 2024 Leon Friedrich
// SPDX-FileCopyrightText: 2024 MilenVolf
// SPDX-FileCopyrightText: 2024 VMSolidus
// SPDX-FileCopyrightText: 2025 Falcon
// SPDX-FileCopyrightText: 2025 sleepyyapril
//
// SPDX-License-Identifier: AGPL-3.0-or-later AND MIT

#nullable enable
using System.Collections.Generic;
using System.Linq;
using Content.Server.Preferences.Managers;
using Content.Shared.Preferences;
using Content.Shared.Roles;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Pair;

// Contains misc helper functions to make writing tests easier.
public sealed partial class TestPair
{
    public Task<TestMapData> CreateTestMap(bool initialized = true)
        => CreateTestMap(initialized, "Plating");

    /// <summary>
    /// Set a user's antag preferences. Modified preferences are automatically reset at the end of the test.
    /// </summary>
    public async Task SetAntagPreference(ProtoId<AntagPrototype> id, bool value, NetUserId? user = null)
    {
        user ??= Client.User!.Value;
        if (user is not {} userId)
            return;

        var prefMan = Server.ResolveDependency<IServerPreferencesManager>();

        var prefs = prefMan.GetPreferences(Client.User!.Value);
        // what even is the point of ICharacterProfile if we always cast it to HumanoidCharacterProfile to make it usable?
        var profile = (HumanoidCharacterProfile) prefs.SelectedCharacter;

        Assert.That(profile.AntagPreferences.Any(preference => preference == id), Is.EqualTo(!value));
        var newProfile = profile.WithAntagPreference(id, value);

        await Server.WaitPost(() =>
        {
            prefMan.SetProfile(Client.User.Value, prefs.SelectedCharacterIndex, newProfile).Wait();
        });

        // And why the fuck does it always create a new preference and profile object instead of just reusing them?
        var newPrefs = prefMan.GetPreferences(Client.User.Value);
        var newProf = (HumanoidCharacterProfile) newPrefs.SelectedCharacter;
        Assert.That(newProf.AntagPreferences.Any(preference => preference == id), Is.EqualTo(value));
    }
}

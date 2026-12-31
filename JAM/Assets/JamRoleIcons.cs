using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace JAM.Assets;

public static class JamRoleIcons
{
    // THIS FILE SHOULD ONLY HOLD ROLE ICONS

    private const string ShortPath = "JAM.Resources.RoleIcons";

    // K2 Roles
    public static LoadableAsset<Sprite> Mimic { get; } = new LoadableResourceAsset($"{ShortPath}.Mimic.png", typeof(JamRoleIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Zombie { get; } = new LoadableResourceAsset($"{ShortPath}.Zombie.png", typeof(JamRoleIcons).Assembly, 200);
    public static LoadableAsset<Sprite> ZombieLeader { get; } = new LoadableResourceAsset($"{ShortPath}.ZombieLeader.png", typeof(JamRoleIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Forbearing { get; } = new LoadableResourceAsset($"{ShortPath}.Forbearing.png", typeof(JamRoleIcons).Assembly, 200);
    public static LoadableAsset<Sprite> JackOfAll { get; } = new LoadableResourceAsset($"{ShortPath}.JackOfAll.png", typeof(JamRoleIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Deceiver { get; } = new LoadableResourceAsset($"{ShortPath}.Deceiver.png", typeof(JamRoleIcons).Assembly, 200);
    public static LoadableAsset<Sprite> BountyHunter { get; } = new LoadableResourceAsset($"{ShortPath}.BountyHunter.png", typeof(JamRoleIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Gossip { get; } = new LoadableResourceAsset($"{ShortPath}.Gossip.png", typeof(JamRoleIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Scrubber { get; } = new LoadableResourceAsset($"{ShortPath}.Scrubber.png", typeof(JamRoleIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Professor { get; } = new LoadableResourceAsset($"{ShortPath}.Educator.png", typeof(JamRoleIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Snoop { get; } = new LoadableResourceAsset($"{ShortPath}.Snoop.png", typeof(JamRoleIcons).Assembly, 200);
    // Nulls Roles
    public static LoadableAsset<Sprite> Micromanager { get; } = new LoadableResourceAsset($"{ShortPath}.Micromanager.png", typeof(JamRoleIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Workaholic { get; } = new LoadableResourceAsset($"{ShortPath}.Workaholic.png", typeof(JamRoleIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Mortician { get; } = new LoadableResourceAsset($"{ShortPath}.Mortician.png", typeof(JamRoleIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Camouflager { get; } = new LoadableResourceAsset($"{ShortPath}.Camouflager.png", typeof(JamRoleIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Projector { get; } = new LoadableResourceAsset($"{ShortPath}.Projector.png", typeof(JamRoleIcons).Assembly, 200);
}

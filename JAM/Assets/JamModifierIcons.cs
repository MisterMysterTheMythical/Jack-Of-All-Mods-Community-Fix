using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace JAM.Assets;

public static class JamModifierIcons
{
    private const string ShortPath = "JAM.Resources.ModifierIcons";

    // K2 Modifiers
    public static LoadableAsset<Sprite> Blind { get; } = new LoadableResourceAsset($"{ShortPath}.Blind.png", typeof(JamModifierIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Rivalry { get; } = new LoadableResourceAsset($"{ShortPath}.Rivalry.png", typeof(JamModifierIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Unstable { get; } = new LoadableResourceAsset($"{ShortPath}.Unstable.png", typeof(JamModifierIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Ventable { get; } = new LoadableResourceAsset($"{ShortPath}.Ventable.png", typeof(JamModifierIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Concealed { get; } = new LoadableResourceAsset($"{ShortPath}.Concealed.png", typeof(JamModifierIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Hyperfocus { get; } = new LoadableResourceAsset($"{ShortPath}.Hyperfocus.png", typeof(JamModifierIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Foolish { get; } = new LoadableResourceAsset($"{ShortPath}.Foolish.png", typeof(JamModifierIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Mason { get; } = new LoadableResourceAsset($"{ShortPath}.Mason.png", typeof(JamModifierIcons).Assembly, 200);

    // Nulls Modifiers
    public static LoadableAsset<Sprite> Battery { get; } = new LoadableResourceAsset($"{ShortPath}.Battery.png", typeof(JamModifierIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Exposed { get; } = new LoadableResourceAsset($"{ShortPath}.Exposed.png", typeof(JamModifierIcons).Assembly, 200);
    public static LoadableAsset<Sprite> Shackled { get; } = new LoadableResourceAsset($"{ShortPath}.Shackled.png", typeof(JamModifierIcons).Assembly, 200);
}

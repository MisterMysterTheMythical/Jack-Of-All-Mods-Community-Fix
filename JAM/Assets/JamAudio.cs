using AmongUs.GameOptions;
using MiraAPI.Roles;
using MiraAPI.Utilities.Assets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace JAM.Assets;

public static class JamAudio
{
    private const string ShortPath = "JAM.Resources.Audio";

    public static LoadableAsset<AudioClip> JackOfAllIntro { get; } = new LoadableAudioResourceAsset($"{ShortPath}.JackOfAllIntro.wav", typeof(JamAudio).Assembly);
    public static LoadableAsset<AudioClip> ForbearingIntro { get; } = new LoadableAudioResourceAsset($"{ShortPath}.ForbearingIntro.wav", typeof(JamAudio).Assembly);
}

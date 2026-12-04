using Timberborn.ModManagerScene;
using UnityEngine;

namespace HysteresisMod {
  internal class HysteresisModStarter : IModStarter {

    public void StartMod(IModEnvironment modEnvironment) {
      Debug.Log("[HysteresisMod] Loaded from " + modEnvironment.ModPath);
    }

  }
}

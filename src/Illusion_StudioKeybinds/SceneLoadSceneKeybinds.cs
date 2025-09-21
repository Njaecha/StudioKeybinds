using HarmonyLib;
using Studio;
using UnityEngine;

namespace StudioKeybinds
{
    public class SceneLoadSceneKeybinds : MonoBehaviour
    {
        private SceneLoadScene _sceneLoadScene;

        public void Awake()
        {
            _sceneLoadScene = GetComponent<SceneLoadScene>();
        }

        public void Update()
        {
            if (StudioKeybinds.LPNextPage.Value.IsDown())
            {
                var page = SceneLoadScene.page;
                _sceneLoadScene.SetPage(page + 1);
            }

            if (StudioKeybinds.LPPreviousPage.Value.IsDown())
            {
                var page = SceneLoadScene.page;
                _sceneLoadScene.SetPage(page - 1);
            }
        }
    }

    public static class SceneLoadSceneHook
    {
        [HarmonyPatch(typeof(SceneLoadScene), nameof(SceneLoadScene.Awake))]
        [HarmonyPostfix]
        public static void OnSceneLoadSceneCreated(ref SceneLoadScene __instance)
        {
            __instance.gameObject.AddComponent<SceneLoadSceneKeybinds>();
        }
    }
}
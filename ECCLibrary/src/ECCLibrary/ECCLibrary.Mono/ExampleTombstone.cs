using UnityEngine;

namespace ECCLibrary.Mono
{
    /// <summary>
    /// Attached to the placeholder prefabs registered while example content is switched off.
    /// Saves made with the examples on still contain those creatures; this component lets the
    /// entity deserialize normally (so the game does not log "prefab not found" every time the
    /// cell loads), then removes it from the world so the next save no longer contains it.
    /// </summary>
    public class ExampleTombstone : MonoBehaviour
    {
        private void Start()
        {
            // LargeWorldEntity.Start registers the entity with the cell manager on the same frame;
            // wait one frame so it has been registered before we undo it.
            StartCoroutine(RemoveNextFrame());
        }

        private System.Collections.IEnumerator RemoveNextFrame()
        {
            yield return null;

            LargeWorldEntity entity = GetComponent<LargeWorldEntity>();
            LargeWorldStreamer streamer = LargeWorldStreamer.main;
            if (entity != null && streamer != null && streamer.cellManager != null)
            {
                streamer.cellManager.UnregisterEntity(entity);
            }

            PrefabIdentifier id = GetComponent<PrefabIdentifier>();
            ECCPlugin.logger.LogInfo($"Removed stale example creature '{(id != null ? id.ClassId : name)}' from this save.");
            Destroy(gameObject);
        }
    }
}

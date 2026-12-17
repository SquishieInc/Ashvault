using UnityEngine;

namespace Ashvault
{
    // Owns only a mesh generated for this hierarchy, never an imported asset or
    // primitive shared mesh. MeshFilter/MeshCollider do not own their sharedMesh.
    public sealed class OwnedRuntimeMesh : MonoBehaviour
    {
        private Mesh owned;
        internal void Own(Mesh mesh) => owned = mesh;
        private void OnDestroy()
        {
            if (owned != null) Destroy(owned);
            owned = null;
        }
    }
}

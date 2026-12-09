using UnityEngine;

namespace UNANIMATED.Utils
{
    public static class TransformUtils
    {
        public static void DestroyChildren(this Transform transform)
        {
            while (transform.childCount > 0)
            {
                Object.DestroyImmediate(transform.GetChild(0).gameObject);
            }
        }
    }
}
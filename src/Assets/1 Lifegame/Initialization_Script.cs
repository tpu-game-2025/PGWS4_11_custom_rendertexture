using UnityEngine;

public class Initialization_Script : MonoBehaviour
{
    [SerializeField] CustomRenderTexture tex = default!;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tex.Initialize();
    }
}

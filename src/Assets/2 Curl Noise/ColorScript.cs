using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class ColorScript : MonoBehaviour
{
    [SerializeField] CustomRenderTexture texField = default!;
    [SerializeField] CustomRenderTexture texColor = default!;
    [SerializeField] Material matField = default!;
    float intensity = 0f;
    const float epsilon = 0.0001f;

    private void Start()
    {
        texField.Initialize();
        texColor.Initialize();
    }

    private void Update()
    {
        matField.SetFloat("_Intensity", intensity);
        intensity = 0f;
    }

    public void OnDrag(BaseEventData e)
    {
        RectTransform rt = transform as RectTransform;
        Vector2 lp;
        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rt, 
            (e as PointerEventData).position, 
            null, out lp))
        {
            Vector2 cood = lp / rt.rect.size + rt.pivot;
            matField.SetVector("_Position", new Vector4(cood.x, cood.y, 0, 0));
            intensity = epsilon;
        }
    }
}

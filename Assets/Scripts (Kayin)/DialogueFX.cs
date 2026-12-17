using UnityEngine;
using TMPro;

public class DialogueFX : MonoBehaviour
{
    //SETUP
    private TMP_Text textMesh;
    private TMP_TextInfo textInfo;
    private Vector3[][] originalVertices;

    private Dialogue txt;
    private bool setup = false;

    //FX
    private float waveSpd = 3f;
    private float waveH = 2f;
    private Color32 charCol;

    void Awake()
    {
        textMesh = GetComponent<TMP_Text>();
        txt = GetComponentInParent<Dialogue>();

        Init();
    }

    void LateUpdate()
    {
        var t = Dialogue.instance;
        if (setup) { Init(); }
        if (!txt || t.text.Count == 0) { return; }

        textMesh.ForceMeshUpdate();
        textInfo = textMesh.textInfo;

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];
            if (!charInfo.isVisible) continue;

            int meshIndex = charInfo.materialReferenceIndex;
            int vertexIndex = charInfo.vertexIndex;

            float waveOffset = Mathf.Sin(Time.time * waveSpd + i) * waveH;
            Vector3 offset = new Vector3(0, waveOffset, 0);
            Vector3 offsetShake = new Vector3(Random.Range(-1, 1), Random.Range(-1, 1), 0);

            Vector3[] vertices = textInfo.meshInfo[meshIndex].vertices;
            Color32[] colors = textInfo.meshInfo[meshIndex].colors32;

            Color32 col = t.chars[i].color;
            bool shake = t.chars[i].shake;
            bool wave = t.chars[i].wave;
            for (int j = 0; j < 4; j++)
            {
                colors[(vertexIndex + j)] = txt.curChar >= i ? col : new Color32(255, 255, 255, 0);
                vertices[(vertexIndex + j)] += txt.curChar >= i ? (offset * (shake ? 1 : 0)) + (offsetShake * (wave ? 1 : 0)) : new Vector3(0, 0, 0);
            }
        }
        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            textInfo.meshInfo[i].mesh.vertices = textInfo.meshInfo[i].vertices;
            textInfo.meshInfo[i].mesh.colors32 = textInfo.meshInfo[i].colors32;
            textMesh.UpdateGeometry(textInfo.meshInfo[i].mesh, i);
        }
    }

    void Init()
    {
        textMesh.ForceMeshUpdate();
        textInfo = textMesh.textInfo;
        originalVertices = new Vector3[textInfo.meshInfo.Length][];

        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            originalVertices[i] = textInfo.meshInfo[i].vertices.Clone() as Vector3[];
        }
        setup = false;
    }
}
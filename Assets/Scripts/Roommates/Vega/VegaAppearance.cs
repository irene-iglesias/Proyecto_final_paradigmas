using Sunbox.Avatars;
using UnityEngine;

[DefaultExecutionOrder(100)]
public class VegaAppearance : MonoBehaviour
{
    [SerializeField] private Texture2D greenEyes;
    [SerializeField] private Texture2D dressFabric;
    [SerializeField] private Mesh dressMesh;
    private Material dressMaterial;

    private void Start()
    {
        var avatar = GetComponent<AvatarCustomization>();
        var body = avatar.FemaleBodyGEO;
        var materials = body.sharedMaterials;
        var lit = avatar.AvatarReferences.EyeMaterials[0];
        materials[Constants.EYE_MATERIAL_SLOT] = lit;
        body.sharedMaterials = materials;
        var eyes = new MaterialPropertyBlock();
        eyes.SetTexture("_BaseMap", greenEyes);
        eyes.SetTexture("_MainTex", greenEyes);
        body.SetPropertyBlock(eyes, Constants.EYE_MATERIAL_SLOT);

        // Conservamos la camiseta y los vaqueros hasta comprobar el vestido.
        if (!dressMesh || dressMesh.bindposes.Length != body.bones.Length)
        {
            Debug.LogWarning("Vega usa el conjunto de reserva. Revisa Dress Mesh.", this);
            return;
        }

        var dress = new GameObject("Vestido rojo").AddComponent<SkinnedMeshRenderer>();
        dress.transform.SetParent(body.transform, false);
        dress.sharedMesh = dressMesh;
        dress.bones = body.bones;
        dress.rootBone = body.rootBone;
        dress.updateWhenOffscreen = true;
        dressMaterial = new Material(lit);
        dressMaterial.SetTexture("_BaseMap", dressFabric);
        dressMaterial.SetTexture("_MainTex", dressFabric);
        var red = new Color(0.85f, 0.045f, 0.075f);
        dressMaterial.SetColor("_BaseColor", red);
        dressMaterial.SetColor("_Color", red);
        dressMaterial.SetFloat("_Cull", 0);
        dress.sharedMaterial = dressMaterial;

        for (int i = 0; i < dressMesh.blendShapeCount; i++)
        {
            int index = body.sharedMesh.GetBlendShapeIndex(dressMesh.GetBlendShapeName(i));
            if (index >= 0) dress.SetBlendShapeWeight(i, body.GetBlendShapeWeight(index));
        }

        var baked = new Mesh();
        dress.BakeMesh(baked);
        baked.RecalculateBounds();
        var bounds = baked.bounds;
        Destroy(baked);
        Vector3 hips = avatar.Animator.GetBoneTransform(HumanBodyBones.Hips).position;
        if (!bounds.Contains(dress.transform.InverseTransformPoint(hips)))
        {
            Destroy(dress.gameObject);
            Debug.LogWarning("El vestido no cubre la cadera. Vega mantiene el conjunto de reserva.", this);
            return;
        }

        foreach (var item in avatar.CurrentBase.GetComponentsInChildren<UClothingItem>())
        {
            if (item.ClothingItem == avatar.ClothingItemTop || item.ClothingItem == avatar.ClothingItemBottom)
                item.gameObject.SetActive(false);
        }
        body.SetBlendShapeWeight((int)AvatarCustomization.HideBlendShapeIndex.OutfitHideShirt, 0);
        body.SetBlendShapeWeight((int)AvatarCustomization.HideBlendShapeIndex.OutfitHidePants, 0);
        // Dress_02 usa las máscaras de tirantes y pantalón corto (40 y 39).
        body.SetBlendShapeWeight((int)AvatarCustomization.HideBlendShapeIndex.OutfitHideDress, 0);
        body.SetBlendShapeWeight((int)AvatarCustomization.HideBlendShapeIndex.OutfitHideSleeveless, 100);
        body.SetBlendShapeWeight((int)AvatarCustomization.HideBlendShapeIndex.OutfitHideShorts, 100);
    }

    private void OnDestroy()
    {
        if (dressMaterial) Destroy(dressMaterial);
    }
}

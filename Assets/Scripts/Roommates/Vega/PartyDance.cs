using Sunbox.Avatars;
using UnityEngine;

public class PartyDance
{
    private readonly AudioSource music;
    private readonly Transform floor;
    private GameObject guests;
    private Animator[] dancers = System.Array.Empty<Animator>();
    private readonly Light left, right;
    private readonly Color pink = new Color(1f, 0.06f, 0.38f);
    private readonly Color blue = new Color(0.06f, 0.28f, 1f);
    public bool Active { get; private set; }

    public PartyDance(Transform floor, AudioSource music)
    {
        this.music = music;
        this.floor = floor;
        left = CreateLight(floor, -1.35f);
        right = CreateLight(floor, 1.35f);
    }

    private void FindGuests()
    {
        // The guest group is inactive until the party starts.
        Transform group = floor.Find("Invitados");
        if (!group)
        {
            return;
        }

        guests = group.gameObject;
        var avatars = guests.GetComponentsInChildren<AvatarCustomization>(true);
        dancers = new Animator[avatars.Length];
        for (int i = 0; i < avatars.Length; i++)
        {
            if (!avatars[i].CurrentBase)
            {
                continue;
            }
            dancers[i] = avatars[i].Animator;
            if (!dancers[i])
            {
                continue;
            }
            dancers[i].applyRootMotion = false;
            dancers[i].cullingMode = AnimatorCullingMode.AlwaysAnimate;
        }
    }

    private static Light CreateLight(Transform floor, float x)
    {
        var light = new GameObject("Luz de fiesta").AddComponent<Light>();
        light.transform.SetParent(floor, false);
        light.transform.localPosition = new Vector3(x, 2.25f, -0.75f);
        light.type = LightType.Point;
        light.range = 4.5f;
        light.shadows = LightShadows.None;
        light.enabled = false;
        return light;
    }

    public void SetActive(bool active)
    {
        Active = active;
        if (active && !guests) FindGuests();
        if (guests) guests.SetActive(active);
        if (left) left.enabled = active;
        if (right) right.enabled = active;
    }

    public void Animate(Animator animator, Transform dancer)
    {
        // Use playback time so the dancers and lights stay in sync when the track loops.
        float beat = music.time * 2f * Mathf.PI;
        float bounce = 0.5f + 0.5f * Mathf.Cos(2f * beat);
        // The lights swap colors more slowly than they pulse.
        float mix = 0.5f + 0.5f * Mathf.Sin(beat / 4f);
        left.color = Color.Lerp(pink, blue, mix);
        right.color = Color.Lerp(blue, pink, mix);
        left.intensity = 5f + 1.5f * bounce;
        right.intensity = 5f + 1.5f * (1f - bounce);

        Dance(animator, dancer, beat);
        for (int i = 0; i < dancers.Length; i++)
        {
            if (!dancers[i]) continue;
            // Stagger the guests by a quarter cycle each.
            Dance(dancers[i], dancers[i].transform, beat + (i + 1) * Mathf.PI / 2f);
        }
    }

    private static void Dance(Animator animator, Transform dancer, float beat)
    {
        if (!animator || !animator.isInitialized || !animator.isHuman)
        {
            return;
        }
        float sway = Mathf.Sin(beat);
        float bounce = 0.5f + 0.5f * Mathf.Cos(2f * beat);
        var hips = animator.GetBoneTransform(HumanBodyBones.Hips);
        var spine = animator.GetBoneTransform(HumanBodyBones.Spine);
        Vector3 shift = dancer.right * (0.075f * sway) - Vector3.up * (0.035f + 0.045f * bounce);
        hips.position += shift;
        spine.rotation = Quaternion.AngleAxis(12f * sway, Vector3.up) * Quaternion.AngleAxis(7f * sway, dancer.forward) * spine.rotation;

        for (int side = -1; side <= 1; side += 2)
        {
            bool isLeft = side < 0;
            float lift = Mathf.Max(0, -side * sway);
            var thigh = animator.GetBoneTransform(isLeft ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg);
            var knee = animator.GetBoneTransform(isLeft ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg);
            var foot = animator.GetBoneTransform(isLeft ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot);
            Vector3 step = dancer.TransformDirection(side * 0.035f, 0.055f * lift, 0.09f * lift);
            // Cancel the hip movement so the supporting foot stays in place.
            BendKnee(thigh, knee, foot, foot.position - shift + step, dancer.forward);

            var arm = animator.GetBoneTransform(isLeft ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm);
            var elbow = animator.GetBoneTransform(isLeft ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm);
            var hand = animator.GetBoneTransform(isLeft ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
            float raise = 0.5f + 0.5f * side * Mathf.Sin(beat / 2f);
            Aim(arm, elbow, dancer.TransformDirection(side * 0.6f, raise * 1.5f - 0.85f, 0.35f));
            Aim(elbow, hand, dancer.TransformDirection(-side * 0.22f, 0.5f + raise, 0.75f - raise * 0.5f + bounce * 0.2f));
        }
    }

    private static void BendKnee(Transform thigh, Transform knee, Transform foot, Vector3 target, Vector3 forward)
    {
        Quaternion rotation = foot.rotation;
        Vector3 leg = target - thigh.position;
        float a = Vector3.Distance(thigh.position, knee.position);
        float b = Vector3.Distance(knee.position, foot.position);
        // Use the law of cosines to locate the knee along the hip-to-foot line.
        float along = (a * a - b * b + leg.sqrMagnitude) / (2f * leg.magnitude);
        float bend = Mathf.Sqrt(Mathf.Max(0, a * a - along * along));
        // Bend the knee towards the front of the dancer.
        Vector3 front = Vector3.ProjectOnPlane(forward, leg).normalized;
        Aim(thigh, knee, leg.normalized * along + front * bend);
        Aim(knee, foot, target - knee.position);
        foot.rotation = rotation;
    }

    private static void Aim(Transform joint, Transform child, Vector3 direction)
    {
        joint.rotation = Quaternion.FromToRotation(child.position - joint.position, direction) * joint.rotation;
    }
}

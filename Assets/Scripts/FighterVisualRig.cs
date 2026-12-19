using UnityEngine;

public class FighterVisualRig : MonoBehaviour
{
    private Transform leftArm;
    private Transform rightArm;
    private Transform leftLeg;
    private Transform rightLeg;
    private Transform body;
    private Material material;
    private float actionTimer;
    private float idleOffset;
    private bool actionSide;

    public void Build(Color mainColor, Color trimColor)
    {
        material = MakeMaterial(mainColor);
        Material trim = MakeMaterial(trimColor);
        body = Part(PrimitiveType.Capsule, "Torso", new Vector3(0, 0.05f, 0), new Vector3(.66f, .78f, .40f), material);
        Part(PrimitiveType.Sphere, "Head", new Vector3(0, .72f, 0), new Vector3(.40f, .40f, .40f), MakeMaterial(new Color(.72f,.52f,.38f)));
        Part(PrimitiveType.Cube, "Chest stripe", new Vector3(0, .16f, .205f), new Vector3(.46f, .12f, .035f), trim);
        Part(PrimitiveType.Capsule, "Waist", new Vector3(0, -.42f, 0), new Vector3(.54f, .30f, .34f), trim);

        leftArm = Part(PrimitiveType.Capsule, "Left arm", new Vector3(-.48f, .10f, 0), new Vector3(.22f, .58f, .22f), material);
        rightArm = Part(PrimitiveType.Capsule, "Right arm", new Vector3(.48f, .10f, 0), new Vector3(.22f, .58f, .22f), material);
        leftArm.localRotation = Quaternion.Euler(0, 0, -18);
        rightArm.localRotation = Quaternion.Euler(0, 0, 18);

        leftLeg = Part(PrimitiveType.Capsule, "Left leg", new Vector3(-.19f, -.82f, 0), new Vector3(.24f, .68f, .25f), trim);
        rightLeg = Part(PrimitiveType.Capsule, "Right leg", new Vector3(.19f, -.82f, 0), new Vector3(.24f, .68f, .25f), trim);
        Part(PrimitiveType.Cube, "Left glove", new Vector3(-.48f, -.17f, .04f), new Vector3(.25f,.18f,.26f), trim);
        Part(PrimitiveType.Cube, "Right glove", new Vector3(.48f, -.17f, .04f), new Vector3(.25f,.18f,.26f), trim);
    }

    private Transform Part(PrimitiveType type, string partName, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = partName;
        go.transform.SetParent(transform, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        Renderer renderer = go.GetComponent<Renderer>();
        renderer.sharedMaterial = mat;
        Collider collider = go.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        return go.transform;
    }

    private Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        Material mat = new Material(shader);
        mat.color = color;
        return mat;
    }

    public void PlayAction()
    {
        actionSide = !actionSide;
        actionTimer = .34f;
    }

    private void Update()
    {
        float t = Time.time * 7f;
        bool moving = false;
        FighterMotor motor = GetComponent<FighterMotor>();
        if (motor != null) moving = motor.IsMoving;

        float walk = moving ? Mathf.Sin(t) * 25f : Mathf.Sin(Time.time * 1.8f) * 2f;
        if (leftLeg) leftLeg.localRotation = Quaternion.Euler(walk, 0, 0);
        if (rightLeg) rightLeg.localRotation = Quaternion.Euler(-walk, 0, 0);

        float armSwing = moving ? Mathf.Sin(t + Mathf.PI) * 12f : 0f;
        if (leftArm) leftArm.localRotation = Quaternion.Euler(armSwing, 0, -18);
        if (rightArm) rightArm.localRotation = Quaternion.Euler(-armSwing, 0, 18);

        if (actionTimer > 0f)
        {
            actionTimer -= Time.deltaTime;
            float punch = Mathf.Sin((.34f - actionTimer) / .34f * Mathf.PI) * 58f;
            Transform active = actionSide ? rightArm : leftArm;
            if (active) active.localRotation = Quaternion.Euler(-punch, 0, actionSide ? 18 : -18);
        }

        if (body)
        {
            idleOffset = Mathf.Sin(Time.time * (moving ? 10f : 2f)) * (moving ? .025f : .012f);
            Vector3 p = body.localPosition;
            p.y = .05f + idleOffset;
            body.localPosition = p;
        }
    }
}

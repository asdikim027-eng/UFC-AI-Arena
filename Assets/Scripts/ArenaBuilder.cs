using UnityEngine;

public enum ArenaTheme { Classic, BlueNeon, GoldNight }

public static class ArenaBuilder
{
    public static void Build(Transform parent, ArenaTheme theme)
    {
        Color floorColor = theme == ArenaTheme.BlueNeon ? new Color(.035f,.07f,.14f) :
                           theme == ArenaTheme.GoldNight ? new Color(.12f,.09f,.035f) :
                           new Color(.075f,.085f,.10f);
        Color railColor = theme == ArenaTheme.BlueNeon ? new Color(.08f,.65f,1f) :
                          theme == ArenaTheme.GoldNight ? new Color(1f,.65f,.12f) : Color.white;

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Arena floor";
        floor.transform.SetParent(parent, false);
        floor.transform.position = new Vector3(0,-.18f,0);
        floor.transform.localScale = new Vector3(14f,.35f,14f);
        Apply(floor, floorColor);

        // Octagon boundary made from low-profile rails and corner posts.
        const float radius = 5.35f;
        for (int i=0; i<8; i++)
        {
            float a1 = i * Mathf.PI / 4f;
            float a2 = (i+1) * Mathf.PI / 4f;
            Vector3 p1 = new Vector3(Mathf.Sin(a1)*radius,.0f,Mathf.Cos(a1)*radius);
            Vector3 p2 = new Vector3(Mathf.Sin(a2)*radius,.0f,Mathf.Cos(a2)*radius);

            GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            post.name = "Corner post";
            post.transform.SetParent(parent, false);
            post.transform.position = p1 + Vector3.up*.9f;
            post.transform.localScale = new Vector3(.13f,1.0f,.13f);
            Apply(post, railColor);

            for (int level=0; level<3; level++)
            {
                GameObject rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rail.name = "Octagon rail";
                rail.transform.SetParent(parent, false);
                rail.transform.position = (p1+p2)*.5f + Vector3.up*(.48f + level*.38f);
                Vector3 delta = p2-p1;
                rail.transform.rotation = Quaternion.LookRotation(delta);
                rail.transform.localScale = new Vector3(.075f,.075f,delta.magnitude);
                Apply(rail, railColor);
            }
        }

        // Stylized arena lights and audience silhouettes around the cage.
        for (int i=0; i<8; i++)
        {
            float angle = i * Mathf.PI / 4f;
            Vector3 position = new Vector3(Mathf.Sin(angle)*7.2f,.55f,Mathf.Cos(angle)*7.2f);
            GameObject stand = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stand.name = "Audience stand";
            stand.transform.SetParent(parent, false);
            stand.transform.position = position;
            stand.transform.localScale = new Vector3(1.5f,1.1f,.65f);
            stand.transform.rotation = Quaternion.Euler(0, angle*Mathf.Rad2Deg, 0);
            Apply(stand, new Color(.025f,.03f,.045f));
        }

        GameObject lightObject = new GameObject("Arena key light");
        lightObject.transform.SetParent(parent, false);
        lightObject.transform.rotation = Quaternion.Euler(52f,-28f,0);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        light.color = theme == ArenaTheme.GoldNight ? new Color(1f,.86f,.65f) : Color.white;
    }

    private static void Apply(GameObject go, Color color)
    {
        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer == null) return;
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        Material material = new Material(shader);
        material.color = color;
        renderer.material = material;
    }
}

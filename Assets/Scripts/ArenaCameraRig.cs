using UnityEngine;

public class ArenaCameraRig : MonoBehaviour
{
    public Transform fighterA;
    public Transform fighterB;
    public Vector3 offset = new Vector3(0f, 6.2f, -8.5f);
    public float smooth = 4f;

    private void LateUpdate()
    {
        if (fighterA == null || fighterB == null) return;
        Vector3 midpoint = (fighterA.position + fighterB.position) * .5f;
        Vector3 wanted = midpoint + offset;
        transform.position = Vector3.Lerp(transform.position, wanted, smooth * Time.deltaTime);
        Quaternion rotation = Quaternion.LookRotation(midpoint + Vector3.up * .7f - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, smooth * Time.deltaTime);
    }
}

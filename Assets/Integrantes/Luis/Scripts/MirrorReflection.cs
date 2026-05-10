using UnityEngine;

public class MirrorReflection : MonoBehaviour
{
    [Header("Referencias")]
    public Transform mirrorPlane;
    public Camera mainCamera;
    public Camera mirrorCamera;

    [Header("Límites de rotación Y (grados)")]
    [Range(0f, 179f)] public float minYAngle = 10f;
    [Range(1f, 180f)] public float maxYAngle = 165f;

    private Vector3 _fixedPosition;

    void Start()
    {
        if (mirrorCamera != null)
            _fixedPosition = mirrorCamera.transform.position;
    }

    void LateUpdate()
    {
        if (mirrorCamera == null || mainCamera == null || mirrorPlane == null) return;

        // La posición nunca cambia
        mirrorCamera.transform.position = _fixedPosition;

        // Calcular dirección reflejada respecto a la normal del espejo (eje X local)
        Vector3 mirrorNormal = mirrorPlane.right;
        Vector3 reflectedForward = Vector3.Reflect(mainCamera.transform.forward, mirrorNormal);
        Quaternion reflectedRot = Quaternion.LookRotation(reflectedForward, Vector3.up);

        // Atenuar el movimiento arriba/abajo: 10% cerca del espejo, 0% a partir de 2m.
        float distToPlane = Mathf.Abs(Vector3.Dot(mainCamera.transform.position - mirrorPlane.position, mirrorNormal));
        float pitchFactor = 0.1f * Mathf.Clamp01(1f - (distToPlane / 2f));

        // Limitar el ángulo Y para no salirse del baño
        Vector3 euler = reflectedRot.eulerAngles;
        float x = euler.x > 180f ? euler.x - 360f : euler.x;
        float y = euler.y > 180f ? euler.y - 360f : euler.y;
        euler.x = x * pitchFactor;
        euler.y = Mathf.Clamp(y, minYAngle, maxYAngle);
        euler.z = 0f;
        mirrorCamera.transform.rotation = Quaternion.Euler(euler);

        // FOV dinámico: más lejos del espejo → visión más amplia
        // Hay que setear fieldOfView ANTES de ResetProjectionMatrix para que Unity lo respete
        float dist = Vector3.Distance(mainCamera.transform.position, mirrorPlane.position);
        mirrorCamera.fieldOfView = Mathf.Clamp(50f + dist * 15f, 40f, 140f);

        // Reconstruir la matriz desde el FOV y aplicar flip horizontal (corrige lateralidad)
        mirrorCamera.ResetProjectionMatrix();
        Matrix4x4 proj = mirrorCamera.projectionMatrix;
        proj.m00 = -proj.m00;
        mirrorCamera.projectionMatrix = proj;
    }
}

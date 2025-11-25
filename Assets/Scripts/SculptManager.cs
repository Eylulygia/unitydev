using UnityEngine;

public class SculptManager : MonoBehaviour
{
    public static SculptManager Instance;

    public enum BrushMode { Free, NoseLift, NoseFlatten }

    [Header("Hedef ve Bolge")]
    public MeshFilter targetMeshFilter;
    public Transform noseZone;
    
    [Header("Ayarlar")]
    public BrushMode currentMode = BrushMode.Free;
    public float brushRadius = 0.5f;   
    public float brushStrength = 1.0f;
    public float noseLimitRadius = 1.0f;

    private Mesh originalMesh;         // Modelin Unity tarafindan olusturulan kopyasi
    private Vector3[] originalVertices; // Modelin EN BASTAKI pozisyonlari (Yedek)
    private Vector3[] currentVertices;  // Su anki pozisyonlar

    private void Awake() { if (Instance == null) Instance = this; }

    private void Start()
    {
        // Baslangicta hedef model varsa yedegini al
        if (targetMeshFilter != null)
        {
            // 1. Mesh'in kopyasini olustur (Orijinal dosya bozulmasin)
            originalMesh = Instantiate(targetMeshFilter.sharedMesh);
            targetMeshFilter.mesh = originalMesh;

            // 2. Noktalari hafizaya al
            currentVertices = originalMesh.vertices;
            
            // 3. EN ONEMLISI: Orijinal halini (Reset icin) sakla
            originalVertices = (Vector3[])currentVertices.Clone();
            
            // 4. Collider'i guncelle
            UpdateCollider();
        }
    }

    private void Update()
    {
        if (InputManager.Instance.isSculpting)
        {
            Ray ray = Camera.main.ScreenPointToRay(InputManager.Instance.inputPosition);
            
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == targetMeshFilter.transform)
                {
                    DeformMesh(hit.point, hit.normal);
                }
            }
        }
    }

    void DeformMesh(Vector3 worldHitPoint, Vector3 worldNormal)
    {
        Vector3 localHit = targetMeshFilter.transform.InverseTransformPoint(worldHitPoint);
        Vector3 localNoseCenter = targetMeshFilter.transform.InverseTransformPoint(noseZone.position);
        
        bool meshChanged = false;

        for (int i = 0; i < currentVertices.Length; i++)
        {
            float distToBrush = Vector3.Distance(localHit, currentVertices[i]);
            float distToNose = Vector3.Distance(localNoseCenter, currentVertices[i]);
            bool isInNoseZone = (distToNose < noseLimitRadius);

            if (distToBrush < brushRadius)
            {
                // Kısıtlama kontrolü
                if (currentMode != BrushMode.Free && !isInNoseZone) continue;

                float falloff = 1 - (distToBrush / brushRadius);
                Vector3 moveDir = Vector3.zero;

                switch (currentMode)
                {
                    case BrushMode.Free:
                        moveDir = targetMeshFilter.transform.InverseTransformDirection(worldNormal) * 0.5f;
                        break;
                    case BrushMode.NoseLift:
                        moveDir = Vector3.up * 0.5f; 
                        break;
                    case BrushMode.NoseFlatten:
                        moveDir = -targetMeshFilter.transform.InverseTransformDirection(worldNormal) * 0.5f;
                        break;
                }
                
                currentVertices[i] += moveDir * falloff * brushStrength * InputManager.Instance.pressure;
                meshChanged = true;
            }
        }

        if (meshChanged)
        {
            targetMeshFilter.mesh.vertices = currentVertices;
            targetMeshFilter.mesh.RecalculateNormals();
            targetMeshFilter.mesh.RecalculateBounds(); // Isiklandirma icin
            UpdateCollider();
        }
    }

    void UpdateCollider()
    {
        if (targetMeshFilter.GetComponent<MeshCollider>())
            targetMeshFilter.GetComponent<MeshCollider>().sharedMesh = targetMeshFilter.mesh;
    }

    // --- BUTON FONKSIYONLARI (Hepsi Public ve Loglu) ---

    public void SetModeLift() 
    { 
        currentMode = BrushMode.NoseLift; 
        Debug.Log("BUTONA BASILDI: Mod -> Burun Kaldirma"); 
    }

    public void SetModeFlatten() 
    { 
        currentMode = BrushMode.NoseFlatten; 
        Debug.Log("BUTONA BASILDI: Mod -> Kemer Duzeltme"); 
    }
    
    public void ResetMesh()
    {
        Debug.Log("BUTONA BASILDI: Reset Deneniyor...");
        
        if (originalVertices != null && targetMeshFilter != null)
        {
            // Orijinal noktalari geri yukle
            currentVertices = (Vector3[])originalVertices.Clone();
            targetMeshFilter.mesh.vertices = currentVertices;
            targetMeshFilter.mesh.RecalculateNormals();
            UpdateCollider();
            
            Debug.Log("SONUC: Model Basariyla Sifirlandi!");
        }
        else
        {
             Debug.LogError("HATA: Orijinal veri yok! Start fonksiyonu calismamis olabilir.");
        }
    }
    // ... Yukaridaki kodlar ayni kalsin ...

    // BU KISMI EN ALTA EKLE
    private void OnDrawGizmos()
    {
        if (noseZone != null && targetMeshFilter != null)
        {
            // Burun alanini sari tel kafes olarak ciz
            Gizmos.color = Color.yellow;
            
            // Gizmos'u modelin konumunda ve boyutunda cizmemiz lazim
            Gizmos.matrix = targetMeshFilter.transform.localToWorldMatrix;
            
            // NoseZone'un modelin icindeki yerel konumunu bul
            Vector3 localNosePos = targetMeshFilter.transform.InverseTransformPoint(noseZone.position);
            
            // O konumda, bizim limit yaricapimiz kadar bir kure ciz
            Gizmos.DrawWireSphere(localNosePos, noseLimitRadius);
        }
    }
} // Class bitis parantezi


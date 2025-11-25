using UnityEngine;

public class SnapshotManager : MonoBehaviour
{
    // Fotografi cekip kaydeden fonksiyon
    public void TakeSnapshot()
    {
        // Dosya adi: Snapshot_Tarih_Saat.png (Orn: Snapshot_2025-11-24_15-30-00.png)
        string fileName = "Snapshot_" + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".png";
        
        // Fotografi cek
        ScreenCapture.CaptureScreenshot(fileName);
        
        // Konsola nereye kaydettigini yaz (Bunu bulmak bazen zor oluyor)
        Debug.Log("FOTOGRAF CEKILDI! Dosya adi: " + fileName);
        Debug.Log("Tam Yol: " + Application.persistentDataPath + "/" + fileName);
    }
}
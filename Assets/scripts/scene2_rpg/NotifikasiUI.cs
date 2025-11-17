using UnityEngine;
using TMPro;
using System.Collections;

public class NotifikasiUI : MonoBehaviour
{
    public static NotifikasiUI Instance;

    [Header("Referensi UI")]
    public GameObject panel;
    public TextMeshProUGUI text;

    [Header("Durasi tampil (detik)")]
    public float tampilSelama = 2f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
        if (panel != null) panel.SetActive(false);
    }

    public void Tampilkan(string pesan)
    {
        StopAllCoroutines();
        StartCoroutine(TampilSementara(pesan));
    }

    IEnumerator TampilSementara(string pesan)
    {
        panel.SetActive(true);
        text.text = pesan;
        yield return new WaitForSeconds(tampilSelama);
        panel.SetActive(false);
    }
}

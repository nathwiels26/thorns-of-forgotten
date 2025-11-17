using System.Collections;
using UnityEngine;

/// <summary>
/// Memicu efek visual, audio, monolog, dsb. ketika pasangan lentera (torch) diaktifkan.
/// </summary>
public class LenteraEffectTrigger : MonoBehaviour
{
    [Tooltip("0 = torch 1–2, 1 = 3–4, 2 = 5–6, 3 = 7–8")]
    public int pasanganIndex = -1;

    bool sudahAktif = false;

    /*───────────────────────────────────────────────────────────*/
    public void AktifkanEfek()
    {
        if (sudahAktif) return;
        sudahAktif = true;

        switch (pasanganIndex)
        {
            case 0: // TORCH 1–2
                CameraShake.Instance.Shake(0.15f, 0.12f);
                UIInnerVoice.Instance.ShowMonolog("Kenapa... rasanya aku pernah lewat sini?");
                UIWhisper.Instance.ShowWhisper("Kenapa gelap ini terasa familiar...");
                break;

            case 1: // TORCH 3–4
                CameraShake.Instance.Shake(0.20f, 0.22f);
                PostProcessingManager.Instance.EnableGrainAndVignette(0.4f);
                UIInnerVoice.Instance.ShowMonolog("Seseorang mengawasiku...");
                UIWhisper.Instance.ShowWhisper("Aku pernah lewat sini sebelumnya...");
                break;

            case 2: // TORCH 5–6
                StartCoroutine(EfekMataTertutupDanBisikan());
                break;

            case 3: // TORCH 7–8 (jumpscare puncak)
                StartCoroutine(EfekJumpscareFinal());
                break;
        }
    }

    /*───────────────────────────────────────────────────────────*/
    IEnumerator EfekMataTertutupDanBisikan()
    {
        CameraShake.Instance.Shake(0.25f, 0.30f);
        AudioManager.Instance.PlaySFX("napas");

        yield return ScreenFadeEffect.Instance.FadeToBlackThenReveal(1f, 1.5f);
        yield return new WaitForSeconds(0.4f);

        UIInnerVoice.Instance.ShowMonolog("Apa itu barusan...?");
        yield return new WaitForSeconds(2f);

        AudioManager.Instance.PlaySFX("bisikan_marah");
        CameraShake.Instance.Shake(0.30f, 0.25f);

        foreach (var l in FindObjectsOfType<LenteraController>())
            l.MatikanSementara();

        yield return new WaitForSeconds(1.2f);

        foreach (var l in FindObjectsOfType<LenteraController>())
            l.NyalakanKembali();
    }

    /*───────────────────────────────────────────────────────────*/
    IEnumerator EfekJumpscareFinal()
    {
        

        // 2. Buildup SFX
        AudioManager.Instance.PlaySFX("build_up");
        yield return new WaitForSeconds(0.8f);

        // 3. Gambar + suara + shake SINKRON (semua dalam 1 coroutine internal)
        UIJumpscareImage.Instance.PlayJumpscareWithSound("jumpscare", 0.6f, 0.4f, 0.3f);

        // 4. Bisikan akhir (setelah gambar hilang)
        yield return new WaitForSeconds(0.6f + 0.5f); // durasi tampil + jeda
        UIWhisper.Instance.ShowWhisper("...kita sudah melihatmu...");

        // 5. Monolog penutup
        yield return new WaitForSeconds(1.5f);
        UIInnerVoice.Instance.ShowMonolog("APA ITU?!?!?");
    }
}

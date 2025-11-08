using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("-----Araba Ayarlarý-----")]
    public GameObject[] Arabalar;
    
   
    public int KacArabaOlsun;
    int KalanAracSayisiDegeri;
    int AktifAracIndex;

    [Header("-----Canvas Ayarlarý-----")]
    public Sprite AracGeldiGorseli;
    public TextMeshProUGUI KalanAracSayisi;
    public GameObject[] ArabaCanvasGorselleri;
    public TextMeshProUGUI[] Textler;
    public GameObject[] Panellerim;
    public GameObject[] TapToButtonlar;

    [Header("-----Platform Ayarlarý-----")]
    public GameObject Platform_1;
    public GameObject Platform_2;
    public float[] DonusHizlari;
    public bool DonusVarmi;


    [Header("-----Level Ayarlarý-----")]
    public int ElmasSayisi;
    public ParticleSystem CarpmaEfekti;
    public AudioSource[] Sesler;
    public bool YukselecekPlatformVarmi;
    bool DokunmaKilidi;

    void Start()
    {
        DokunmaKilidi = true;
        DonusVarmi = true;
        VarsayilanDegerleriKontrolEt();

        KalanAracSayisiDegeri = KacArabaOlsun;
        
         
        for(int i = 0; i< KacArabaOlsun; i++)
        {
            ArabaCanvasGorselleri[i].SetActive(true);
        }

    }

    public void YeniArabaGetir()
    {
        KalanAracSayisiDegeri--;
        if (AktifAracIndex < KacArabaOlsun)
        {
            Arabalar[AktifAracIndex].SetActive(true);
        }
        else
        {
            Kazandin();
        }
            
        ArabaCanvasGorselleri[AktifAracIndex - 1].GetComponent<Image>().sprite = AracGeldiGorseli;
        
        //KalanAracSayisi.text = KalanAracSayisiDegeri.ToString();*/
    }

    
    void Update()
    {

        if(Input.touchCount == 1)
        {

            Touch touch = Input.GetTouch(0);

            if(touch.phase == TouchPhase.Began)
            {

                if(DokunmaKilidi)
                {
                    Panellerim[0].SetActive(false);
                    Panellerim[3].SetActive(true);
                    DokunmaKilidi = false;
                }
                else
                {
                    Arabalar[AktifAracIndex].GetComponent<Araba>().ilerle = true;
                    AktifAracIndex++;
                }

            }

        }

        
        if (DonusVarmi)
        {
            Platform_1.transform.Rotate(new Vector3(0, 0, -DonusHizlari[0]), Space.Self);
            if(Platform_2 !=null)
            Platform_2.transform.Rotate(new Vector3(0, 0, DonusHizlari[1]), Space.Self);


        }
    }

    public void Kaybettin()
    {

        DonusVarmi = false;

        Textler[6].text = PlayerPrefs.GetInt("Elmas").ToString();
        Textler[7].text = SceneManager.GetActiveScene().name;
        Textler[8].text = (KacArabaOlsun - KalanAracSayisiDegeri).ToString();
        Textler[9].text = ElmasSayisi.ToString();

        Sesler[1].Play();
        Sesler[3].Play();

        Panellerim[1].SetActive(true);
        Panellerim[3].SetActive(false);

        Invoke("KaybettinButonuOrtayaCýkar", 2f);
    }

    void KaybettinButonuOrtayaCýkar()
    {
        TapToButtonlar[0].SetActive(true);
    }

    void KazandýnButonuOrtayaCýkar()
    {
        TapToButtonlar[1].SetActive(true);
    }

    public void Kazandin()
    {
        PlayerPrefs.SetInt("Elmas", PlayerPrefs.GetInt("Elmas") + ElmasSayisi);

        Textler[2].text = PlayerPrefs.GetInt("Elmas").ToString();
        Textler[3].text = SceneManager.GetActiveScene().name;
        Textler[4].text = (KacArabaOlsun - KalanAracSayisiDegeri).ToString();
        Textler[5].text = ElmasSayisi.ToString();

        Sesler[2].Play();

        Panellerim[2].SetActive(true);
        Panellerim[3].SetActive(false);

        Invoke("KazandýnButonuOrtayaCýkar", 2f);

    }


    void VarsayilanDegerleriKontrolEt()
    {
        

        Textler[0].text = PlayerPrefs.GetInt("Elmas").ToString();
        Textler[1].text = SceneManager.GetActiveScene().name;

    }
    public void WatchAndContinue()
    {
        //reklam izle devam et
    }

    public void WatchAndWin()
    {
        //reklam izle devam et
    }
    public void Replay()
    {
        DokunmaKilidi = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SonrakiLevel()
    {
        PlayerPrefs.SetInt("Level", SceneManager.GetActiveScene().buildIndex + 1);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

    }

}

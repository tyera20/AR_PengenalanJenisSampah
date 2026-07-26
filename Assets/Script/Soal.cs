using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Soal : MonoBehaviour
{
    [Header("Bank Soal")]
    public TextAsset assetSoal;

    private string[] soal;
    private string[,] soalBag;

    [Header("Pengaturan Kuis")]
    [Range(1, 30)]
    public int jumlahSoalDitampilkan = 15;  
    private List<int> urutanSoal;            

    private int indexSoal;                   
    private int maxSoal;                     
    private bool ambilSoal;
    private char kunciJ;

    [Header("UI Soal")]
    public Text txtSoal, txtOpsiA, txtOpsiB, txtOpsiC, txtOpsiD;

    [Header("Penilaian")]
    public float durasiPenilaian = 1.5f;    
    private float timer;                    
    private bool isHasil;

    private int jwbBenar, jwbSalah;
    private float nilai;

    [Header("UI Overlay")]
    public GameObject panel;
    public GameObject imgPenilaian, imgHasil;
    public Text txtHasil;

    [Header("Indikator")]
    public GameObject BenarObj;
    public GameObject SalahObj;

    void Start()
    {
        // 1) Ambil bank soal
        soal = assetSoal.text.Split('#');

        // Bersihkan entry kosong (kalau ada # di akhir)
        List<string> bersih = new List<string>();
        foreach (var s in soal)
        {
            if (!string.IsNullOrWhiteSpace(s))
                bersih.Add(s.Trim());
        }
        soal = bersih.ToArray();

        // 2) Olah ke array 2D
        soalBag = new string[soal.Length, 6];
        OlahSoal();

        // 3) Tentukan jumlah soal yang dimainkan
        if (jumlahSoalDitampilkan > soal.Length) jumlahSoalDitampilkan = soal.Length;
        maxSoal = jumlahSoalDitampilkan;

        // 4) Buat urutan random unik (tanpa pengulangan)
        urutanSoal = AmbilIndexRandomUnik(soal.Length, maxSoal);

        // 5) Reset state kuis
        indexSoal = 0;
        ambilSoal = true;
        isHasil = false;
        timer = durasiPenilaian;

        // 6) Tampilkan soal pertama
        TampilkanSoal();

        // Matikan overlay di awal
        panel.SetActive(false);
        imgPenilaian.SetActive(false);
        imgHasil.SetActive(false);
        if (BenarObj) BenarObj.SetActive(false);
        if (SalahObj) SalahObj.SetActive(false);
    }

    private void OlahSoal()
    {
        for (int i = 0; i < soal.Length; i++)
        {
            string[] temp = soal[i].Split('+');

            // Wajib 6 kolom: soal, A, B, C, D, kunci
            if (temp.Length < 6) continue;

            for (int j = 0; j < 6; j++)
                soalBag[i, j] = temp[j];
        }
    }

    private void TampilkanSoal()
    {
        if (indexSoal >= maxSoal) return;
        if (!ambilSoal) return;

        int bankIndex = urutanSoal[indexSoal];

        txtSoal.text = soalBag[bankIndex, 0];
        txtOpsiA.text = soalBag[bankIndex, 1];
        txtOpsiB.text = soalBag[bankIndex, 2];
        txtOpsiC.text = soalBag[bankIndex, 3];
        txtOpsiD.text = soalBag[bankIndex, 4];

        // kunci sesuai soal yang tampil
        kunciJ = soalBag[bankIndex, 5][0];

        ambilSoal = false;
    }

    public void Opsi(string opsiHuruf)
    {
        if (string.IsNullOrEmpty(opsiHuruf)) return;

        CheckJawaban(opsiHuruf[0]);

        
        if (indexSoal >= maxSoal - 1)
        {
            isHasil = true;
        }
        else
        {
            indexSoal++;
            ambilSoal = true;
        }

        
        panel.SetActive(true);
        imgPenilaian.SetActive(true);
        imgHasil.SetActive(false);
        timer = durasiPenilaian;
    }

    private void CheckJawaban(char huruf)
    {
        if (huruf == kunciJ)
        {
            if (BenarObj) BenarObj.SetActive(true);
            if (SalahObj) SalahObj.SetActive(false);
            jwbBenar++;
        }
        else
        {
            if (SalahObj) SalahObj.SetActive(true);
            if (BenarObj) BenarObj.SetActive(false);
            jwbSalah++;
        }
    }

    private float HitungNilai()
    {
        nilai = (float)jwbBenar / maxSoal * 100f;
        return nilai;
    }

    void Update()
    {
        if (!panel.activeSelf) return;

        timer -= Time.deltaTime;
        if (timer > 0) return;

        if (isHasil)
        {
            txtHasil.text =
                "Jumlah Benar : " + jwbBenar +
                "\nJumlah Salah : " + jwbSalah +
                "\n\nNilai : " + Mathf.RoundToInt(HitungNilai());

            imgPenilaian.SetActive(false);
            imgHasil.SetActive(true);

            
            timer = 0;
        }
        else
        {
            panel.SetActive(false);

            
            if (BenarObj) BenarObj.SetActive(false);
            if (SalahObj) SalahObj.SetActive(false);

            TampilkanSoal();
        }
    }

    private List<int> AmbilIndexRandomUnik(int totalBank, int ambilBerapa)
    {
        List<int> pool = new List<int>(totalBank);
        for (int i = 0; i < totalBank; i++) pool.Add(i);

        
        for (int i = 0; i < pool.Count; i++)
        {
            int r = Random.Range(i, pool.Count);
            (pool[i], pool[r]) = (pool[r], pool[i]);
        }

        return pool.GetRange(0, ambilBerapa);
    }
}

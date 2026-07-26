using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sampah : MonoBehaviour
{
    [SerializeField] private string nama;
    [SerializeField][TextArea(3, 10)] private string deskripsi;

    public string GetNama()
    {
        return nama;
    }

    public string GetDeskripsi()
    {
        return deskripsi;
    }
}



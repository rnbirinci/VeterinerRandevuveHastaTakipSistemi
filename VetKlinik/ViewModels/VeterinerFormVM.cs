using System.ComponentModel.DataAnnotations;
using VetKlinik.Models;

namespace VetKlinik.ViewModels;

// Veteriner ekleme ve düzenleme formunun ViewModel'i.
//
// Form iki kaydı birden doldurur: giriş hesabı (ad soyad, e-posta) ve veterinere
// özgü bilgiler (verdiği hizmetler, uzmanlık alanları). Kullanıcı bunu tek bir
// form olarak görür; ikiye ayırma işini servis yapar.
public class VeterinerFormVM
{
    public int Id { get; set; }

    [Display(Name = "Ad soyad")]
    public string AdSoyad { get; set; } = "";

    [Display(Name = "E-posta")]
    public string Email { get; set; } = "";

    // Formda işaretlenen checkbox'ların değerleri. Aynı adla (name="HizmetIdleri")
    // gönderilen birden çok değeri model binding bu listeye toplar.
    // Hiçbiri işaretlenmezse tarayıcı bu alanı hiç göndermez ve liste boş kalır.
    [Display(Name = "Verdiği hizmetler")]
    public List<int> HizmetIdleri { get; set; } = [];

    [Display(Name = "Uzmanlık alanları")]
    public List<int> UzmanlikAlaniIdleri { get; set; } = [];

    // SEÇENEKLER: checkbox'ları çizmek için gereken tam listeler.
    // Formdan GELMEZ; controller her seferinde servisten doldurur.
    public List<Hizmet> TumHizmetler { get; set; } = [];
    public List<UzmanlikAlani> TumUzmanliklar { get; set; } = [];
}

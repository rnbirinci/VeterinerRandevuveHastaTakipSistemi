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

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [Display(Name = "Ad soyad")]
    public string AdSoyad { get; set; } = "";

    // [EmailAddress] yalnızca biçime bakar (içinde @ var mı gibi); adresin gerçekten
    // var olup olmadığını bilemez. Başka bir hesapta kullanılıyor mu kontrolü controller'da.
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [StringLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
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

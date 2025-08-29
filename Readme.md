# Fibonacci Dizisi Oluşturucu

Bu proje, farklı yöntemlerle Fibonacci sayılarını üretmek için geliştirilmiş bir **C# konsol uygulamasıdır**.  
Amaç, hem farklı algoritmaları görmek hem de performanslarını karşılaştırmaktır.

---

## 🚀 Özellikler
- Kullanıcıdan üretilecek Fibonacci sayısı adedini alır.
- 3 farklı yöntem ile Fibonacci dizisini oluşturur:
  - **Iterative Yöntem** → En hızlı ve bellek açısından verimli.
  - **Recursive Yöntem** → Eğitim amaçlı, küçük sayılar için uygun.
  - **Array Yöntemi** → Fibonacci dizisini bir diziye kaydeder.
- `FibonacciCalculator` sınıfı sayesinde:
  - Belirli bir indeksteki Fibonacci sayısı bulunabilir.
  - İstenilen uzunlukta Fibonacci dizisi liste olarak döndürülebilir.

---

## 📂 Proje Yapısı
/FibonacciApp
│-- Program.cs
│-- FibonacciCalculator.cs
│-- README.md


---

## ⚡ Kullanım
1. Projeyi bilgisayarına indir:
   ```bash
   git clone https://github.com/kullanici-adi/FibonacciApp.git
Proje klasörüne gir:
cd FibonacciApp
Programı çalıştır:
dotnet run
🖥️ Örnek Çalışma
diff

=== Fibonacci Dizisi Oluşturucu ===
Kaç adet Fibonacci sayısı görmek istiyorsunuz? 10
İlk 10 Fibonacci sayısı:
--- Iterative Yöntem ---
0 1 1 2 3 5 8 13 21 34 
--- Recursive Yöntem ---
0 1 1 2 3 5 8 13 21 34 
--- Array Yöntemi ---
0 1 1 2 3 5 8 13 21 34 

📜 Lisans
Bu proje eğitim amaçlı hazırlanmıştır. Özgürce kullanılabilir ve geliştirilebilir.
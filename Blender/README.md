# Karanlık Okul — Blender karakterleri

Bu klasördeki `create_characters.py`, Blender içinde iki başlangıç modeli üretir:

- `exports/student.glb`: okul üniformalı öğrenci; iskelet, döngülü yürüme ve koşma klipleri.
- `exports/oco.glb`: karanlık siluet; iskelet, sallanma ve yürüme klipleri.

## Otomatik üretim
GitHub Actions, ana dala gönderilen her güncellemede Blender'ı kurar, bu betiği arka planda çalıştırır ve iki GLB dosyasının geçerli mesh, iskelet (skin) ve animasyon içerdiğini kontrol eder. İşlem sonucu Actions sayfasında görünür.

## Bilgisayarda elle çalıştırma
1. Blender 3.6 veya daha yenisini aç.
2. **Scripting** çalışma alanına gir.
3. **Open** ile `create_characters.py` dosyasını aç.
4. **Run Script** düğmesine bas.
5. GLB dosyaları bu klasörün içindeki `exports` klasörüne yazılır.

## Durum ve sınırlar
Bunlar oyunun ilk stilize 3D modelleridir; profesyonel insan taraması veya yüz animasyonu değildir. İskelet ve temel döngü animasyonları betikte tanımlanmıştır. Web oyununun Three.js tarafı GLB dosyalarını yüklemeyi dener; yükleme ve animasyonların gerçek cihazda sorunsuz çalıştığı henüz doğrulanmış değildir.

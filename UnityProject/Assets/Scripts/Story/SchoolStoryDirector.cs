using UnityEngine;
using UnityEngine.UI;

namespace DarkSchool
{
    public class SchoolStoryDirector : MonoBehaviour
    {
        [SerializeField] private Text objectiveText;
        [SerializeField] private Text subtitleText;
        private int chapterStep;
        private float subtitleTimer;

        public void Configure(Text objective, Text subtitle)
        {
            objectiveText = objective;
            subtitleText = subtitle;
            SetObjective("Okul kapısına ilerle.");
            Say("Pazartesi sabahı. Ders zili birazdan çalacak.");
        }

        private void Update()
        {
            if (subtitleTimer > 0f)
            {
                subtitleTimer -= Time.deltaTime;
                if (subtitleTimer <= 0f && subtitleText) subtitleText.text = "";
            }
        }

        public void AdvanceAtGate()
        {
            if (chapterStep > 0) return;
            chapterStep = 1;
            SetObjective("Bahçeden geç ve arkadaşını bul.");
            Say("Kapı gıcırdayarak açılıyor. Bahçede öğrenciler var.");
        }

        public void MeetFriend()
        {
            if (chapterStep < 1 || chapterStep > 1) return;
            chapterStep = 2;
            SetObjective("Okulun ana girişine git.");
            Say("Arkadaşın: Günaydın! Hadi, ilk ders başlamadan sınıfa gidelim.");
        }

        public void ReachSchool()
        {
            if (chapterStep < 2) return;
            chapterStep = 3;
            SetObjective("Sınıfa gir ve yerine otur.");
            Say("Koridorda ayak sesleri yankılanıyor. Sınıfın kapısı açık.");
        }

        public void BeginLesson()
        {
            if (chapterStep < 3) return;
            chapterStep = 4;
            SetObjective("Dersi takip et.");
            Say("Öğretmen derse başlıyor. Dışarıdaki ses bir anlığına kesiliyor.");
        }

        public void StrangeSound()
        {
            if (chapterStep < 4) return;
            chapterStep = 5;
            SetObjective("Koridordaki sesin geldiği yeri araştır.");
            Say("Bir şey koridorda sürükleniyor. Öğretmen kapıya doğru bakıyor...");
        }

        private void SetObjective(string value)
        {
            if (objectiveText) objectiveText.text = "GÖREV  /  " + value;
        }

        private void Say(string value)
        {
            if (!subtitleText) return;
            subtitleText.text = value;
            subtitleTimer = 5.5f;
        }
    }
}
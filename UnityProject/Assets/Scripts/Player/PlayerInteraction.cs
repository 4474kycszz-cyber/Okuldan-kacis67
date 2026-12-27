using UnityEngine;
using UnityEngine.UI;

namespace DarkSchool
{
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private SchoolGate yardGate;
        [SerializeField] private SchoolDoorController schoolDoor;
        [SerializeField] private SchoolDoorController classroomDoor;
        [SerializeField] private SchoolStoryDirector story;
        [SerializeField] private Text promptText;
        private bool strangeSoundPlayed;

        public void Configure(Transform playerTransform, SchoolGate gate, SchoolDoorController entrance,
            SchoolDoorController classroom, SchoolStoryDirector storyDirector, Text prompt)
        {
            player = playerTransform; yardGate = gate; schoolDoor = entrance;
            classroomDoor = classroom; story = storyDirector; promptText = prompt;
        }

        public void Interact()
        {
            if (!player) return;
            if (yardGate && Vector3.Distance(player.position, yardGate.transform.position) < 7f)
            {
                yardGate.Open();
                if (story) story.AdvanceAtGate();
                SetPrompt("Bahçe kapısı açıldı. Okula doğru ilerle.");
                return;
            }
            if (schoolDoor && Vector3.Distance(player.position, schoolDoor.transform.position) < 5f)
            {
                schoolDoor.Open();
                if (story) story.ReachSchool();
                SetPrompt("Okulun giriş kapısı açıldı.");
                return;
            }
            if (classroomDoor && Vector3.Distance(player.position, classroomDoor.transform.position) < 5f)
            {
                classroomDoor.Open();
                if (story) story.BeginLesson();
                SetPrompt("Sınıfa girdin. Öğretmen birazdan derse başlayacak.");
                return;
            }
            if (player.position.z > 29f && !strangeSoundPlayed)
            {
                strangeSoundPlayed = true;
                if (story) story.StrangeSound();
                SetPrompt("Koridordan açıklanamayan bir ses geliyor...");
                return;
            }
            SetPrompt("Yaklaşabileceğin bir kapı veya etkileşim noktası yok.");
        }

        private void SetPrompt(string value)
        {
            if (promptText) promptText.text = value;
        }
    }
}
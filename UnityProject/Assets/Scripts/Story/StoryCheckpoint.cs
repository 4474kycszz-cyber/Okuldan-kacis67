using UnityEngine;

namespace DarkSchool
{
    [RequireComponent(typeof(Collider))]
    public class StoryCheckpoint : MonoBehaviour
    {
        public enum CheckpointType { Gate, Friend, SchoolEntrance, Classroom, StrangeSound }
        [SerializeField] private CheckpointType checkpoint;
        [SerializeField] private SchoolStoryDirector director;
        private bool activated;

        public void Configure(CheckpointType type, SchoolStoryDirector story)
        {
            checkpoint = type;
            director = story;
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (activated || !other.GetComponentInParent<CharacterController>() || !director) return;
            activated = true;
            switch (checkpoint)
            {
                case CheckpointType.Gate: director.AdvanceAtGate(); break;
                case CheckpointType.Friend: director.MeetFriend(); break;
                case CheckpointType.SchoolEntrance: director.ReachSchool(); break;
                case CheckpointType.Classroom: director.BeginLesson(); break;
                case CheckpointType.StrangeSound: director.StrangeSound(); break;
            }
        }
    }
}
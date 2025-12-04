using UnityEngine;

namespace Audio
{
    public class AudioTest : MonoBehaviour
    {
        public AudioEvent AudioEvent1;
        public AudioEvent AudioEvent2;
        public AudioPlayer Flyer;
        public AudioPlayer Static;
        
        private IAudioSource flyerSource;
        private int play1Count;
        private int play2Count;
        
        private void Start()
        {
            Flyer.transform.position = Camera.main.transform.position + Random.onUnitSphere * 2;
        }

        private void Update()
        {
            Flyer.transform.RotateAround(Camera.main.transform.position, Vector3.up, 90 * Time.deltaTime);
        }

        public void OnGUI()
        {
            if (GUI.Button(new Rect(10, 10, 100, 50), "Play 1")) {
                Debug.Log("Play 1");
                var count = play1Count++;
                Static.Play(AudioEvent1, () => Debug.Log($"Finished Play 1 count {count}"));
            }

            if (GUI.Button(new Rect(10, 60, 100, 50), "Play 1 Random Position")) {
                Debug.Log("Play 1 Random Position");
                var count = play1Count++;
                Static.PlayAtPosition(AudioEvent1, Camera.main.transform.position + Random.onUnitSphere, () => Debug.Log($"Finished Play 1 count {count}"));
            }

            if (GUI.Button(new Rect(10, 110, 100, 50), "Play 2")) {
                Debug.Log("Play 2");
                var count = play2Count++;
                Flyer.Play(AudioEvent2, () => Debug.Log($"Finished Play 2 count {count}"));
            }

            if (GUI.Button(new Rect(10, 160, 100, 50), "Stop 2")) {
                Debug.Log("Stop 2");
                Flyer.Stop(AudioEvent2);
            }

            if (GUI.Button(new Rect(110, 160, 100, 50), "Pause 2")) {
                Debug.Log("Pause 2");
                Flyer.Pause(AudioEvent2);
            }

            if (GUI.Button(new Rect(210, 160, 100, 50), "UnPause 2")) {
                Debug.Log("UnPause 2");
                Flyer.UnPause(AudioEvent2);
            }
        }
    }
}
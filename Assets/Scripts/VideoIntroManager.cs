using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoIntroManager : MonoBehaviour
{
    public VideoPlayer videoPlayer; // Reference to the Video Player

    void Start()
    {
        if (videoPlayer == null)
        {
            Debug.LogError("VideoPlayer is not assigned.");
            return;
        }

        videoPlayer.playOnAwake = true; // Ensure the video plays on start
        videoPlayer.Play(); // Start the video

        // Subscribe to the loopPointReached event
        videoPlayer.loopPointReached += OnVideoFinished;

        Debug.Log("Video started playing.");
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video finished playing. Loading GameEngine scene...");
        SceneManager.LoadScene("GameEngine");
    }

    void OnDestroy()
    {
        videoPlayer.loopPointReached -= OnVideoFinished; // Unsubscribe to avoid memory leaks
    }
}

using System.IO;
using UnityEditor;
using UnityEngine;

public class AudioPlaceholderGenerator : EditorWindow
{
    private const string OUTPUT_FOLDER = "Assets/Audio/Generated";
    private const int SAMPLE_RATE = 44100;

    [MenuItem("Assets/Stealth Game/Tạo bộ âm thanh mẫu (.wav) & Gán AudioManager")]
    public static void GenerateAndAssignAudio()
    {
        if (!Directory.Exists(OUTPUT_FOLDER))
        {
            Directory.CreateDirectory(OUTPUT_FOLDER);
        }

        SaveWav($"{OUTPUT_FOLDER}/BGM_StealthAmbient.wav", GenerateAmbientBgm(4.0f));

        SaveWav($"{OUTPUT_FOLDER}/SFX_Footstep_01.wav", GenerateNoiseBurst(0.09f, 0.25f, 180f));
        SaveWav($"{OUTPUT_FOLDER}/SFX_Footstep_02.wav", GenerateNoiseBurst(0.09f, 0.22f, 220f));
        SaveWav($"{OUTPUT_FOLDER}/SFX_HideEnter.wav", GenerateSweep(0.22f, 420f, 140f, 0.45f));
        SaveWav($"{OUTPUT_FOLDER}/SFX_HideExit.wav", GenerateSweep(0.22f, 150f, 440f, 0.45f));
        SaveWav($"{OUTPUT_FOLDER}/SFX_Suspicious.wav", GenerateTwoTone(0.32f, 520f, 680f, 0.45f));
        SaveWav($"{OUTPUT_FOLDER}/SFX_Alert.wav", GenerateSiren(0.65f, 760f, 1080f, 0.55f));
        SaveWav($"{OUTPUT_FOLDER}/SFX_TerminalHack.wav", GenerateDataBeeps(0.45f, 0.4f));
        SaveWav($"{OUTPUT_FOLDER}/SFX_Takedown.wav", GenerateSweep(0.18f, 240f, 55f, 0.65f));
        SaveWav($"{OUTPUT_FOLDER}/SFX_KeycardPickup.wav", GenerateTwoTone(0.26f, 880f, 1320f, 0.45f));
        SaveWav($"{OUTPUT_FOLDER}/SFX_DoorUnlock.wav", GenerateTwoTone(0.28f, 660f, 990f, 0.45f));
        SaveWav($"{OUTPUT_FOLDER}/SFX_DoorLocked.wav", GenerateTwoTone(0.28f, 190f, 140f, 0.5f));
        SaveWav($"{OUTPUT_FOLDER}/SFX_Win.wav", GenerateArpeggio(0.6f, new float[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.5f));
        SaveWav($"{OUTPUT_FOLDER}/SFX_Lose.wav", GenerateArpeggio(0.65f, new float[] { 440f, 392f, 349.23f, 261.63f }, 0.5f));
        SaveWav($"{OUTPUT_FOLDER}/SFX_UIClick.wav", GenerateSweep(0.04f, 1100f, 600f, 0.35f));

        AssetDatabase.Refresh();

        AudioManager audioManager = Object.FindFirstObjectByType<AudioManager>(FindObjectsInactive.Include);
        if (audioManager == null)
        {
            GameObject go = new GameObject("AudioManager");
            audioManager = go.AddComponent<AudioManager>();
        }

        Undo.RecordObject(audioManager, "Assign Generated Audio Clips");

        audioManager.defaultBgmClip = LoadClip("BGM_StealthAmbient.wav");
        audioManager.footstepClips = new AudioClip[]
        {
            LoadClip("SFX_Footstep_01.wav"),
            LoadClip("SFX_Footstep_02.wav")
        };
        audioManager.hideEnterClip = LoadClip("SFX_HideEnter.wav");
        audioManager.hideExitClip = LoadClip("SFX_HideExit.wav");
        audioManager.suspiciousClip = LoadClip("SFX_Suspicious.wav");
        audioManager.alertClip = LoadClip("SFX_Alert.wav");
        audioManager.terminalHackClip = LoadClip("SFX_TerminalHack.wav");
        audioManager.takedownClip = LoadClip("SFX_Takedown.wav");
        audioManager.keycardPickupClip = LoadClip("SFX_KeycardPickup.wav");
        audioManager.doorUnlockClip = LoadClip("SFX_DoorUnlock.wav");
        audioManager.doorLockedClip = LoadClip("SFX_DoorLocked.wav");
        audioManager.winClip = LoadClip("SFX_Win.wav");
        audioManager.loseClip = LoadClip("SFX_Lose.wav");
        audioManager.uiClickClip = LoadClip("SFX_UIClick.wav");

        EditorUtility.SetDirty(audioManager);

        EditorUtility.DisplayDialog(
            "Hoàn tất",
            $"Đã tạo 15 file âm thanh mẫu tại:\n{OUTPUT_FOLDER}\n\nVà tự động gán đầy đủ vào AudioManager!",
            "OK"
        );
    }

    private static AudioClip LoadClip(string fileName)
    {
        return AssetDatabase.LoadAssetAtPath<AudioClip>($"{OUTPUT_FOLDER}/{fileName}");
    }

    private static float[] GenerateAmbientBgm(float duration)
    {
        int count = Mathf.CeilToInt(SAMPLE_RATE * duration);
        float[] data = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / SAMPLE_RATE;
            float pulse = 0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * 1.0f * t);
            float bass = Mathf.Sin(2f * Mathf.PI * 65.41f * t) * 0.22f;
            float sub = Mathf.Sin(2f * Mathf.PI * 98.00f * t) * 0.10f;
            float tension = Mathf.Sin(2f * Mathf.PI * 130.81f * t) * 0.05f * Mathf.Sin(2f * Mathf.PI * 0.25f * t);
            data[i] = (bass + sub + tension) * pulse;
        }
        return data;
    }

    private static float[] GenerateSweep(float duration, float startFreq, float endFreq, float volume)
    {
        int count = Mathf.CeilToInt(SAMPLE_RATE * duration);
        float[] data = new float[count];
        float phase = 0f;
        for (int i = 0; i < count; i++)
        {
            float progress = (float)i / count;
            float freq = Mathf.Lerp(startFreq, endFreq, progress);
            float env = 1f - progress;
            phase += 2f * Mathf.PI * freq / SAMPLE_RATE;
            data[i] = Mathf.Sin(phase) * env * volume;
        }
        return data;
    }

    private static float[] GenerateTwoTone(float duration, float freq1, float freq2, float volume)
    {
        int count = Mathf.CeilToInt(SAMPLE_RATE * duration);
        float[] data = new float[count];
        for (int i = 0; i < count; i++)
        {
            float progress = (float)i / count;
            float freq = progress < 0.5f ? freq1 : freq2;
            float localProg = (progress % 0.5f) * 2f;
            float env = Mathf.Sin(localProg * Mathf.PI);
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * i / SAMPLE_RATE) * env * volume;
        }
        return data;
    }

    private static float[] GenerateSiren(float duration, float lowFreq, float highFreq, float volume)
    {
        int count = Mathf.CeilToInt(SAMPLE_RATE * duration);
        float[] data = new float[count];
        float phase = 0f;
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / SAMPLE_RATE;
            float progress = (float)i / count;
            float lfo = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 6f * t);
            float freq = Mathf.Lerp(lowFreq, highFreq, lfo);
            float env = progress > 0.85f ? (1f - progress) / 0.15f : 1f;
            phase += 2f * Mathf.PI * freq / SAMPLE_RATE;
            float wave = Mathf.Sign(Mathf.Sin(phase)) * 0.4f + Mathf.Sin(phase) * 0.6f;
            data[i] = wave * env * volume;
        }
        return data;
    }

    private static float[] GenerateDataBeeps(float duration, float volume)
    {
        int count = Mathf.CeilToInt(SAMPLE_RATE * duration);
        float[] data = new float[count];
        float[] freqs = { 900f, 1200f, 800f, 1450f, 1100f, 1600f };
        int stepSamples = count / freqs.Length;
        for (int i = 0; i < count; i++)
        {
            int idx = Mathf.Min(i / stepSamples, freqs.Length - 1);
            float local = (float)(i % stepSamples) / stepSamples;
            float env = local < 0.7f ? 1f : 0f;
            data[i] = Mathf.Sin(2f * Mathf.PI * freqs[idx] * i / SAMPLE_RATE) * env * volume;
        }
        return data;
    }

    private static float[] GenerateArpeggio(float duration, float[] notes, float volume)
    {
        int count = Mathf.CeilToInt(SAMPLE_RATE * duration);
        float[] data = new float[count];
        int stepSamples = count / notes.Length;
        for (int i = 0; i < count; i++)
        {
            int idx = Mathf.Min(i / stepSamples, notes.Length - 1);
            float local = (float)(i % stepSamples) / stepSamples;
            float env = 1f - (local * 0.6f);
            data[i] = Mathf.Sin(2f * Mathf.PI * notes[idx] * i / SAMPLE_RATE) * env * volume;
        }
        return data;
    }

    private static float[] GenerateNoiseBurst(float duration, float volume, float toneFreq)
    {
        int count = Mathf.CeilToInt(SAMPLE_RATE * duration);
        float[] data = new float[count];
        System.Random rng = new System.Random((int)(toneFreq * 100));
        for (int i = 0; i < count; i++)
        {
            float progress = (float)i / count;
            float env = (1f - progress) * (1f - progress);
            float noise = ((float)rng.NextDouble() * 2f - 1f) * 0.5f;
            float thump = Mathf.Sin(2f * Mathf.PI * toneFreq * i / SAMPLE_RATE) * 0.5f;
            data[i] = (noise + thump) * env * volume;
        }
        return data;
    }

    private static void SaveWav(string filePath, float[] samples)
    {
        using (FileStream fs = new FileStream(filePath, FileMode.Create))
        using (BinaryWriter writer = new BinaryWriter(fs))
        {
            int subChunk2Size = samples.Length * 2;
            writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + subChunk2Size);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
            writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(SAMPLE_RATE);
            writer.Write(SAMPLE_RATE * 2);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            writer.Write(subChunk2Size);

            for (int i = 0; i < samples.Length; i++)
            {
                short pcm = (short)(Mathf.Clamp(samples[i], -1f, 1f) * 32767f);
                writer.Write(pcm);
            }
        }
    }
}
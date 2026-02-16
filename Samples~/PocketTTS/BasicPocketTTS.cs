using PocketTTS;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BasicPocketTTS : MonoBehaviour
{
    public PocketTTS.PocketTTS tts;

    public TMP_Text chatHistory;
    public TMP_InputField chatInputField;
    public Button sendButton;

    void Start()
    {
        tts.InitModel();
        sendButton.onClick.AddListener(OnSendButtonClicked);
    }

    private void OnEnable()
    {
        if (tts != null)
        {
            tts.OnStatusChanged += OnBotStatusChanged;

            OnBotStatusChanged(tts.status);
        }
    }

    private void OnDisable()
    {
        if (tts != null)
        {
            tts.OnStatusChanged -= OnBotStatusChanged;
        }
    }

    void OnBotStatusChanged(ModelStatus status)
    {
        switch (status)
        {
            case ModelStatus.Loading:
                {
                    sendButton.interactable = false;
                }
                break;
            case ModelStatus.Ready:
                {
                    sendButton.GetComponentInChildren<TMP_Text>().text = "SEND";
                    sendButton.interactable = true;
                    ClearInput();
                }
                break;
            case ModelStatus.Generate:
                {
                    sendButton.GetComponentInChildren<TMP_Text>().text = "STOP";
                }
                break;
            case ModelStatus.Error:
                {
                    sendButton.interactable = true;
                }
                break;
        }
    }

    protected virtual void ClearInput()
    {
        chatInputField.text = "";
    }

    public void OnSendButtonClicked()
    {
        if (tts)
        {
            if (tts.status == ModelStatus.Ready)
            {
                string message = chatInputField.text;
                if (!string.IsNullOrEmpty(message))
                {
                    if (message.StartsWith("/"))
                    {
                        ProcessCommand(message);
                        ClearInput();
                    }
                    else
                    {
                        chatHistory.text += "tts: " + message + "\n";
                        tts.Prompt(message);
                        ClearInput();
                    }
                }
            }
            else
            {
                sendButton.interactable = false;
                //tts.Stop();
            }
        }
    }

    private void ProcessCommand(string command)
    {
        string[] parts = command.Substring(1).Split(' ');
        if (parts.Length == 0) return;

        string cmd = parts[0].ToLower();

        switch (cmd)
        {
            case "help":
                chatHistory.text += "Commands:\n/voice <name> - Set voice\n/voices - List voices\n/set <param> <value> - Set params (DiffusionStep, AudioChunkSize, Temperature)\n/info - Show settings\n";
                break;
            case "voices":
                if (tts.voices != null)
                {
                    var names = tts.voices.GetVoiceNames();
                    chatHistory.text += "Available voices: " + string.Join(", ", names) + "\n";
                }
                break;
            case "voice":
                if (parts.Length > 1)
                {
                    string voiceName = parts[1];
                    // Try to parse enum
                    if (System.Enum.TryParse(voiceName, true, out PocketTTS.PocketTTS.Voice newVoice))
                    {
                        tts.voice = newVoice;
                        chatHistory.text += $"Voice set to {newVoice}\n";
                    }
                    else
                    {
                        chatHistory.text += $"Unknown voice or not in enum: {voiceName}\n";
                    }
                }
                else
                {
                    chatHistory.text += "Usage: /voice <name>\n";
                }
                break;
            case "set":
                if (parts.Length > 2)
                {
                    string param = parts[1].ToLower();
                    string value = parts[2];
                    if (param == "diffusionstep" && int.TryParse(value, out int step))
                    {
                        tts.pocketTTS.DiffusionStep = step;
                        chatHistory.text += $"DiffusionStep set to {step}\n";
                    }
                    else if (param == "audiochunksize" && int.TryParse(value, out int size))
                    {
                        tts.pocketTTS.AudioChunkSize = size;
                        chatHistory.text += $"AudioChunkSize set to {size}\n";
                    }
                    else if (param == "temperature" && float.TryParse(value, out float temp))
                    {
                        tts.pocketTTS.Temperature = temp;
                        chatHistory.text += $"Temperature set to {temp}\n";
                    }
                    else
                    {
                        chatHistory.text += "Usage: /set <DiffusionStep|AudioChunkSize|Temperature> <value>\n";
                    }
                }
                else
                {
                     chatHistory.text += "Usage: /set <param> <value>\n";
                }
                break;
            case "info":
                chatHistory.text += $"Voice: {tts.voice}\nDiffusionStep: {tts.pocketTTS.DiffusionStep}\nAudioChunkSize: {tts.pocketTTS.AudioChunkSize}\nTemperature: {tts.pocketTTS.Temperature}\n";
                break;
            default:
                chatHistory.text += $"Unknown command: {cmd}\n";
                break;
        }
    }
}

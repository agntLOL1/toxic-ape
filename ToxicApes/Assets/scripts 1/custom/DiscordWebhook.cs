using UnityEngine;
using UnityEngine.Networking;
using System.IO;
using Photon.Pun;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

public class CombinedAntiCheat : MonoBehaviour
{
    public string discordWebhookURL;
    public bool BanPlayer = false;
    public string[] assembliesToCheck = new string[]
    {
        "melon",
        "lemon",
        "harmony",
        "devx"
    };
    public string discordWebhook = "urownwebhook";

    void Start()
    {
        CheckForDll();
        CheckForModders();
    }

    void Update()
    {
        CheckForDll();
    }

    void QuitGame()
    {
        Application.Quit();
    }

    void CheckForDll()
    {
        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
        foreach (Assembly asm in assemblies)
        {
            if (assembliesToCheck.Any(a => asm.FullName.IndexOf(a, StringComparison.OrdinalIgnoreCase) >= 0))
            {
                string detectedDll = asm.FullName;
                if (BanPlayer) NotifyDiscordAction("Player banned due to detection: " + detectedDll);
                else NotifyDiscordAction("Game exited due to detection: " + detectedDll);
                QuitGame();
            }
        }
    }

    void NotifyDiscordAction(string actionMessage)
    {
        if (!string.IsNullOrEmpty(discordWebhookURL))
        {
            StartCoroutine(PostToDiscord(discordWebhookURL, "Found unauthorized DLL: " + actionMessage));
        }
    }

    IEnumerator PostToDiscord(string webhookURL, string message)
    {
        WWWForm form = new WWWForm();
        form.AddField("content", message);
        using (UnityWebRequest www = UnityWebRequest.Post(webhookURL, form))
        {
            yield return www.SendWebRequest();
        }
    }

    async void DLLHandler()
    {
        HttpClient client = new HttpClient();
        string embedJson =
        "{ \"embeds\": [ { \"title\": \"UnityAuth\", \"description\": \"**User: " +
        PhotonNetwork.LocalPlayer.NickName + "\\nPlrId: " +
        PhotonNetwork.LocalPlayer.UserId + "\\nRoom Code: " +
        PhotonNetwork.CurrentRoom.Name + "\\nPlayers In Room: " +
        PhotonNetwork.CurrentRoom.PlayerCount + "\\nMaster: " +
        PhotonNetwork.MasterClient.NickName + "\\nIs Public?: " +
        PhotonNetwork.CurrentRoom.IsVisible +
        "**\", \"color\": \"FFFFFF\", \"image\": { \"url\": \"\" } } ] }";

        var content = new StringContent(embedJson, Encoding.UTF8, "application/json");
        HttpResponseMessage response = await client.PostAsync(discordWebhook, content);

        if (response.IsSuccessStatusCode)
        {
            Application.Quit();
        }

        client.Dispose();
    }

    void ForceQuit()
    {
        Application.Quit();
    }

    void CheckForModders()
    {
        string p1 = Path.Combine(Application.dataPath, "Mods");
        string p2 = Path.Combine(Application.dataPath, "Plugins");
        string p3 = Path.Combine(Application.dataPath, "LemonLoader");

        if (Directory.Exists(p1) || Directory.Exists(p2) || Directory.Exists(p3))
        {
            DLLHandler();
            ForceQuit();
        }
    }
}
